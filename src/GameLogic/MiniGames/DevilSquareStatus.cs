// <copyright file="DevilSquareStatus.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames;

/// <summary>
/// The progress of a running devil square event, as it's shown to one of its players.
/// </summary>
/// <param name="WaveNumber">The position of the most recently started wave, starting at 1; 0, when no wave has started yet.</param>
/// <param name="WaveCount">The number of waves of the event.</param>
/// <param name="RemainingTime">The remaining time of the event; <see cref="TimeSpan.Zero"/>, when it ended.</param>
/// <param name="TimeUntilNextWave">The time until the next wave starts; <c>null</c>, when it's the last one.</param>
/// <param name="Score">The score of the player.</param>
/// <param name="RemainingBosses">The number of living monsters of the wave which don't respawn.</param>
/// <param name="MaximumBosses">The number of monsters of the wave which don't respawn; 0, when all of them respawn.</param>
public record DevilSquareStatus(
    int WaveNumber,
    int WaveCount,
    TimeSpan RemainingTime,
    TimeSpan? TimeUntilNextWave,
    int Score,
    int RemainingBosses,
    int MaximumBosses);
