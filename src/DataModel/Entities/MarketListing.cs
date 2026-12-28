// <copyright file="MarketListing.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.DataModel.Entities;

using MUnique.OpenMU.DataModel.Composition;

/// <summary>
/// An item which a player offers on the market for cash shop coins.
/// </summary>
/// <remarks>
/// The item itself is moved into the <see cref="Deposit"/> of the listing and from there to its next owner. So it's always
/// at exactly one place, and it's never copied.
/// It's an aggregate of its own instead of being part of the <see cref="Account"/>, because it's bought by the context of
/// another player. That's also why it refers to the seller by identifiers.
/// A closed listing is kept with its empty deposit: a late purchase then finds the changed <see cref="Status"/> and is
/// rejected as a whole.
/// </remarks>
[AggregateRoot]
public class MarketListing
{
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the account of the seller.
    /// </summary>
    public Guid AccountId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the character which offers the item.
    /// </summary>
    public Guid CharacterId { get; set; }

    /// <summary>
    /// Gets or sets the name of the character at the time when it listed the item.
    /// </summary>
    public string SellerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the price in cash shop coins of the type <see cref="Configuration.CashShopCoinType.WCoinC"/>.
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// Gets or sets the UTC time at which the item was listed.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the UTC time until which the item can be bought. It's postponed by the time in which the market was closed.
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Gets or sets the status.
    /// </summary>
    public MarketListingStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the storage which holds the item until it's sold or returned.
    /// </summary>
    [MemberOfAggregate]
    public virtual ItemStorage? Deposit { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"{this.Id} ({this.SellerName}, {this.Price})";
    }
}
