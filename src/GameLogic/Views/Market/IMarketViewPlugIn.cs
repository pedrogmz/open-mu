// <copyright file="IMarketViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Views.Market;

using MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// Interface of a view whose implementation shows the windows of the market.
/// </summary>
public interface IMarketViewPlugIn : IViewPlugIn
{
    /// <summary>
    /// Shows whether the market is open, and the coins of the account.
    /// </summary>
    /// <param name="state">The state.</param>
    ValueTask ShowStateAsync(MarketState state);

    /// <summary>
    /// Shows the listings which were found by a search.
    /// </summary>
    /// <param name="page">The page of the found listings.</param>
    /// <param name="token">The token of the search.</param>
    ValueTask ShowSearchResultAsync(MarketListingPage page, byte token);

    /// <summary>
    /// Shows the listings of a seller.
    /// </summary>
    /// <param name="sellerName">The name of the character; empty, if it has no listings.</param>
    /// <param name="listings">The listings.</param>
    ValueTask ShowSellerAsync(string sellerName, IReadOnlyList<MarketListing> listings);

    /// <summary>
    /// Shows the listings of the own account, including the expired ones.
    /// </summary>
    /// <param name="listings">The listings.</param>
    ValueTask ShowOwnListingsAsync(IReadOnlyList<MarketListing> listings);

    /// <summary>
    /// Shows the transactions of the own account.
    /// </summary>
    /// <param name="transactions">The transactions, the most recent one first.</param>
    ValueTask ShowHistoryAsync(IReadOnlyList<MarketTransaction> transactions);

    /// <summary>
    /// Shows the result of an action.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <param name="result">The result.</param>
    /// <param name="listingId">The identifier of the listing; empty, if an item was listed.</param>
    ValueTask ShowActionResultAsync(MarketActionKind action, MarketResult result, Guid listingId);
}
