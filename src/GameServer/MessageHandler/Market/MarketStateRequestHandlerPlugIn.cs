// <copyright file="MarketStateRequestHandlerPlugIn.cs" company="MUnique">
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
/// Handler for the <see cref="MarketStateRequest"/>, with which the player asks for the state of the market.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketStateRequestHandlerPlugIn_Name), Description = nameof(PlugInResources.MarketStateRequestHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("AC18C27A-B806-4506-B3B5-80937F742B59")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class MarketStateRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    private readonly MarketWindowActions _actions = new();

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => MarketStateRequest.SubCode;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < MarketStateRequest.Length)
        {
            return;
        }

        await this._actions.ShowStateAsync(player).ConfigureAwait(false);
    }
}
