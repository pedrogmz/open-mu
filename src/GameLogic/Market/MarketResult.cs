// <copyright file="MarketResult.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// The result of an action on the market.
/// </summary>
public enum MarketResult
{
    /// <summary>
    /// The action was carried out and saved.
    /// </summary>
    Success,

    /// <summary>
    /// The market is closed, or the player isn't talking to the NPC of the market.
    /// </summary>
    NotAvailable,

    /// <summary>
    /// The inventory has no item at the given slot, or the item is worn or offered in the personal store.
    /// </summary>
    ItemNotFound,

    /// <summary>
    /// The item can't be sold to other players.
    /// </summary>
    ItemNotSellable,

    /// <summary>
    /// The price is too low or too high.
    /// </summary>
    PriceNotAllowed,

    /// <summary>
    /// The account has too many items on the market.
    /// </summary>
    TooManyListings,

    /// <summary>
    /// The listing doesn't exist anymore, e.g. because someone else bought the item.
    /// </summary>
    ListingNotFound,

    /// <summary>
    /// The player tried to buy an item of the own account.
    /// </summary>
    OwnListing,

    /// <summary>
    /// The account doesn't have enough coins.
    /// </summary>
    NotEnoughCoins,

    /// <summary>
    /// The item doesn't fit into the inventory.
    /// </summary>
    InventoryFull,

    /// <summary>
    /// The action couldn't be saved, so nothing was changed.
    /// </summary>
    Failed,

    /// <summary>
    /// It's not known whether the action was saved. The player was disconnected, so that the state of the database applies.
    /// </summary>
    Disconnected,
}
