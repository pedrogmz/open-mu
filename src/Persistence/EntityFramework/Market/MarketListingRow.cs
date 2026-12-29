// <copyright file="MarketListingRow.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.EntityFramework.Market;

using MUnique.OpenMU.Persistence.EntityFramework.Economy;
using MUnique.OpenMU.Persistence.Market;

/// <summary>A row of the query for the listings of the market, with their items.</summary>
internal sealed class MarketListingRow : StoredItemRow
{
    /// <summary>Gets or sets the identifier of the listing.</summary>
    public Guid ListingId { get; set; }

    /// <summary>Gets or sets the price.</summary>
    public int Price { get; set; }

    /// <summary>Gets or sets the time at which the item was offered.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Gets or sets the time after which nobody can buy the item anymore.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the listing is expired.</summary>
    public bool IsExpired { get; set; }

    /// <summary>Creates the listing.</summary>
    /// <returns>The listing.</returns>
    public StoredMarketListing ToListing() => new(
        this.ListingId,
        this.Id == Guid.Empty ? null : this.ToItem(),
        this.CharacterName ?? string.Empty,
        this.LoginName,
        this.Price,
        this.CreatedAt,
        this.ExpiresAt,
        this.IsExpired);
}
