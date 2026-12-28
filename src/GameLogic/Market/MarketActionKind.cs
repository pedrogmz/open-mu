// <copyright file="MarketActionKind.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// An action of a player on the market.
/// </summary>
public enum MarketActionKind
{
    /// <summary>The player offers an item.</summary>
    ListItem,

    /// <summary>The player buys an item.</summary>
    Buy,

    /// <summary>The player takes back an own item.</summary>
    TakeBack,
}
