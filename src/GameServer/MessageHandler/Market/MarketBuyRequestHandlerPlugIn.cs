// <copyright file="MarketBuyRequestHandlerPlugIn.cs" company="MUnique">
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
/// Handler for the <see cref="MarketBuyRequest"/>, with which the player buys an item on the market.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketBuyRequestHandlerPlugIn_Name), Description = nameof(PlugInResources.MarketBuyRequestHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("20BE24A5-0ADC-4119-B182-38619157252F")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class MarketBuyRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    private readonly MarketWindowActions _actions = new();

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => MarketBuyRequest.SubCode;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < MarketBuyRequest.Length)
        {
            return;
        }

        MarketBuyRequest request = packet;
        await this._actions.BuyItemAsync(player, new Guid(request.ListingId)).ConfigureAwait(false);
    }
}
