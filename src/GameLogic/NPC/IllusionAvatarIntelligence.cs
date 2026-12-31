// <copyright file="IllusionAvatarIntelligence.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.NPC;

using System.Diagnostics;
using MUnique.OpenMU.GameLogic.PlayerActions.Skills;
using MUnique.OpenMU.GameLogic.Views.World;
using MUnique.OpenMU.Pathfinding;

/// <summary>
/// The intelligence of the illusion avatar, the copy of an illusion knight. As in season 22, it jumps to its target and hits
/// everything within a fan, and it never attacks players.
/// </summary>
public sealed class IllusionAvatarIntelligence : SummonedMonsterIntelligence
{
    /// <summary>
    /// The most targets which are hit at once.
    /// </summary>
    private const int MaximumTargets = 8;

    /// <summary>
    /// How often every target is hit by an attack.
    /// </summary>
    private const int HitsPerTarget = 2;

    /// <summary>
    /// The distance from the avatar within which all targets of the fan are.
    /// </summary>
    private const int SearchRange = 5;

    /// <summary>
    /// The distance to the owner at which the avatar appears beside it again.
    /// </summary>
    private const int MaximumDistanceToOwner = 14;

    /// <summary>
    /// The distance to the owner at which the avatar follows it, when it has nothing to attack.
    /// </summary>
    private const int DistanceToFollow = 3;

    private readonly int _attackRange;

    /// <summary>
    /// Initializes a new instance of the <see cref="IllusionAvatarIntelligence"/> class.
    /// </summary>
    /// <param name="owner">The owner.</param>
    /// <param name="attackRange">The distance from which the avatar attacks.</param>
    public IllusionAvatarIntelligence(Player owner, int attackRange)
        : base(owner)
    {
        this._attackRange = attackRange;
    }

    /// <inheritdoc />
    protected override int AttackRange => this._attackRange;

