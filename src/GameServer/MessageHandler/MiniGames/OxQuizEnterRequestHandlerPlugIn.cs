// <copyright file="OxQuizEnterRequestHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.MessageHandler.MiniGames;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;
using MUnique.OpenMU.GameLogic.PlayerActions.MiniGames;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.Network.Packets.ClientToServer;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handler for the requests to participate in the OX event.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.OxQuizEnterRequestHandlerPlugIn_Name), Description = nameof(PlugInResources.OxQuizEnterRequestHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("94D0C7E2-6B1F-4A53-8F3D-D25E9B70A6C8")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class OxQuizEnterRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    private const byte UndefinedTicketSlot = 0xFF;

    private readonly EnterMiniGameAction _enterAction = new();

    /// <inheritdoc />
    public bool IsEncryptionExpected => false;

    /// <inheritdoc />
    public byte Key => OxQuizEnterRequest.SubCode;

    /// <inheritdoc />
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < OxQuizEnterRequest.Length
            || player.SelectedCharacter?.CharacterClass is null
            || !player.OpenedNpc.IsNpcOf<OxQuizRegistrationPlugIn>(player.GameContext))
        {
            return;
        }

        await this._enterAction.TryEnterMiniGameAsync(player, MiniGameType.OxQuiz, 1, UndefinedTicketSlot).ConfigureAwait(false);
        if (player.CurrentMiniGame is not null)
        {
            // The client closes the window when it changes the map, so the player isn't at the guard anymore.
            player.ClearOpenedNpc();
        }
    }
}
