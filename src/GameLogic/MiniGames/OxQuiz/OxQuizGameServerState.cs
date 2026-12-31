// <copyright file="OxQuizGameServerState.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;

/// <summary>
/// The state of the OX event on a game server.
/// </summary>
public class OxQuizGameServerState : PeriodicTaskGameServerState
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OxQuizGameServerState"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    public OxQuizGameServerState(IGameContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Gets the deck of questions, which remembers the ones of the previous events.
    /// </summary>
    public OxQuizQuestionDeck Questions { get; } = new();

    /// <inheritdoc />
    public override string Description => "OX";
}
