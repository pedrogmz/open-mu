// <copyright file="MarketListingSearch.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Operations.Market;

using MUnique.OpenMU.Persistence.Market;

/// <summary>What to find among the items on the market. Values which are <c>null</c> or empty don't restrict anything.</summary>
/// <param name="Item">A part of the item name, in any language.</param>
/// <param name="Seller">A part of the name of the selling character or its account.</param>
/// <param name="IsExpired">Whether only the expired listings are found, or only the ones which are for sale.</param>
/// <param name="Order">The order.</param>
public sealed record MarketListingSearch(string? Item = null, string? Seller = null, bool? IsExpired = null, MarketListingOrder Order = MarketListingOrder.Newest);
