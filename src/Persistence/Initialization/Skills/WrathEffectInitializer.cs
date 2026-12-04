// <copyright file="WrathEffectInitializer.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Skills;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Attributes;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Interfaces;

/// <summary>
/// Initializer for the wrath buff effect of the grow lancer.
/// </summary>
public class WrathEffectInitializer : InitializerBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WrathEffectInitializer"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public WrathEffectInitializer(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc />
    public override void Initialize()
    {
        var magicEffect = this.Context.CreateNew<MagicEffectDefinition>();
        this.GameConfiguration.MagicEffects.Add(magicEffect);
        magicEffect.Number = (short)MagicEffectNumber.Wrath;
        magicEffect.Name = LocalizedString.FromResource(() => MagicEffectNames.WrathSkillEffect);
        magicEffect.InformObservers = true;
        magicEffect.SubType = 81;
        magicEffect.SendDuration = false;
        magicEffect.StopByDeath = true;
        magicEffect.Duration = this.Context.CreateNew<PowerUpDefinitionValue>();
        magicEffect.Duration.ConstantValue.Value = 600; // 600 seconds

        // The buff gives (strength + agility) / 3 base damage
        var powerUpDefinition = this.Context.CreateNew<PowerUpDefinition>();
        magicEffect.PowerUpDefinitions.Add(powerUpDefinition);
        powerUpDefinition.TargetAttribute = Stats.BaseDamageBonus.GetPersistent(this.GameConfiguration);
        powerUpDefinition.Boost = this.Context.CreateNew<PowerUpDefinitionValue>();
        powerUpDefinition.Boost.ConstantValue.AggregateType = AggregateType.AddRaw;

        var boostPerStrengthAndAgility = this.Context.CreateNew<AttributeRelationship>();
        boostPerStrengthAndAgility.InputAttribute = Stats.TotalStrengthAndAgility.GetPersistent(this.GameConfiguration);
        boostPerStrengthAndAgility.InputOperator = InputOperator.Multiply;
        boostPerStrengthAndAgility.InputOperand = 1f / 3f; // one damage per 3 strength and agility
        powerUpDefinition.Boost.RelatedValues.Add(boostPerStrengthAndAgility);

        // In exchange, it reduces the defense by 5 %
        var powerUpDefinition2 = this.Context.CreateNew<PowerUpDefinition>();
        magicEffect.PowerUpDefinitions.Add(powerUpDefinition2);
        powerUpDefinition2.TargetAttribute = Stats.DefenseDecrement.GetPersistent(this.GameConfiguration);
        powerUpDefinition2.Boost = this.Context.CreateNew<PowerUpDefinitionValue>();
        powerUpDefinition2.Boost.ConstantValue.Value = 0.95f;
        powerUpDefinition2.Boost.ConstantValue.AggregateType = AggregateType.Multiplicate;
    }
}
