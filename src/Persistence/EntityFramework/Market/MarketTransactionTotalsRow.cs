// <copyright file="MarketTransactionTotalsRow.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.EntityFramework.Market;

/// <summary>The totals of the transactions of the market.</summary>
internal sealed class MarketTransactionTotalsRow
{
    /// <summary>Gets or sets the number of transactions.</summary>
    public int Total { get; set; }

    /// <summary>Gets or sets the number of sales.</summary>
    public int Sales { get; set; }

    /// <summary>Gets or sets the sum of the prices of the sales.</summary>
    public long SalesPrice { get; set; }

    /// <summary>Gets or sets the sum of the commissions of the sales.</summary>
    public long Commission { get; set; }
}
