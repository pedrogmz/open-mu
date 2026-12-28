// <copyright file="MarketCategory.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// The kind of the items for which a player searches on the market.
/// </summary>
public enum MarketCategory
{
    /// <summary>All items.</summary>
    All,

    /// <summary>Weapons.</summary>
    Weapons,

    /// <summary>Armor parts and shields.</summary>
    Armor,

    /// <summary>Wings and capes.</summary>
    Wings,

    /// <summary>Jewels.</summary>
    Jewels,

    /// <summary>All other items.</summary>
    Others,
}
