// <copyright file="MarketListingStatus.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.DataModel.Entities;

/// <summary>
/// The status of a <see cref="MarketListing"/>.
/// </summary>
/// <remarks>
/// The value is saved, so new values may only be appended.
/// </remarks>
public enum MarketListingStatus
{
    /// <summary>
    /// The item is still in the deposit of the listing. After <see cref="MarketListing.ExpiresAt"/>, nobody can buy it
    /// anymore, and it waits for its seller.
    /// </summary>
    Open,

    /// <summary>
    /// The item was sold.
    /// </summary>
    Sold,

    /// <summary>
    /// The seller took the item back.
    /// </summary>
    Returned,
}
