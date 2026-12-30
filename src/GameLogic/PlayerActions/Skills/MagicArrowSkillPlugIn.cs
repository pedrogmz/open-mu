// <copyright file="MagicArrowSkillPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles the magic arrow skill of the rune wizard class. It shoots several arrows one after another at the target.
/// Each arrow hits when it arrives, also others which are at the same place as the target.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MagicArrowSkillPlugIn_Name), Description = nameof(PlugInResources.MagicArrowSkillPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("7C0D3E0A-5F43-4F0B-8D27-1B7E2C9A4D10")]
public class MagicArrowSkillPlugIn : TargetedSkillDefaultPlugin, ISupportCustomConfiguration<MagicArrowSkillConfiguration>, ISupportDefaultCustomConfiguration
{
    /// <summary>
    /// The speed of an arrow at its start, in tiles per second, as the game client shows it.
    /// </summary>
    private const double StartSpeed = 3;

    /// <summary>
    /// How many times faster an arrow gets each frame of the game client.
    /// </summary>
    private const double SpeedUpPerFrame = 1.2;

    /// <summary>
    /// The game client's frames per second.
    /// </summary>
    private const double FramesPerSecond = 25;

    /// <summary>
    /// The distance to the target within which others are hit, too.
    /// </summary>
    private const double SamePlaceDistance = 1;

    /// <summary>
    /// The time between the starts of two arrows.
    /// </summary>
    private static readonly TimeSpan ArrowInterval = TimeSpan.FromMilliseconds(120);

    /// <summary>
    /// The time between the cast and the start of the first arrow.
    /// </summary>
    private static readonly TimeSpan StartDelay = TimeSpan.FromMilliseconds(80);

    /// <inheritdoc />
    public override short Key => 283;

    /// <inheritdoc />
    public MagicArrowSkillConfiguration? Configuration { get; set; }

    /// <inheritdoc />
    public virtual object CreateDefaultConfig() => new MagicArrowSkillConfiguration();

    /// <summary>
    /// Gets the time which an arrow needs for the distance.
    /// </summary>
    /// <param name="distance">The distance in tiles.</param>
    /// <returns>The time.</returns>
    internal static TimeSpan GetFlightTime(double distance)
    {
        var frames = Math.Log(1 + (distance / StartSpeed * FramesPerSecond * (SpeedUpPerFrame - 1))) / Math.Log(SpeedUpPerFrame);
        return TimeSpan.FromSeconds(frames / FramesPerSecond);
    }

    /// <inheritdoc />
    protected override ValueTask<(HitInfo? HitInfo, bool Success)> HitTargetAsync(Player player, IAttackable target, SkillEntry skillEntry, bool isCombo)
    {
        player.LastAttackedTarget.SetTarget(target);
        _ = Task.Run(async () =>
        {
            try
            {
                await this.ShootAsync(player, target, skillEntry, isCombo).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                player.Logger.LogError(ex, "Error during the hits of a magic arrow.");
            }
        });

        return ValueTask.FromResult<(HitInfo?, bool)>((null, false));
    }

    private static bool CanHit(Player player, GameMap map, IAttackable target)
    {
        return player.IsAlive && player.CurrentMap == map && target.CurrentMap == map
            && target.IsAlive && target.IsActive() && !target.IsAtSafezone();
    }

    private static async ValueTask ShowArrowAsync(Player player, IAttackable target, Skill skill)
    {
        if (target.IsAlive)
        {
            await AreaSkillAttackAction.ShowTargetsAsync(player, skill, [target]).ConfigureAwait(false);
        }
    }

    private static async ValueTask HitAsync(Player player, GameMap map, IAttackable target, SkillEntry skillEntry, bool isCombo, MagicArrowSkillConfiguration configuration)
    {
        if (!CanHit(player, map, target))
        {
            return;
        }

        var others = AreaSkillTargetSelector.WhereAttackableByDefault(map.GetAttackablesInRange(target.Position, 1), player, skillEntry.Skill!)
            .Where(other => other != target && other.IsAlive && other.GetDistanceTo(target) < SamePlaceDistance);
        foreach (var hitTarget in others.Prepend(target).Take(configuration.MaximumTargetsPerArrow).ToList())
        {
            for (var hit = 0; hit < configuration.HitsPerArrow && hitTarget.IsAlive; hit++)
            {
                var hitInfo = await hitTarget.AttackByAsync(player, skillEntry, isCombo).ConfigureAwait(false);
                await hitTarget.TryApplyElementalEffectsAsync(player, skillEntry, hitInfo).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Shows and applies the arrows in the order in which they start and arrive.
    /// </summary>
    private async Task ShootAsync(Player player, IAttackable target, SkillEntry skillEntry, bool isCombo)
    {
        if (player.CurrentMap is not { } map || skillEntry.Skill is not { } skill)
        {
            return;
        }

        var configuration = this.Configuration ??= (MagicArrowSkillConfiguration)this.CreateDefaultConfig();
        var flightTime = StartDelay + GetFlightTime(player.GetDistanceTo(target));
        var starts = Enumerable.Range(0, configuration.ArrowCount).Select(arrow => ArrowInterval * arrow).ToList();
        var steps = starts.Select(start => (Time: start, IsHit: false))
            .Concat(starts.Select(start => (Time: start + flightTime, IsHit: true)))
            .OrderBy(step => step.Time);

        var elapsed = TimeSpan.Zero;
        foreach (var (time, isHit) in steps)
        {
            if (time > elapsed)
            {
                await Task.Delay(time - elapsed).ConfigureAwait(false);
                elapsed = time;
            }

            if (isHit)
            {
                await HitAsync(player, map, target, skillEntry, isCombo, configuration).ConfigureAwait(false);
            }
            else
            {
                await ShowArrowAsync(player, target, skill).ConfigureAwait(false);
            }
        }
    }
}
