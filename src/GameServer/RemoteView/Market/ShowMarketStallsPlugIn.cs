// <copyright file="ShowMarketStallsPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView.Market;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.Market;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.GameLogic.Views.Market;
using MUnique.OpenMU.GameServer.RemoteView.Character;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.Packets;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The implementation of the <see cref="IShowMarketStallsPlugIn"/> for the open source client: a stall looks like the
/// character of its seller, followed by the message that it's a stall.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.ShowMarketStallsPlugIn_Name), Description = nameof(PlugInResources.ShowMarketStallsPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("75F1B9B0-C6F4-41BF-BD8B-CEAA0A261BAB")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class ShowMarketStallsPlugIn : IShowMarketStallsPlugIn
{
    private const ushort SpawnedFlag = 0x8000;

    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="ShowMarketStallsPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public ShowMarketStallsPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc />
    public async ValueTask ShowMarketStallsAsync(IReadOnlyCollection<MarketStall> stalls, bool isSpawned)
    {
        foreach (var stall in stalls)
        {
            await this.SendCharacterAsync(stall, isSpawned).ConfigureAwait(false);
        }

        foreach (var chunk in stalls.Chunk(byte.MaxValue))
        {
            await this.SendStallsAsync(chunk).ConfigureAwait(false);
        }
    }

    private async ValueTask SendCharacterAsync(MarketStall stall, bool isSpawned)
    {
        if (this._player.Connection is not { } connection)
        {
            return;
        }

        int Write()
        {
            // The byte after the appearance is the number of the magic effects.
            var appearanceSerializer = this._player.AppearanceSerializer;
            var size = AddCharacterToScopeExtendedRef.GetRequiredSize(appearanceSerializer.NeededSpace + 1);
            var span = connection.Output.GetSpan(size)[..size];
            span.Clear();
            var packet = new AddCharacterToScopeExtendedRef(span)
            {
                Id = isSpawned ? (ushort)(stall.Id | SpawnedFlag) : stall.Id,
                CurrentPositionX = stall.Position.X,
                CurrentPositionY = stall.Position.Y,
                TargetPositionX = stall.Position.X,
                TargetPositionY = stall.Position.Y,
                Rotation = stall.Rotation.ToPacketByte(),
                HeroState = CharacterHeroState.Normal,
                Name = stall.SellerName,
            };
            appearanceSerializer.WriteAppearanceData(packet.AppearanceAndEffects, stall.Appearance, false);
            return size;
        }

        await connection.SendAsync(Write).ConfigureAwait(false);
    }

    private async ValueTask SendStallsAsync(MarketStall[] stalls)
    {
        if (this._player.Connection is not { } connection)
        {
            return;
        }

        int Write()
        {
            var size = MarketStallsExtendedRef.GetRequiredSize(stalls.Length);
            var span = connection.Output.GetSpan(size)[..size];
            var packet = new MarketStallsExtendedRef(span)
            {
                StallCount = (byte)stalls.Length,
            };
            for (var i = 0; i < stalls.Length; i++)
            {
                var entry = packet[i];
                entry.StallId = stalls[i].Id;
                entry.ItemCount = (ushort)Math.Min(stalls[i].ItemCount, ushort.MaxValue);
            }

            return size;
        }

        await connection.SendAsync(Write).ConfigureAwait(false);
    }
}
