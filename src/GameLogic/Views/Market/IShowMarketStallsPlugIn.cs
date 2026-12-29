// <copyright file="IShowMarketStallsPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Views.Market;

using MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// Interface of a view whose implementation shows the stalls of the sellers on the market map.
/// </summary>
public interface IShowMarketStallsPlugIn : IViewPlugIn
{
    /// <summary>
    /// Shows stalls which came into view, or which changed.
    /// </summary>
    /// <param name="stalls">The stalls.</param>
    /// <param name="isSpawned">If set to <c>true</c>, the stalls were just added to the map.</param>
    ValueTask ShowMarketStallsAsync(IReadOnlyCollection<MarketStall> stalls, bool isSpawned);
}
