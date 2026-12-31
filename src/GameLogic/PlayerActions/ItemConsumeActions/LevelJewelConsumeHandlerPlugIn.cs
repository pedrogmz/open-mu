// <copyright file="LevelJewelConsumeHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Consume handler for the jewel of level, which raises the level of items from +9 to +15.
/// </summary>
[Guid("73D4EF75-E382-4F75-84F2-D47293B10388")]
[PlugIn]
[Display(Name = nameof(PlugInResources.LevelJewelConsumeHandlerPlugIn_Name), Description = nameof(PlugInResources.LevelJewelConsumeHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
public class LevelJewelConsumeHandlerPlugIn : UpgradeItemLevelJewelConsumeHandlerPlugIn<UpgradeItemLevelConfiguration>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LevelJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    public LevelJewelConsumeHandlerPlugIn()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LevelJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    /// <param name="randomizer">The randomizer.</param>
    internal LevelJewelConsumeHandlerPlugIn(IRandomizer randomizer)
        : base(randomizer)
    {
    }

    /// <inheritdoc />
    public override ItemIdentifier Key => ItemConstants.JewelOfLevel;

    /// <inheritdoc />
    public override object CreateDefaultConfig() => new UpgradeItemLevelConfiguration
    {
        MinimumLevel = 9,
        MaximumLevel = 14,
        SuccessRatePercentage = 75,
        SuccessRateBonusWithLuckPercentage = 25,

        // An item never falls back to +0.
        ResetToLevel0WhenFailMinLevel = byte.MaxValue,
    };

    /// <inheritdoc />
    protected override bool KeepsLevelAfterFailure(Item item)
        => item.Level <= this.Configuration!.MinimumLevel || base.KeepsLevelAfterFailure(item);
}
