// <copyright file="CircleShieldPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Lets a player who hits a player with an active 'Circle Shield' buff of the grow lancer lose ability points (AG) by chance.
/// </summary>
/// <remarks>
/// Only hits of players count: monsters have no AG. Reflected damage isn't a hit of the attacker, so it doesn't count either.
/// The strengthener and mastery of the skill in season 22, which increase the AG loss and the chance, are not implemented.
/// </remarks>
[PlugIn]
[Display(Name = nameof(PlugInResources.CircleShieldPlugIn_Name), Description = nameof(PlugInResources.CircleShieldPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("C0C17C5D-C0AD-43A0-A4E8-33EA0F814FC5")]
public class CircleShieldPlugIn : IAttackableGotHitPlugIn, ISupportCustomConfiguration<CircleShieldPlugInConfiguration>, ISupportDefaultCustomConfiguration
{
    private static readonly CircleShieldPlugInConfiguration DefaultConfiguration = new();

    /// <inheritdoc />
    public CircleShieldPlugInConfiguration? Configuration { get; set; }

    /// <inheritdoc />
    public object CreateDefaultConfig() => new CircleShieldPlugInConfiguration();

    /// <inheritdoc />
    public async ValueTask AttackableGotHitAsync(IAttackable attackable, IAttacker attacker, HitInfo hitInfo)
    {
        if (attackable is not Player defender
            || attacker is not Player attackerPlayer
            || defender == attackerPlayer
            || hitInfo.Attributes.HasFlag(DamageAttributes.Reflected))
        {
            return;
        }

        var configuration = this.Configuration ?? DefaultConfiguration;
        if (configuration.AbilityLoss <= 0
            || !defender.MagicEffectList.ContainsEffect(configuration.MagicEffectNumber)
            || !Rand.NextRandomBool(configuration.ChancePercent))
        {
            return;
        }

        await ReduceAbilityAsync(attackerPlayer, configuration.AbilityLoss).ConfigureAwait(false);
    }

    private static async ValueTask ReduceAbilityAsync(Player player, int abilityLoss)
    {
        try
        {
            await player.ReduceAsync(Stats.CurrentAbility, abilityLoss).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            player.Logger.LogError(ex, "Couldn't reduce the ability of {player} by the circle shield.", player);
        }
    }
}
