// <copyright file="CircleShieldPlugInConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns;

/// <summary>
/// Configuration for the <see cref="CircleShieldPlugIn"/>.
/// </summary>
/// <remarks>
/// The default values are those of season 22: a chance of 40 percent to lose 10 AG.
/// </remarks>
public class CircleShieldPlugInConfiguration
{
    /// <summary>
    /// The default number of the magic effect of the 'Circle Shield' buff.
    /// </summary>
    internal const short DefaultMagicEffectNumber = 175;

    /// <summary>
    /// Gets or sets the number of the magic effect of the 'Circle Shield' buff.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.CircleShieldPlugInConfiguration_MagicEffectNumber_Name))]
    public short MagicEffectNumber { get; set; } = DefaultMagicEffectNumber;

    /// <summary>
    /// Gets or sets the chance in percent that the attacker loses ability points (AG) with a hit.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.CircleShieldPlugInConfiguration_ChancePercent_Name))]
    public int ChancePercent { get; set; } = 40;

    /// <summary>
    /// Gets or sets the ability points (AG) which the attacker loses.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.CircleShieldPlugInConfiguration_AbilityLoss_Name))]
    public int AbilityLoss { get; set; } = 10;
}
