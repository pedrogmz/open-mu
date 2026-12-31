// <copyright file="OxQuizPhase.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

/// <summary>
/// The phase of the OX event, which is shown to its players.
/// </summary>
public enum OxQuizPhase
{
    /// <summary>
    /// The gate is closed and the first question is about to come.
    /// </summary>
    Starting,

    /// <summary>
    /// A question is shown, and the players choose their field.
    /// </summary>
    Question,

    /// <summary>
    /// The answer of the question is shown.
    /// </summary>
    Answer,

    /// <summary>
    /// The event ended.
    /// </summary>
    Ended,
}
