// <copyright file="ItemRarityPowerUps.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic.Attributes;

/// <summary>
/// The rarities which change attributes of the player, or grant skills, while the item is worn.
/// The other ones are handled by <see cref="ItemRarityCombat"/> and by the actions which they affect.
/// </summary>
public static class ItemRarityPowerUps
{
    private const short SwellLifeSkillNumber = 48;
    private const short SoulBarrierSkillNumber = 16;
    private const short GreaterDamageSkillNumber = 28;
    private const short GreaterDefenseSkillNumber = 27;
    private const short HealSkillNumber = 26;

    private const short CriticalDamageIncreaseEffectNumber = 5;
    private const short IncreaseHealthEffectNumber = 130;
    private const short IncreaseBlockEffectNumber = 131;
    private const short IgnoreDefenseEffectNumber = 129;

    /// <summary>
    /// Gets the power-ups of the rarity.
    /// </summary>
    /// <param name="link">The link of the rarity.</param>
    /// <param name="attributes">The attributes of the player who wears the item.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    /// <returns>The power-ups.</returns>
    public static IEnumerable<PowerUpWrapper> GetPowerUps(ItemOptionLink link, AttributeSystem attributes, GameConfiguration gameConfiguration)
    {
        if (link.GetRarityDefinition() is not { } definition)
        {
            return [];
        }

        if (GetEffectNumber(definition.Kind) is { } effectNumber)
        {
            return gameConfiguration.MagicEffects.FirstOrDefault(effect => effect.Number == effectNumber)?.PowerUpDefinitions
                .SelectMany(powerUp => PowerUpWrapper.CreateByPowerUpDefinition(powerUp, attributes)) ?? [];
        }

        return GetBoosts(definition.Kind, definition.GetValue(link.Level))
            .Select(boost => new PowerUpWrapper(new SimpleElement(boost.Value, boost.AggregateType), boost.Target, attributes));
    }

    /// <summary>
    /// Gets the skills which the rarities of the item grant.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    /// <returns>The skills.</returns>
    public static IEnumerable<Skill> GetRaritySkills(this Item item, GameConfiguration gameConfiguration)
    {
        foreach (var link in item.GetRarities())
        {
            short? number = (ItemRarityKind)link.ItemOption!.Number switch
            {
                ItemRarityKind.SkillSwellLife => SwellLifeSkillNumber,
                ItemRarityKind.SkillSoulBarrier => SoulBarrierSkillNumber,
                ItemRarityKind.SkillGreaterDamage => GreaterDamageSkillNumber,
                ItemRarityKind.SkillGreaterDefense => GreaterDefenseSkillNumber,
                ItemRarityKind.SkillHeal => HealSkillNumber,
                _ => null,
            };
            if (number is not null && gameConfiguration.Skills.FirstOrDefault(skill => skill.Number == number) is { } skill)
            {
                yield return skill;
            }
        }
    }

    /// <summary>
    /// Gets the rarity which grants the skill.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    /// <returns>The rarity, or <see langword="null"/> when none does.</returns>
    public static ItemRarityKind? GetGrantingRarity(short skillNumber) => skillNumber switch
    {
        SwellLifeSkillNumber => ItemRarityKind.SkillSwellLife,
        SoulBarrierSkillNumber => ItemRarityKind.SkillSoulBarrier,
        GreaterDamageSkillNumber => ItemRarityKind.SkillGreaterDamage,
        GreaterDefenseSkillNumber => ItemRarityKind.SkillGreaterDefense,
        HealSkillNumber => ItemRarityKind.SkillHeal,
        _ => null,
    };

    private static short? GetEffectNumber(ItemRarityKind kind)
    {
        return kind switch
        {
            ItemRarityKind.BuffHealth => IncreaseHealthEffectNumber,
            ItemRarityKind.BuffCriticalDamage => CriticalDamageIncreaseEffectNumber,
            ItemRarityKind.BuffIgnoreDefense => IgnoreDefenseEffectNumber,
            ItemRarityKind.BuffBlock => IncreaseBlockEffectNumber,
            _ => null,
        };
    }

