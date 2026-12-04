// <copyright file="ObsidianEffectInitializer.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Skills;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Attributes;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Interfaces;

/// <summary>
/// Initializer for the obsidian buff effect of the grow lancer.
/// </summary>
public class ObsidianEffectInitializer : InitializerBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ObsidianEffectInitializer"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public ObsidianEffectInitializer(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc />
    public override void Initialize()
    {
        var magicEffect = this.Context.CreateNew<MagicEffectDefinition>();
        this.GameConfiguration.MagicEffects.Add(magicEffect);
        magicEffect.Number = (short)MagicEffectNumber.Obsidian;
        magicEffect.Name = LocalizedString.FromResource(() => MagicEffectNames.ObsidianSkillEffect);
        magicEffect.InformObservers = true;
        magicEffect.SubType = 80;
        magicEffect.SendDuration = false;
        magicEffect.StopByDeath = true;
        magicEffect.Duration = this.Context.CreateNew<PowerUpDefinitionValue>();
        magicEffect.Duration.ConstantValue.Value = 240; // 240 seconds

        // The buff gives strength / 20 skill damage
        var powerUpDefinition = this.Context.CreateNew<PowerUpDefinition>();
        magicEffect.PowerUpDefinitions.Add(powerUpDefinition);
        powerUpDefinition.TargetAttribute = Stats.SkillDamageBonus.GetPersistent(this.GameConfiguration);
        powerUpDefinition.Boost = this.Context.CreateNew<PowerUpDefinitionValue>();
        powerUpDefinition.Boost.ConstantValue.AggregateType = AggregateType.AddRaw;

        var boostPerStrength = this.Context.CreateNew<AttributeRelationship>();
        boostPerStrength.InputAttribute = Stats.TotalStrength.GetPersistent(this.GameConfiguration);
        boostPerStrength.InputOperator = InputOperator.Multiply;
        boostPerStrength.InputOperand = 1f / 20f; // one skill damage per 20 strength
        powerUpDefinition.Boost.RelatedValues.Add(boostPerStrength);
    }
}
