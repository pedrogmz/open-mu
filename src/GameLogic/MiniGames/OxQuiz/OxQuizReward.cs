// <copyright file="OxQuizReward.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using MUnique.OpenMU.DataModel.Configuration.Items;

/// <summary>
/// A reward which every winner of the OX event gets. It's either an item or an amount of a cash shop coin.
/// </summary>
public class OxQuizReward
{
    /// <summary>
    /// Gets or sets the item. If it's not set, the reward consists of coins.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizReward_Item_Name), Description = nameof(PlugInResources.OxQuizReward_Item_Description), Order = 1)]
    public ItemDefinition? Item { get; set; }

    /// <summary>
    /// Gets or sets the level of the item.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizReward_ItemLevel_Name), Order = 2)]
    public byte ItemLevel { get; set; }

    /// <summary>
    /// Gets or sets the type of the coins, if no item is set.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizReward_CoinType_Name), Description = nameof(PlugInResources.OxQuizReward_CoinType_Description), Order = 3)]
    public CashShopCoinType CoinType { get; set; } = CashShopCoinType.GoblinPoints;

    /// <summary>
    /// Gets or sets the amount of coins or items.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizReward_Amount_Name), Description = nameof(PlugInResources.OxQuizReward_Amount_Description), Order = 4)]
    [Range(1, int.MaxValue)]
    public int Amount { get; set; } = 1;

    /// <inheritdoc />
    public override string ToString() => $"{this.Amount} x {this.Item?.Name.ValueInNeutralLanguage ?? this.CoinType.ToString()}";
}
