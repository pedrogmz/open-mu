// <copyright file="MarketListingFilter.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Market;

/// <summary>Restricts which listings of the market are read. Values which are <c>null</c> or empty don't restrict anything.</summary>
/// <param name="DefinitionIds">The identifiers of the item definitions. An empty collection matches no listing.</param>
/// <param name="Seller">A case-insensitive part of the name of the selling character or its account.</param>
/// <param name="IsExpired">Whether only the expired listings are read, or only the ones which are for sale.</param>
/// <param name="Order">The order.</param>
public sealed record MarketListingFilter(IReadOnlyCollection<Guid>? DefinitionIds = null, string? Seller = null, bool? IsExpired = null, MarketListingOrder Order = MarketListingOrder.Newest);
