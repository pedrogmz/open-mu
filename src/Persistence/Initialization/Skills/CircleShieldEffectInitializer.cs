// <copyright file="CircleShieldEffectInitializer.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Skills;

using MUnique.OpenMU.DataModel.Attributes;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Interfaces;

/// <summary>
/// Initializer for the circle shield buff effect of the grow lancer.
/// </summary>
/// <remarks>
/// The effect doesn't power up any attribute. While it's active, a player who hits the grow lancer
/// may lose ability points (AG), which the <c>CircleShieldPlugIn</c> of the game logic applies.
/// </remarks>
public class CircleShieldEffectInitializer : InitializerBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CircleShieldEffectInitializer"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public CircleShieldEffectInitializer(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc />
    public override void Initialize()
    {
        var magicEffect = this.Context.CreateNew<MagicEffectDefinition>();
        this.GameConfiguration.MagicEffects.Add(magicEffect);
        magicEffect.Number = (short)MagicEffectNumber.CircleShield;
        magicEffect.Name = LocalizedString.FromResource(() => MagicEffectNames.CircleShieldSkillEffect);
        magicEffect.InformObservers = true;
        magicEffect.SubType = 85;
        magicEffect.SendDuration = false;
        magicEffect.StopByDeath = true;
        magicEffect.Duration = this.Context.CreateNew<PowerUpDefinitionValue>();
        magicEffect.Duration.ConstantValue.Value = 30; // 30 seconds
    }
}