    private static IEnumerable<(AttributeDefinition Target, float Value, AggregateType AggregateType)> GetBoosts(ItemRarityKind kind, float value)
    {
        var fraction = value / 100;
        (AttributeDefinition, float, AggregateType) Add(AttributeDefinition target, float amount) => (target, amount, AggregateType.AddRaw);
        (AttributeDefinition, float, AggregateType) Multiply(AttributeDefinition target, float factor) => (target, factor, AggregateType.Multiplicate);

        return kind switch
        {
            ItemRarityKind.EagleEye => [Add(Stats.CriticalDamageChance, fraction), Add(Stats.ExcellentDamageChance, 0.05f)],
            ItemRarityKind.CriticalEdge => [Add(Stats.CriticalDamageChance, fraction)],
            ItemRarityKind.ExcellentEdge => [Add(Stats.ExcellentDamageChance, fraction)],
            ItemRarityKind.DoubleHit => [Add(Stats.DoubleDamageChance, fraction)],
            ItemRarityKind.Pierce => [Add(Stats.DefenseIgnoreChance, fraction)],
            ItemRarityKind.BuffBerserker => [Multiply(Stats.DefenseFinal, 0.8f)],
            ItemRarityKind.Overload => [Add(Stats.ManaUsageReduction, -0.1f)],
            ItemRarityKind.Midas => [Multiply(Stats.MoneyAmountRate, 1 + fraction)],
            ItemRarityKind.Harvest => [Add(Stats.BonusExperienceRate, fraction)],
            ItemRarityKind.Glass => [Multiply(Stats.DefenseFinal, 0.8f)],
            ItemRarityKind.Gluttony => [Multiply(Stats.MaximumHealth, 1 + fraction), Add(Stats.AttackSpeedAny, -20)],
            ItemRarityKind.Greed => [Multiply(Stats.MoneyAmountRate, 1 + fraction)],
            ItemRarityKind.Pact => [Multiply(Stats.ManaRecoveryMultiplier, 0.7f)],
            ItemRarityKind.Brittle => [Multiply(Stats.DefenseFinal, 1.2f)],
            ItemRarityKind.Phantom => [Multiply(Stats.DefenseRatePvm, 1 + fraction), Multiply(Stats.DefenseRatePvp, 1 + fraction)],
            ItemRarityKind.DeadWeight => [Multiply(Stats.DefenseFinal, 1 + fraction), Multiply(Stats.MovementSpeedFactor, 0.7f)],
            ItemRarityKind.Vampire => [Multiply(Stats.HealthRecoveryMultiplier, 0), Multiply(Stats.HealthRecoveryAbsolute, 0)],
            ItemRarityKind.FireMantle => [Add(Stats.FireResistance, value)],
            ItemRarityKind.IceMantle => [Add(Stats.IceResistance, value)],
            ItemRarityKind.LightningMantle => [Add(Stats.LightningResistance, value)],
            ItemRarityKind.PoisonMantle => [Add(Stats.PoisonResistance, value)],
            ItemRarityKind.WaterMantle => [Add(Stats.WaterResistance, value)],
            ItemRarityKind.FireFalcon => [Add(Stats.RavenCriticalDamageChance, fraction)],
            ItemRarityKind.Tamer => [Add(Stats.SummonedMonsterHealthIncrease, fraction), Add(Stats.SummonedMonsterDefenseIncrease, 0.25f)],
            ItemRarityKind.IronSkin => [Multiply(Stats.DefenseFinal, 1 + fraction)],
            ItemRarityKind.Reflexes => [Multiply(Stats.DefenseRatePvp, 1 + fraction)],
            ItemRarityKind.Heart => [Multiply(Stats.MaximumHealth, 1 + fraction)],
            ItemRarityKind.Mind => [Multiply(Stats.MaximumMana, 1 + fraction)],
            ItemRarityKind.Endurance => [Multiply(Stats.MaximumShield, 1 + fraction)],

            // Most characters have no natural health recovery which could be multiplied, so it also gives a bit of its own.
            ItemRarityKind.Regeneration => [Multiply(Stats.HealthRecoveryMultiplier, 1 + fraction), Add(Stats.HealthRecoveryMultiplier, fraction / 100)],
            ItemRarityKind.Flow => [Multiply(Stats.ManaRecoveryMultiplier, 1 + fraction)],
            ItemRarityKind.Thrift => [Add(Stats.ManaUsageReduction, fraction)],
            ItemRarityKind.Breath => [Add(Stats.AbilityUsageReduction, fraction)],
            ItemRarityKind.Sprinter => [Add(Stats.AttackSpeedAny, value)],
            _ => [],
        };
    }
}
