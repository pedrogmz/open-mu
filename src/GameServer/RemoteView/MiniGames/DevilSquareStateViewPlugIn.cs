// <copyright file="DevilSquareStateViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView.MiniGames;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.MiniGames;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The implementation of the <see cref="IDevilSquareStateViewPlugIn"/> for the open source client.
/// The original client has no display for the progress of a devil square.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.DevilSquareStateViewPlugIn_Name), Description = nameof(PlugInResources.DevilSquareStateViewPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("69DD77CE-74E2-4FB9-8CE0-C58BC3A8CE3E")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class DevilSquareStateViewPlugIn : IDevilSquareStateViewPlugIn
{
    /// <summary>
    /// The value of <see cref="DevilSquareStateExtended.SecondsUntilNextWave"/> when there is no next wave.
    /// </summary>
    private const ushort NoNextWave = 0xFFFF;

    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="DevilSquareStateViewPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public DevilSquareStateViewPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc />
    public async ValueTask UpdateStateAsync(DevilSquareStatus status)
    {
        await this._player.Connection.SendDevilSquareStateExtendedAsync(
                (byte)Math.Min(status.WaveNumber, byte.MaxValue),
                (byte)Math.Min(status.WaveCount, byte.MaxValue),
                ToSeconds(status.RemainingTime),
                status.TimeUntilNextWave is { } timeUntilNextWave ? ToSeconds(timeUntilNextWave) : NoNextWave,
                (uint)Math.Max(status.Score, 0),
                (ushort)Math.Min(status.RemainingBosses, ushort.MaxValue),
                (ushort)Math.Min(status.MaximumBosses, ushort.MaxValue))
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Rounds up, so that 0 is only sent when the time is really over.
    /// </summary>
    private static ushort ToSeconds(TimeSpan time) => (ushort)Math.Clamp(Math.Ceiling(time.TotalSeconds), 0, NoNextWave - 1);
}
