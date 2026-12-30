// <copyright file="KingOfMuGameServerState.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.KingOfMu;

using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;

/// <summary>
/// The state of the King of MU event on a game server.
/// </summary>
public class KingOfMuGameServerState : PeriodicTaskGameServerState
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KingOfMuGameServerState"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    public KingOfMuGameServerState(IGameContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Gets or sets the running battle, or <see langword="null"/>, if there is none.
    /// </summary>
    public KingOfMuBattle? Battle { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the reminder of the last minute, before the start or the end, is still to be shown.
    /// </summary>
    public bool IsReminderPending { get; set; }

    /// <inheritdoc />
    public override string Description => "King of MU";
}
