// <copyright file="StoredMarketListingPage.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Market;

/// <summary>A page of the listings of the market.</summary>
/// <param name="Listings">The listings of the page.</param>
/// <param name="ForSale">The number of matching listings which are for sale.</param>
/// <param name="Expired">The number of matching listings which are expired and wait for their seller.</param>
/// <remarks>The numbers don't depend on <see cref="MarketListingFilter.IsExpired"/>.</remarks>
public sealed record StoredMarketListingPage(IReadOnlyList<StoredMarketListing> Listings, int ForSale, int Expired);
