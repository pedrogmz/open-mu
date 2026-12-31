// <copyright file="ItemRarityFeaturePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The effects of the item rarities which happen in a fight: the ones of a hit, a received hit and a kill.
/// It also holds the configuration of all effects.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.ItemRarityFeaturePlugIn_Name), Description = nameof(PlugInResources.ItemRarityFeaturePlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("5D0A3C3B-6D0B-4C43-9B57-6C1D3B0E7A41")]
public class ItemRarityFeaturePlugIn : IFeaturePlugIn, IAttackerHitTargetPlugIn, IAttackableGotHitPlugIn, IAttackableGotKilledPlugIn, ISupportCustomConfiguration<ItemRarityConfiguration>, ISupportDefaultCustomConfiguration
{
    private static readonly ItemRarityConfiguration DefaultConfiguration = new();

    /// <inheritdoc />
    public ItemRarityConfiguration? Configuration { get; set; }

    /// <summary>
    /// Gets the configuration of the game context.
    /// </summary>
    /// <param name="gameContext">The game context.</param>
    /// <returns>The configuration.</returns>
    public static ItemRarityConfiguration GetConfiguration(IGameContext gameContext)
        => gameContext.FeaturePlugIns?.GetPlugIn<ItemRarityFeaturePlugIn>()?.Configuration ?? DefaultConfiguration;

    /// <inheritdoc />
    public object CreateDefaultConfig() => new ItemRarityConfiguration();

    /// <inheritdoc />
    public async ValueTask AttackerHitTargetAsync(IAttacker attacker, IAttackable target, HitInfo hitInfo, SkillEntry? skill)
    {
        if (attacker is Player player && hitInfo.TotalDamage > 0)
        {
            await ItemRarityCombat.OnHitAsync(player, target, hitInfo).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public async ValueTask AttackableGotHitAsync(IAttackable attackable, IAttacker attacker, HitInfo hitInfo)
    {
        const DamageAttributes ignored = DamageAttributes.Reflected | DamageAttributes.Poison | DamageAttributes.Bleed;
        if (attackable is Player player && hitInfo.TotalDamage > 0 && (hitInfo.Attributes & ignored) == 0)
        {
            await ItemRarityCombat.OnGotHitAsync(player, attacker, hitInfo).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public async ValueTask AttackableGotKilledAsync(IAttackable killed, IAttacker? killer)
    {
        await ItemRarityCombat.OnKilledAsync(killed, killer).ConfigureAwait(false);
    }
}
