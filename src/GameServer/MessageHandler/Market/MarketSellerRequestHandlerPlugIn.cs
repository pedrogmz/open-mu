// <copyright file="MarketSellerRequestHandlerPlugIn.cs" company="MUnique">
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
/// Handler for the <see cref="MarketSellerRequest"/>, with which the player looks at the items of one seller.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketSellerRequestHandlerPlugIn_Name), Description = nameof(PlugInResources.MarketSellerRequestHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("F501BCA7-E0C7-4415-B7E4-7CC2213E1AF0")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class MarketSellerRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    private readonly MarketWindowActions _actions = new();

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => MarketSellerRequest.SubCode;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < MarketSellerRequest.Length)
        {
            return;
        }

        MarketSellerRequest request = packet;
        await this._actions.ShowSellerAsync(player, request.SellerName).ConfigureAwait(false);
    }
}
