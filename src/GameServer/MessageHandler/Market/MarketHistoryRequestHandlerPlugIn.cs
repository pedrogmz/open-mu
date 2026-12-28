// <copyright file="MarketHistoryRequestHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.MessageHandler.Market;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Market;
using MUnique.OpenMU.Network.Packets.ClientToServer;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handler for the <see cref="MarketHistoryRequest"/>, with which the player looks at the own transactions on the market.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketHistoryRequestHandlerPlugIn_Name), Description = nameof(PlugInResources.MarketHistoryRequestHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("28155C5B-21C1-4A7C-B24D-520377D6187D")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class MarketHistoryRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    private readonly MarketWindowActions _actions = new();

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => MarketHistoryRequest.SubCode;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < MarketHistoryRequest.Length)
        {
            return;
        }

        await this._actions.ShowHistoryAsync(player).ConfigureAwait(false);
    }
}
