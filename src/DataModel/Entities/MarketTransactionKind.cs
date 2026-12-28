// <copyright file="MarketTransactionKind.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.DataModel.Entities;

/// <summary>
/// The way in which a <see cref="MarketListing"/> was closed.
/// </summary>
/// <remarks>
/// The value is saved, so new values may only be appended.
/// </remarks>
public enum MarketTransactionKind
{
    /// <summary>
    /// A player bought the item.
    /// </summary>
    Sale,

    /// <summary>
    /// The seller took the item back while it was still offered.
    /// </summary>
    Withdrawal,

    /// <summary>
    /// The seller took the item back after the listing had expired.
    /// </summary>
    Expiration,
}
