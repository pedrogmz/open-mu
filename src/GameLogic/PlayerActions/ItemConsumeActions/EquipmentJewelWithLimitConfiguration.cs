// <copyright file="EquipmentJewelWithLimitConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

/// <summary>
/// The configuration of a jewel which adds something to a piece of equipment, up to a limit.
/// </summary>
public class EquipmentJewelWithLimitConfiguration : EquipmentJewelConfiguration
{
    /// <summary>
    /// Gets or sets how many of what the jewel adds an item can have.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.EquipmentJewelWithLimitConfiguration_MaximumCount_Name), Description = nameof(PlugInResources.EquipmentJewelWithLimitConfiguration_MaximumCount_Description))]
    public int MaximumCount { get; set; }
}
