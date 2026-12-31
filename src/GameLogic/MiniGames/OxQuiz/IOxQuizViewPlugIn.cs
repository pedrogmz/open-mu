// <copyright file="IOxQuizViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using MUnique.OpenMU.GameLogic.Views;

/// <summary>
/// Interface of a view whose implementation informs about the OX event.
/// </summary>
public interface IOxQuizViewPlugIn : IViewPlugIn
{
    /// <summary>
    /// Shows the window with the rules and the button to participate.
    /// </summary>
    /// <param name="registration">The state of the registration.</param>
    ValueTask ShowRegistrationAsync(OxQuizRegistration registration);

    /// <summary>
    /// Updates the status of the running event.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="isContestant">If set to <c>true</c>, the player is still in the game; otherwise, it only watches.</param>
    ValueTask UpdateStatusAsync(OxQuizStatus status, bool isContestant);
}
