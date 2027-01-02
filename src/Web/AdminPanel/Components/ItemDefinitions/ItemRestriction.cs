// <copyright file="ItemRestriction.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Components.ItemDefinitions;

using MUnique.OpenMU.DataModel.Configuration.Items;

/// <summary>
/// A restriction of an <see cref="ItemDefinition"/> by which the list can be filtered.
/// </summary>
public enum ItemRestriction
{
    /// <summary>
    /// The item can't be traded.
    /// </summary>
    NotTradable,

    /// <summary>
    /// The item can't be dropped to the ground.
    /// </summary>
    NotDroppable,

    /// <summary>
    /// The item can't be stored in the vault.
    /// </summary>
    NotStorable,

    /// <summary>
    /// The item can't be sold to a merchant.
    /// </summary>
    NotSellableToNpc,

    /// <summary>
    /// The item can't be offered in a personal store.
    /// </summary>
    NotSellableInStore,

    /// <summary>
    /// The item is bound to the character.
    /// </summary>
    BoundToCharacter,

    /// <summary>
    /// The item is a quest item.
    /// </summary>
    QuestItem,
}
