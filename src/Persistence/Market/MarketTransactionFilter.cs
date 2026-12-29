// <copyright file="MarketTransactionFilter.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Market;

using MUnique.OpenMU.DataModel.Entities;

/// <summary>Restricts which transactions of the market are read. Values which are <c>null</c> or empty don't restrict anything.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="Player">A case-insensitive part of the name of the seller, the buyer, or one of their accounts.</param>
/// <param name="ItemTexts">Case-insensitive parts of the item description, of which one has to match.</param>
/// <param name="Since">The inclusive UTC lower bound of the time.</param>
/// <param name="Until">The inclusive UTC upper bound of the time.</param>
public sealed record MarketTransactionFilter(MarketTransactionKind? Kind = null, string? Player = null, IReadOnlyCollection<string>? ItemTexts = null, DateTime? Since = null, DateTime? Until = null);
