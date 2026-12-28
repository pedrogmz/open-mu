// <copyright file="MarketOwnListingsRequestHandlerPlugIn.cs" company="MUnique">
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
/// Handler for the <see cref="MarketOwnListingsRequest"/>, with which the player looks at the own items on the market.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketOwnListingsRequestHandlerPlugIn_Name), Description = nameof(PlugInResources.MarketOwnListingsRequestHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("9E4115C5-11E8-4FDB-8BBB-B89C8A473341")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class MarketOwnListingsRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    private readonly MarketWindowActions _actions = new();

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => MarketOwnListingsRequest.SubCode;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < MarketOwnListingsRequest.Length)
        {
            return;
        }

        await this._actions.ShowOwnListingsAsync(player).ConfigureAwait(false);
    }
}
