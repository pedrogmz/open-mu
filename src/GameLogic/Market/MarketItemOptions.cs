// <copyright file="MarketItemOptions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// The options which an item must have to be found on the market.
/// </summary>
[Flags]
public enum MarketItemOptions : byte
{
    /// <summary>No option is required.</summary>
    None = 0,

    /// <summary>The luck option.</summary>
    Luck = 1,

    /// <summary>A skill.</summary>
    Skill = 2,

    /// <summary>At least one excellent option.</summary>
    Excellent = 4,

    /// <summary>The item belongs to an ancient set.</summary>
    Ancient = 8,

    /// <summary>At least one socket.</summary>
    Sockets = 16,
}
