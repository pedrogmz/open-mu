// <copyright file="MarketListingOrder.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Market;

/// <summary>The order in which the listings of the market are read.</summary>
public enum MarketListingOrder
{
    /// <summary>The newest listings come first.</summary>
    Newest,

    /// <summary>The cheapest listings come first.</summary>
    LowestPrice,

    /// <summary>The most expensive listings come first.</summary>
    HighestPrice,

    /// <summary>The listings which expire next, or expired already, come first.</summary>
    FirstToExpire,
}
