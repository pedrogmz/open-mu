// <copyright file="MarketState.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// The state of the market for a player.
/// </summary>
/// <param name="Configuration">The configuration; <c>null</c>, if the market is closed.</param>
/// <param name="ListingCount">The number of listings of the account, including the expired ones.</param>
/// <param name="Coins">The coins of the account.</param>
/// <param name="RecentIncome">The coins which the account got for its sales of the last 24 hours.</param>
public readonly record struct MarketState(MarketConfiguration? Configuration, int ListingCount, int Coins, int RecentIncome);
