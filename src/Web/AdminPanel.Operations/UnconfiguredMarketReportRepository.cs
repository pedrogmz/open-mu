// <copyright file="UnconfiguredMarketReportRepository.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Operations;

using System.Threading;
using MUnique.OpenMU.Persistence.Market;

/// <summary>Explains why the market can't be shown when a host has no database, e.g. in the demo mode.</summary>
internal sealed class UnconfiguredMarketReportRepository : IMarketReportRepository
{
    /// <inheritdoc />
    public ValueTask<StoredMarketListingPage> GetListingsAsync(MarketListingFilter filter, TimeSpan maximumClockInterval, int offset, int limit, CancellationToken cancellationToken = default) => throw CreateException();

    /// <inheritdoc />
    public ValueTask<StoredMarketTransactionPage> GetTransactionsAsync(MarketTransactionFilter filter, int offset, int limit, CancellationToken cancellationToken = default) => throw CreateException();

    private static AdminOperationException CreateException() => new("The market reports need a database.", AdminOperationErrorKind.Unavailable);
}
