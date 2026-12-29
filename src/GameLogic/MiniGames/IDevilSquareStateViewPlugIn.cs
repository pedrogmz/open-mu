// <copyright file="IDevilSquareStateViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames;

using MUnique.OpenMU.GameLogic.Views;

/// <summary>
/// Interface of a view whose implementation informs about the progress of a devil square event.
/// </summary>
public interface IDevilSquareStateViewPlugIn : IViewPlugIn
{
    /// <summary>
    /// Updates the progress of the devil square event.
    /// </summary>
    /// <param name="status">The progress of the event.</param>
    ValueTask UpdateStateAsync(DevilSquareStatus status);
}
