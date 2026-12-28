// <copyright file="MarketSearchRequestHandlerPlugIn.cs" company="MUnique">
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
/// Handler for the <see cref="MarketSearchRequest"/>, with which the player searches for items on the market.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketSearchRequestHandlerPlugIn_Name), Description = nameof(PlugInResources.MarketSearchRequestHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("42C8F15F-3808-48F2-B0CB-719235F62860")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
[BelongsToGroup(ChatCommandGroupHandlerPlugIn.GroupKey)]
internal class MarketSearchRequestHandlerPlugIn : ISubPacketHandlerPlugIn
{
    /// <summary>
    /// The length of a request without a search text.
    /// </summary>
    private const int MinimumLength = 11;

    private readonly MarketWindowActions _actions = new();

    /// <inheritdoc/>
    public bool IsEncryptionExpected => false;

    /// <inheritdoc/>
    public byte Key => MarketSearchRequest.SubCode;

    /// <inheritdoc/>
    public async ValueTask HandlePacketAsync(Player player, Memory<byte> packet)
    {
        if (packet.Length < MinimumLength)
        {
            return;
        }

        MarketSearchRequest request = packet;
        var search = new MarketSearch(
            (MarketCategory)request.Category,
            (MarketOrder)request.Order,
            (MarketItemOptions)request.RequiredOptions,
            request.MinimumLevel,
            request.Page,
            request.SearchText.Trim());
        await this._actions.SearchAsync(player, search, request.Token).ConfigureAwait(false);
    }
}
