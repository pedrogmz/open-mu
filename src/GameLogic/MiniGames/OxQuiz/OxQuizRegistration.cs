// <copyright file="OxQuizRegistration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

/// <summary>
/// The rules and the state of the open registration of the OX event.
/// </summary>
/// <param name="RemainingTime">The remaining time until the registration closes.</param>
/// <param name="PlayerCount">The number of players which are already registered.</param>
/// <param name="MinimumPlayerCount">The number of players which are required to start the event.</param>
/// <param name="MaximumPlayerCount">The maximum number of players.</param>
/// <param name="MinimumLevel">The minimum level of the character.</param>
/// <param name="QuestionCount">The maximum number of questions.</param>
/// <param name="AnswerTime">The time to answer a question.</param>
public record OxQuizRegistration(
    TimeSpan RemainingTime,
    int PlayerCount,
    int MinimumPlayerCount,
    int MaximumPlayerCount,
    int MinimumLevel,
    int QuestionCount,
    TimeSpan AnswerTime);
