// <copyright file="StoredMarketTransactionPage.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Market;

/// <summary>A page of the transactions of the market.</summary>
/// <param name="Transactions">The transactions of the page, starting with the newest one.</param>
/// <param name="Total">The number of all matching transactions.</param>
/// <param name="Sales">The number of all matching sales.</param>
/// <param name="SalesPrice">The sum of the prices of all matching sales.</param>
/// <param name="Commission">The sum of the commissions of all matching sales.</param>
public sealed record StoredMarketTransactionPage(IReadOnlyList<StoredMarketTransaction> Transactions, int Total, int Sales, long SalesPrice, long Commission);
