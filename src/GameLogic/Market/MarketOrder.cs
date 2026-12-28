// <copyright file="MarketOrder.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// The order of the listings which a player searched on the market.
/// </summary>
public enum MarketOrder
{
    /// <summary>The most recent ones first.</summary>
    Newest,

    /// <summary>The cheapest ones first.</summary>
    PriceAscending,

    /// <summary>The most expensive ones first.</summary>
    PriceDescending,
}
