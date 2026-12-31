// <copyright file="IllusionAvatarSkillPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

using System.Runtime.InteropServices;
using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles the illusion avatar skill of the illusion knight class. It puts a copy of the player on the aimed tile, which fights with
/// the damage and the life of the player, as in season 22.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.IllusionAvatarSkillPlugIn_Name), Description = nameof(PlugInResources.IllusionAvatarSkillPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("A1F0C7B4-52C7-4E0B-8B5E-3D3B0E7E2918")]
public class IllusionAvatarSkillPlugIn : IAreaSkillPerformer
{
    /// <summary>
    /// The number of the monster definition of the avatar.
    /// </summary>
    internal const short AvatarNumber = 918;

    private const double MinimumDamageFactor = 1.5;

    private const double MaximumDamageFactor = 2;

    /// <summary>
    /// The number of levels of the player for which the avatar gets the life of the player once.
    /// </summary>
    private const double LevelsPerLife = 20;

    /// <summary>
    /// How much farther than the range of the skill the aimed tile can be, because the player may have moved in the meantime.
    /// </summary>
    private const int RangeTolerance = 2;

    /// <inheritdoc />
    public virtual short Key => 291;

    /// <inheritdoc />
    public bool CanPerform(Player player)
    {
        return player.CurrentMiniGame?.Definition.Type != MiniGameType.ChaosCastle;
    }

    /// <inheritdoc />
    public async ValueTask PerformAsync(Player player, SkillEntry skillEntry, Point targetAreaCenter, byte rotation)
    {
        if (player.CurrentMap is not { } map
            || player.Attributes is not { } attributes
            || skillEntry.Skill is not { } skill
            || player.GameContext.Configuration.Monsters.FirstOrDefault(m => m.Number == AvatarNumber) is not { } definition)
        {
            return;
        }

        var position = map.Terrain.WalkMap[targetAreaCenter.X, targetAreaCenter.Y] && player.IsInRange(targetAreaCenter, skill.Range + RangeTolerance)
            ? targetAreaCenter
            : player.Position;

        // The master skill adds its value to the range.
        var attackRange = definition.AttackRange + (int)skillEntry.CalculateValue();
        var health = (int)Math.Min(int.MaxValue, Math.Max(1, attributes[Stats.TotalLevel] / LevelsPerLife * attributes[Stats.MaximumHealth]));

        await player.RemoveSummonAsync().ConfigureAwait(false);
        await player.CreateSummonedMonsterAsync(
            definition,
            new IllusionAvatarIntelligence(player, attackRange),
            position,
            health,
            [
                (Stats.MinimumPhysBaseDmg, (float)(attributes[Stats.MinimumPhysBaseDmg] * MinimumDamageFactor)),
                (Stats.MaximumPhysBaseDmg, (float)(attributes[Stats.MaximumPhysBaseDmg] * MaximumDamageFactor)),
                (Stats.CriticalDamageChance, attributes[Stats.CriticalDamageChance]),
                (Stats.ExcellentDamageChance, attributes[Stats.ExcellentDamageChance]),
            ]).ConfigureAwait(false);
    }
}
