// <copyright file="MarketTakeBackRequestHandlerPlugIn.cs" company="MUnique">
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
/// Handler for the <see cref="MarketTakeBackRequest"/>, with which the player takes back an own item of the market.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketTakeBackRequestHandlerPlugIn_Name), Description = nameof(PlugInResources.MarketTakeBackRequestHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("E494429D-9E9B-4EC1-8B9A-7840C936C869")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class MarketTakeBackRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    private readonly MarketWindowActions _actions = new();

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => MarketTakeBackRequest.SubCode;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < MarketTakeBackRequest.Length)
        {
            return;
        }

        MarketTakeBackRequest request = packet;
        await this._actions.TakeBackItemAsync(player, new Guid(request.ListingId)).ConfigureAwait(false);
    }
}
