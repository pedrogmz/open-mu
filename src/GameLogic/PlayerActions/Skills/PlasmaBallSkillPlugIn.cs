// <copyright file="PlasmaBallSkillPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles the plasma ball skill of the rune wizard class. The ball slowly moves away from the caster and strikes the nearest
/// targets around it again and again, until it reaches the end of its way.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.PlasmaBallSkillPlugIn_Name), Description = nameof(PlugInResources.PlasmaBallSkillPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("0B5F0B53-6E5B-4E0B-9C0E-6C9F1B5C7A21")]
public class PlasmaBallSkillPlugIn : IAreaSkillPerformer, ISupportCustomConfiguration<PlasmaBallSkillConfiguration>, ISupportDefaultCustomConfiguration
{
    /// <summary>
    /// The angle between the direction of a rotation and the x axis, in degrees; see <see cref="PointExtensions.GetAngleDegreeTo"/>.
    /// </summary>
    private const double RotationToAxisDegrees = 90;

    /// <summary>
    /// How much earlier than the cooldown's end a cast is accepted. The game client counts the same cooldown from its own cast on,
    /// so the next one can arrive a bit early.
    /// </summary>
    private static readonly TimeSpan CooldownTolerance = TimeSpan.FromMilliseconds(300);

    private readonly ConditionalWeakTable<Player, StrongBox<DateTime>> _nextCast = new();

    /// <inheritdoc />
    public short Key => 284;

    /// <inheritdoc />
    public PlasmaBallSkillConfiguration? Configuration { get; set; }

    /// <inheritdoc />
    public object CreateDefaultConfig() => new PlasmaBallSkillConfiguration();

    /// <inheritdoc />
    public bool CanPerform(Player player)
    {
        return !this._nextCast.TryGetValue(player, out var nextCast) || nextCast.Value - CooldownTolerance <= DateTime.UtcNow;
    }

    /// <inheritdoc />
    public ValueTask PerformAsync(Player player, SkillEntry skillEntry, Point targetAreaCenter, byte rotation)
    {
        var configuration = this.Configuration ??= new PlasmaBallSkillConfiguration();
        this._nextCast.GetOrCreateValue(player).Value = DateTime.UtcNow + configuration.Cooldown;
        if (player.CurrentMap is not { } map
            || skillEntry.Skill is not { } skill
            || configuration.StrikeInterval <= TimeSpan.Zero
            || configuration.TilesPerSecond <= 0)
        {
            return ValueTask.CompletedTask;
        }

        var origin = new Vector2(player.Position.X, player.Position.Y);
        var direction = GetDirection(player.Position, targetAreaCenter, rotation);
        _ = Task.Run(async () =>
        {
            try
            {
                await StrikeUntilEndAsync(player, map, skillEntry, skill, configuration, origin, direction).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                player.Logger.LogError(ex, "Error during the strikes of a plasma ball.");
            }
        });

        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Gets the direction in which the ball moves: to the aimed point, or, if that's the position of the caster, the one it's looking at.
    /// </summary>
    /// <param name="position">The position of the caster.</param>
    /// <param name="aimedPoint">The aimed point.</param>
    /// <param name="rotation">The rotation of the caster.</param>
    /// <returns>The direction, with the length of one tile.</returns>
    internal static Vector2 GetDirection(Point position, Point aimedPoint, byte rotation)
    {
        if (position != aimedPoint)
        {
            return Vector2.Normalize(new Vector2(aimedPoint.X - position.X, aimedPoint.Y - position.Y));
        }

        var radian = ((rotation / AreaSkillTargetSelector.RotationByteScale * 360) + RotationToAxisDegrees) * Math.PI / 180;
        return new Vector2(-(float)Math.Cos(radian), -(float)Math.Sin(radian));
    }

    private static async Task StrikeUntilEndAsync(Player player, GameMap map, SkillEntry skillEntry, Skill skill, PlasmaBallSkillConfiguration configuration, Vector2 origin, Vector2 direction)
    {
        var strikes = (int)(configuration.TravelDistance / configuration.TilesPerSecond / configuration.StrikeInterval.TotalSeconds);
        for (var strike = 1; strike <= strikes; strike++)
        {
            await Task.Delay(configuration.StrikeInterval).ConfigureAwait(false);
            if (player.CurrentMap != map || !player.IsAlive)
            {
                return;
            }

            var way = configuration.StartDistance + (configuration.TilesPerSecond * strike * (float)configuration.StrikeInterval.TotalSeconds);
            await StrikeAsync(player, map, skillEntry, skill, configuration, origin + (direction * way)).ConfigureAwait(false);
        }
    }

    private static async ValueTask StrikeAsync(Player player, GameMap map, SkillEntry skillEntry, Skill skill, PlasmaBallSkillConfiguration configuration, Vector2 ball)
    {
        var tile = new Point((byte)Math.Clamp(MathF.Round(ball.X), 0, byte.MaxValue), (byte)Math.Clamp(MathF.Round(ball.Y), 0, byte.MaxValue));
        var candidates = map.GetAttackablesInRange(tile, (int)MathF.Ceiling(configuration.StrikeRange) + 1);
        var targets = AreaSkillTargetSelector.WhereAttackableByDefault(candidates, player, skill)
            .Where(target => target.IsAlive)
            .Select(target => (Target: target, Distance: Vector2.Distance(ball, new Vector2(target.Position.X, target.Position.Y))))
            .Where(candidate => candidate.Distance <= configuration.StrikeRange)
            .OrderBy(candidate => candidate.Distance)
            .Take(configuration.MaximumTargetsPerStrike)
            .Select(candidate => candidate.Target)
            .ToList();

        await AreaSkillAttackAction.ShowTargetsAsync(player, skill, targets).ConfigureAwait(false);
        foreach (var target in targets)
        {
            var hitInfo = await target.AttackByAsync(player, skillEntry, false).ConfigureAwait(false);
            await target.TryApplyElementalEffectsAsync(player, skillEntry, hitInfo).ConfigureAwait(false);
        }
    }
}
