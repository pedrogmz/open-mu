// <copyright file="MarketTransaction.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.DataModel.Entities;

/// <summary>
/// The permanent record about the end of a <see cref="MarketListing"/>, e.g. its sale.
/// </summary>
/// <remarks>
/// A listing can only have one of them, so the database rejects a second sale of the same item.
/// It holds copies of the names and of the description of the item, because it outlives the accounts, characters
/// and the item. That's also why it refers to them by identifiers.
/// </remarks>
[AggregateRoot]
public class MarketTransaction
{
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the closed listing; <c>null</c>, if the listing was deleted with the account or
    /// the character of its seller.
    /// </summary>
    public Guid? ListingId { get; set; }

    /// <summary>
    /// Gets or sets the way in which the listing was closed.
    /// </summary>
    public MarketTransactionKind Kind { get; set; }

    /// <summary>
    /// Gets or sets the UTC time at which the listing was closed.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the account of the seller.
    /// </summary>
    public Guid SellerAccountId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the character of the seller.
    /// </summary>
    public Guid SellerCharacterId { get; set; }

    /// <summary>
    /// Gets or sets the name of the character of the seller.
    /// </summary>
    public string SellerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the account of the buyer; <c>null</c>, if the item wasn't sold.
    /// </summary>
    public Guid? BuyerAccountId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the character of the buyer; <c>null</c>, if the item wasn't sold.
    /// </summary>
    public Guid? BuyerCharacterId { get; set; }

    /// <summary>
    /// Gets or sets the name of the character of the buyer; <c>null</c>, if the item wasn't sold.
    /// </summary>
    public string? BuyerName { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the item.
    /// </summary>
    public Guid ItemId { get; set; }

    /// <summary>
    /// Gets or sets the description of the item with its level and options.
    /// </summary>
    public string ItemDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the price which was asked for the item.
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// Gets or sets the part of the price which the seller didn't get.
    /// </summary>
    public int Commission { get; set; }
}
