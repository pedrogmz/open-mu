// <copyright file="StoredMarketTransaction.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Market;

using MUnique.OpenMU.DataModel.Entities;

/// <summary>A sale, or the return of an item to its seller.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Timestamp">The UTC time.</param>
/// <param name="Seller">The seller.</param>
/// <param name="Buyer">The buyer, if the item was sold.</param>
/// <param name="ItemId">The identifier of the item.</param>
/// <param name="ItemDescription">The description of the item, in English.</param>
/// <param name="Price">The price.</param>
/// <param name="Commission">The part of the price which the seller didn't get.</param>
public sealed record StoredMarketTransaction(Guid Id, MarketTransactionKind Kind, DateTime Timestamp, MarketTrader Seller, MarketTrader? Buyer, Guid ItemId, string ItemDescription, int Price, int Commission);
