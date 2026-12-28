// <copyright file="MarketListingPage.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// A page of the listings which were found on the market.
/// </summary>
/// <param name="Listings">The listings of the page.</param>
/// <param name="Page">The number of the page, beginning with 0.</param>
/// <param name="PageCount">The number of pages; at least 1.</param>
/// <param name="TotalCount">The number of listings on all pages.</param>
public sealed record MarketListingPage(IReadOnlyList<MarketListing> Listings, int Page, int PageCount, int TotalCount);