    /// <inheritdoc />
    public override void RegisterHit(IAttacker attacker)
    {
        if (attacker is IAttackable attackable && IsPossibleTarget(attackable))
        {
            base.RegisterHit(attacker);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// The intelligence pauses when nobody sees the avatar anymore, e.g. because its owner teleported away.
    /// It has to return right then, because there won't be another tick.
    /// </remarks>
    public override void Pause()
    {
        base.Pause();
        if (this.IsLeftBehind())
        {
            // Detached, because it's called while the observers of the avatar are locked.
            _ = Task.Run(this.ReturnWhenPausedAsync);
        }
    }

    /// <summary>
    /// Makes the avatar attack what its owner attacks, unless that's a player.
    /// </summary>
    /// <param name="target">The target of the owner.</param>
    public void AttackTargetOfOwner(IAttackable target)
    {
        if (IsPossibleTarget(target))
        {
            this.CurrentTarget = target;
        }
    }

    /// <inheritdoc />
    protected override ValueTask<IAttackable?> SearchNextTargetAsync()
    {
        var candidates = this.Monster.CurrentMap.GetAttackablesInRange(this.Monster.Position, this.Monster.Definition.ViewRange)
            .Where(target => target is Monster { Definition.ObjectKind: NpcObjectKind.Monster } && IsPossibleTarget(target) && !target.IsAtSafezone());
        var nextTarget = NpcTargetSelection.GetNearestPreferVisible(candidates, this.Monster, target => target.GetDistanceTo(this.Monster));
        return ValueTask.FromResult(nextTarget);
    }

    /// <inheritdoc />
    protected override async ValueTask<bool> CanAttackAsync()
    {
        if (!this.IsLeftBehind())
        {
            return true;
        }

        await this.ReturnToOwnerAsync().ConfigureAwait(false);
        return false;
    }

    /// <inheritdoc />
    protected override async ValueTask TickWithoutTargetAsync()
    {
        if (this.Owner.IsAlive && this.Owner.GetDistanceTo(this.Monster) > DistanceToFollow)
        {
            await this.Monster.WalkToAsync(this.Monster.CurrentMap.Terrain.GetRandomCoordinate(this.Owner.Position, 2)).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    protected override async ValueTask AttackTargetAsync(IAttackable target)
    {
        var avatar = this.Monster;
        await avatar.MoveAsync(this.GetWalkablePoint(target.Position, Rand.NextInt(0, 2), Rand.NextInt(0, 2))).ConfigureAwait(false);

        var targets = GetTargetsWithinFan(avatar, target);
        await avatar.ForEachWorldObserverAsync<IShowAnimationPlugIn>(p => p.ShowMonsterAttackAnimationAsync(avatar, target, avatar.GetDirectionTo(target)), true).ConfigureAwait(false);
        if (avatar.Definition.AttackSkill is { } skill)
        {
            await avatar.ForEachWorldObserverAsync<IShowSkillAnimationPlugIn>(p => p.ShowSkillAnimationAsync(avatar, target, skill, true), true).ConfigureAwait(false);
            await avatar.ForEachWorldObserverAsync<IShowChainLightningPlugIn>(p => p.ShowLightningChainAnimationAsync(avatar, skill, targets), true).ConfigureAwait(false);
        }

        foreach (var hitTarget in targets)
        {
            for (var hit = 0; hit < HitsPerTarget && hitTarget.IsAlive; hit++)
            {
                await hitTarget.AttackByAsync(avatar, null, false).ConfigureAwait(false);
            }
        }
    }

    private static bool IsPossibleTarget(IAttackable target)
        => target is AttackableNpcBase { IsAlive: true } and not Monster { SummonedBy: not null };

    /// <summary>
    /// Gets the targets of an attack, with the aimed one first.
    /// </summary>
    private static List<IAttackable> GetTargetsWithinFan(Monster avatar, IAttackable aimedTarget)
    {
        // The avatar lands at its target or right beside it. At the same place, season 22 always uses the same direction.
        var directionX = aimedTarget.Position.X - avatar.Position.X;
        var directionY = aimedTarget.Position.Y - avatar.Position.Y;
        if (directionX == 0 && directionY == 0)
        {
            (directionX, directionY) = (-1, 1);
        }

        return avatar.CurrentMap.GetAttackablesInRange(avatar.Position, SearchRange)
            .Where(target => target != aimedTarget
                && IsPossibleTarget(target)
                && !target.IsAtSafezone()
                && ChargeSlashSkillPlugIn.IsWithinFan(avatar.Position, Math.Sign(directionX), Math.Sign(directionY), target.Position))
            .OrderBy(aimedTarget.GetDistanceTo)
            .Prepend(aimedTarget)
            .Take(MaximumTargets)
            .ToList();
    }

    /// <summary>
    /// Determines whether the owner is too far away on the same map. An avatar which is being removed has no bucket anymore.
    /// </summary>
    private bool IsLeftBehind()
        => this.Owner.IsAlive
            && this.Monster is { IsAlive: true, NewBucket: not null }
            && this.Owner.CurrentMap == this.Monster.CurrentMap
            && this.Owner.GetDistanceTo(this.Monster) > MaximumDistanceToOwner;

    private async Task ReturnWhenPausedAsync()
    {
        try
        {
            if (this.IsLeftBehind())
            {
                await this.ReturnToOwnerAsync().ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            Debug.Fail(ex.Message, ex.StackTrace);
        }
    }

    private ValueTask ReturnToOwnerAsync()
    {
        this.CurrentTarget = null;
        return this.Monster.MoveAsync(this.GetWalkablePoint(this.Owner.Position, 1, 0));
    }

    private Point GetWalkablePoint(Point point, int offsetX, int offsetY)
    {
        var x = point.X + offsetX;
        var y = point.Y + offsetY;
        return x <= byte.MaxValue && y <= byte.MaxValue && this.Monster.CurrentMap.Terrain.WalkMap[x, y]
            ? new Point((byte)x, (byte)y)
            : point;
    }
}
