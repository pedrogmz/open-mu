// <copyright file="EquipmentJewelConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

/// <summary>
/// The configuration of a jewel which is used on a piece of equipment.
/// </summary>
public class EquipmentJewelConfiguration
{
    /// <summary>
    /// Gets or sets the success rate, in percent. The jewel is also used up when it fails.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.EquipmentJewelConfiguration_SuccessRatePercentage_Name), Description = nameof(PlugInResources.EquipmentJewelConfiguration_SuccessRatePercentage_Description))]
    public int SuccessRatePercentage { get; set; } = 100;
}
