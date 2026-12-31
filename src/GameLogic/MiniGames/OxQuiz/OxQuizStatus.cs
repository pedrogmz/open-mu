// <copyright file="OxQuizStatus.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using MUnique.OpenMU.Interfaces;

/// <summary>
/// The status of the OX event, which is shown to its players.
/// </summary>
/// <param name="Phase">The current phase.</param>
/// <param name="Round">The number of the current question, starting at 1.</param>
/// <param name="RoundCount">The maximum number of questions.</param>
/// <param name="RemainingPlayers">The number of players which are still in the game.</param>
/// <param name="RemainingTime">The remaining time of the phase.</param>
/// <param name="Question">The current question.</param>
/// <param name="Answer">The answer of the question; It's <c>null</c> until it's revealed.</param>
public record OxQuizStatus(
    OxQuizPhase Phase,
    int Round,
    int RoundCount,
    int RemainingPlayers,
    TimeSpan RemainingTime,
    LocalizedString Question,
    bool? Answer);
