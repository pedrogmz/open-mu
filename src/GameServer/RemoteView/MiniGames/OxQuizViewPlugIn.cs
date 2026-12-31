// <copyright file="OxQuizViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView.MiniGames;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The implementation of the <see cref="IOxQuizViewPlugIn"/> for the open source client.
/// The original client doesn't know this event.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.OxQuizViewPlugIn_Name), Description = nameof(PlugInResources.OxQuizViewPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("E3A85F20-47CB-4D9E-A1F6-0C52D7B8E964")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class OxQuizViewPlugIn : IOxQuizViewPlugIn
{
    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="OxQuizViewPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public OxQuizViewPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc />
    public async ValueTask ShowRegistrationAsync(OxQuizRegistration registration)
    {
        await this._player.Connection.SendOxQuizRegistrationExtendedAsync(
                ToSeconds(registration.RemainingTime),
                ToUShort(registration.PlayerCount),
                ToUShort(registration.MinimumPlayerCount),
                ToUShort(registration.MaximumPlayerCount),
                ToUShort(registration.MinimumLevel),
                ToByte(registration.QuestionCount),
                ToByte(ToSeconds(registration.AnswerTime)))
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask UpdateStatusAsync(OxQuizStatus status, bool isContestant)
    {
        await this._player.Connection.SendOxQuizStateExtendedAsync(
                Convert(status.Phase),
                ToByte(status.Round),
                ToByte(status.RoundCount),
                isContestant,
                status.Answer ?? false,
                ToUShort(status.RemainingPlayers),
                ToSeconds(status.RemainingTime),
                status.Question.GetTranslation(this._player.Culture) ?? string.Empty)
            .ConfigureAwait(false);
    }

    private static OxQuizStateExtended.OxQuizPhase Convert(OxQuizPhase phase) => phase switch
    {
        OxQuizPhase.Starting => OxQuizStateExtended.OxQuizPhase.Starting,
        OxQuizPhase.Question => OxQuizStateExtended.OxQuizPhase.Question,
        OxQuizPhase.Answer => OxQuizStateExtended.OxQuizPhase.Answer,
        OxQuizPhase.Ended => OxQuizStateExtended.OxQuizPhase.Ended,
        _ => throw new ArgumentOutOfRangeException(nameof(phase), phase, null),
    };

    /// <summary>
    /// Rounds up, so that 0 is only sent when the time is really over.
    /// </summary>
    private static ushort ToSeconds(TimeSpan time) => (ushort)Math.Clamp(Math.Ceiling(time.TotalSeconds), 0, ushort.MaxValue);

    private static ushort ToUShort(int value) => (ushort)Math.Clamp(value, 0, ushort.MaxValue);

    private static byte ToByte(int value) => (byte)Math.Clamp(value, 0, byte.MaxValue);
}
