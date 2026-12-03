// <copyright file="IllusionBladeEffectInitializer.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Skills;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Attributes;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Interfaces;

/// <summary>
/// Initializer for the illusion blade buff effect of the illusion knight.
/// </summary>
public class IllusionBladeEffectInitializer : InitializerBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IllusionBladeEffectInitializer"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public IllusionBladeEffectInitializer(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc />
    public override void Initialize()
    {
        var magicEffect = this.Context.CreateNew<MagicEffectDefinition>();
        this.GameConfiguration.MagicEffects.Add(magicEffect);
        magicEffect.Number = (short)MagicEffectNumber.IllusionBlade;
        magicEffect.Name = LocalizedString.FromResource(() => MagicEffectNames.IllusionBladeSkillEffect);
        magicEffect.InformObservers = true;
        magicEffect.SubType = 84;
        magicEffect.SendDuration = false;
        magicEffect.StopByDeath = true;
        magicEffect.Duration = this.Context.CreateNew<PowerUpDefinitionValue>();
        magicEffect.Duration.ConstantValue.Value = 600; // 600 seconds

        // The buff gives agility / 100 attack speed
        var powerUpDefinition = this.Context.CreateNew<PowerUpDefinition>();
        magicEffect.PowerUpDefinitions.Add(powerUpDefinition);
        powerUpDefinition.TargetAttribute = Stats.AttackSpeedAny.GetPersistent(this.GameConfiguration);
        powerUpDefinition.Boost = this.Context.CreateNew<PowerUpDefinitionValue>();
        powerUpDefinition.Boost.ConstantValue.AggregateType = AggregateType.AddRaw;

        var boostPerAgility = this.Context.CreateNew<AttributeRelationship>();
        boostPerAgility.InputAttribute = Stats.TotalAgility.GetPersistent(this.GameConfiguration);
        boostPerAgility.InputOperator = InputOperator.Multiply;
        boostPerAgility.InputOperand = 1f / 100f; // one attack speed per 100 agility
        powerUpDefinition.Boost.RelatedValues.Add(boostPerAgility);
    }
}
