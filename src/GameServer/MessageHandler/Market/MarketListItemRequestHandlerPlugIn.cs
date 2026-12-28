// <copyright file="MarketListItemRequestHandlerPlugIn.cs" company="MUnique">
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
/// Handler for the <see cref="MarketListItemRequest"/>, with which the player offers an item on the market.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketListItemRequestHandlerPlugIn_Name), Description = nameof(PlugInResources.MarketListItemRequestHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("DA2156B1-6FAB-4697-8F2D-C8D5E9295A5A")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class MarketListItemRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    private readonly MarketWindowActions _actions = new();

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => MarketListItemRequest.SubCode;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < MarketListItemRequest.Length)
        {
            return;
        }

        MarketListItemRequest request = packet;
        await this._actions.ListItemAsync(player, request.ItemSlot, (int)Math.Min(request.Price, int.MaxValue)).ConfigureAwait(false);
    }
}
