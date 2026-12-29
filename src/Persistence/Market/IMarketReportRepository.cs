// <copyright file="IMarketReportRepository.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Market;

using System.Threading;

/// <summary>Reads the listings and transactions of all players on the market. Nothing is changed.</summary>
public interface IMarketReportRepository
{
    /// <summary>Reads the items which are on the market, including the expired ones.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="maximumClockInterval">The time without an open market after which it counts as closed, so that nothing expires.</param>
    /// <param name="offset">The number of listings to skip.</param>
    /// <param name="limit">The most listings to return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    ValueTask<StoredMarketListingPage> GetListingsAsync(MarketListingFilter filter, TimeSpan maximumClockInterval, int offset, int limit, CancellationToken cancellationToken = default);

    /// <summary>Reads the sales and returns of items, starting with the newest one.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="offset">The number of transactions to skip.</param>
    /// <param name="limit">The most transactions to return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    ValueTask<StoredMarketTransactionPage> GetTransactionsAsync(MarketTransactionFilter filter, int offset, int limit, CancellationToken cancellationToken = default);
}
