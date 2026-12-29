// <copyright file="MarketTransactionRow.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.EntityFramework.Market;

using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.Persistence.Market;

/// <summary>A row of the query for the transactions of the market.</summary>
internal sealed class MarketTransactionRow
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the <see cref="MarketTransactionKind"/>.</summary>
    public int Kind { get; set; }

    /// <summary>Gets or sets the time.</summary>
    public DateTime Timestamp { get; set; }

    /// <summary>Gets or sets the name of the seller at that time.</summary>
    public string SellerName { get; set; } = string.Empty;

    /// <summary>Gets or sets the current name of the seller.</summary>
    public string? SellerCurrentName { get; set; }

    /// <summary>Gets or sets the login name of the seller.</summary>
    public string? SellerLoginName { get; set; }

    /// <summary>Gets or sets the name of the buyer at that time.</summary>
    public string? BuyerName { get; set; }

    /// <summary>Gets or sets the current name of the buyer.</summary>
    public string? BuyerCurrentName { get; set; }

    /// <summary>Gets or sets the login name of the buyer.</summary>
    public string? BuyerLoginName { get; set; }

    /// <summary>Gets or sets the identifier of the item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the description of the item.</summary>
    public string ItemDescription { get; set; } = string.Empty;

    /// <summary>Gets or sets the price.</summary>
    public int Price { get; set; }

    /// <summary>Gets or sets the commission.</summary>
    public int Commission { get; set; }

    /// <summary>Creates the transaction.</summary>
    /// <returns>The transaction.</returns>
    public StoredMarketTransaction ToTransaction() => new(
        this.Id,
        (MarketTransactionKind)this.Kind,
        this.Timestamp,
        new MarketTrader(this.SellerName, this.SellerCurrentName, this.SellerLoginName),
        this.BuyerName is null ? null : new MarketTrader(this.BuyerName, this.BuyerCurrentName, this.BuyerLoginName),
        this.ItemId,
        this.ItemDescription,
        this.Price,
        this.Commission);
}
