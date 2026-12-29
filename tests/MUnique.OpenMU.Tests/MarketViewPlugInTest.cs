// <copyright file="MarketViewPlugInTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic.Market;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.GameServer.RemoteView;
using MUnique.OpenMU.GameServer.RemoteView.Market;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.PlugIns;
using BasicModel = MUnique.OpenMU.Persistence.BasicModel;

/// <summary>
/// Tests the messages of the <see cref="MarketViewPlugIn"/>.
/// </summary>
[TestFixture]
internal class MarketViewPlugInTest
{
    private static readonly Guid AccountId = Guid.NewGuid();

    /// <summary>
    /// Tests that the items, whose data has different sizes, can be read one after the other.
    /// </summary>
    [Test]
    public async Task ListingsAreReadableAsync()
    {
        var own = CreateListing(AccountId, "Seller", 50, 0);
        var other = CreateListing(Guid.NewGuid(), "TenLetters", int.MaxValue, 5);
        var expired = CreateListing(AccountId, "Seller", 1, 0);
        expired.ExpiresAt = DateTime.UtcNow.AddDays(-1);

        var data = await SendAsync(view => view.ShowSearchResultAsync(new MarketListingPage([own, other, expired], 2, 3, 19), 77)).ConfigureAwait(false);

        MarketListingsExtended packet = data.AsMemory();
        Assert.That(data.AsSpan().GetPacketSize(), Is.EqualTo(data.Length));
        Assert.That((packet.Kind, packet.Token, packet.Count, packet.Page, packet.PageCount, packet.TotalCount), Is.EqualTo((MarketListingsExtended.MarketListingsKind.Search, 77, 3, 2, 3, 19u)));

        var offset = MarketListingsExtendedRef.GetRequiredSize(0, 0);
        var itemLengths = new List<int>();
        foreach (var listing in new[] { own, other, expired })
        {
            var entry = new MarketListingsExtended.MarketListingEntry(data.AsMemory(offset));
            Assert.That(new Guid(entry.ListingId), Is.EqualTo(listing.Id));
            Assert.That(entry.Price, Is.EqualTo(listing.Price));
            Assert.That(entry.SellerName, Is.EqualTo(listing.SellerName));
            Assert.That(entry.IsOwn, Is.EqualTo(listing != other));
            Assert.That(entry.SecondsLeft, listing == expired ? Is.Zero : Is.InRange(86300, 86400));
            itemLengths.Add(entry.ItemLength);
            offset += MarketListingsExtendedRef.MarketListingEntryRef.GetRequiredSize(entry.ItemLength);
        }

        Assert.That(offset, Is.EqualTo(data.Length));
        Assert.That(itemLengths[1], Is.GreaterThan(itemLengths[0]));
    }

    /// <summary>
    /// Tests that the history shows the role of the account.
    /// </summary>
    [Test]
    public async Task HistoryShowsTheRoleOfTheAccountAsync()
    {
        var time = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var transactions = new[]
        {
            new MarketTransaction { Kind = MarketTransactionKind.Sale, SellerAccountId = AccountId, SellerName = "Me", BuyerName = "Buyer", Price = 100, Commission = 5, Timestamp = time, ItemDescription = new string('ñ', 100) },
            new MarketTransaction { Kind = MarketTransactionKind.Sale, SellerAccountId = Guid.NewGuid(), SellerName = "Seller", BuyerAccountId = AccountId, BuyerName = "Me", Timestamp = time, ItemDescription = "Excellent Sword+13: Luck+Skill" },
            new MarketTransaction { Kind = MarketTransactionKind.Expiration, SellerAccountId = AccountId, SellerName = "Me", Timestamp = time },
        };

        var data = await SendAsync(view => view.ShowHistoryAsync(transactions)).ConfigureAwait(false);

        MarketHistoryExtended packet = data.AsMemory();
        Assert.That(data, Has.Length.EqualTo(MarketHistoryExtendedRef.GetRequiredSize(3)));
        Assert.That(new[] { packet[0].Kind, packet[1].Kind, packet[2].Kind }, Is.EqualTo(new[] { MarketHistoryExtended.MarketHistoryKind.Sold, MarketHistoryExtended.MarketHistoryKind.Bought, MarketHistoryExtended.MarketHistoryKind.Expired }));
        Assert.That(new[] { packet[0].OtherName, packet[1].OtherName, packet[2].OtherName }, Is.EqualTo(new[] { "Buyer", "Seller", string.Empty }));
        Assert.That((packet[0].Price, packet[0].Commission), Is.EqualTo((100u, 5u)));
        Assert.That(DateTime.UnixEpoch.AddSeconds(packet[0].Timestamp), Is.EqualTo(time));
        Assert.That(packet[0].ItemName, Is.EqualTo(new string('ñ', 30)));
        Assert.That(packet[1].ItemName, Is.EqualTo("Excellent Sword+13"));
    }

    /// <summary>
    /// Tests that a closed market just says that it isn't available.
    /// </summary>
    [Test]
    public async Task ClosedMarketIsNotAvailableAsync()
    {
        MarketStateExtended closed = (await SendAsync(view => view.ShowStateAsync(default)).ConfigureAwait(false)).AsMemory();
        MarketStateExtended open = (await SendAsync(view => view.ShowStateAsync(new MarketState(new MarketConfiguration(), 3, 1234, 50))).ConfigureAwait(false)).AsMemory();

        Assert.That(closed.IsAvailable, Is.False);
        Assert.That((open.IsAvailable, open.ListingCount, open.Coins, open.RecentIncome), Is.EqualTo((true, 3, 1234u, 50u)));
        Assert.That(open.ListingDurationMinutes, Is.EqualTo(new MarketConfiguration().ListingDuration.TotalMinutes));
    }

    /// <summary>
    /// Tests that each result has its own code, so that the client can explain it.
    /// </summary>
    [Test]
    public async Task ResultsHaveDifferentCodesAsync()
    {
        var results = Enum.GetValues<MarketResult>().Where(result => result != MarketResult.Disconnected).ToList();
        var codes = new List<string>();
        foreach (var result in results)
        {
            var id = Guid.NewGuid();
            MarketActionResultExtended packet = (await SendAsync(view => view.ShowActionResultAsync(MarketActionKind.Buy, result, id)).ConfigureAwait(false)).AsMemory();
            Assert.That(new Guid(packet.ListingId), Is.EqualTo(id));
            codes.Add(packet.Result.ToString());
        }

        Assert.That(codes, Is.EqualTo(results.Select(result => result.ToString())));
    }

    /// <summary>
    /// Tests that a stall is sent as the character of its seller, followed by the number of its items.
    /// </summary>
    [Test]
    public async Task StallIsSentAsCharacterAsync()
    {
        var character = new BasicModel.Character { Name = "TenLetters", CharacterClass = new BasicModel.CharacterClass { Number = 16 }, Inventory = new BasicModel.ItemStorage() };
        var stall = new MarketStall(character, Guid.NewGuid(), null!, new Point(120, 130)) { Id = 0x1234, ItemCount = 300 };
        var plugInManager = new PlugInManager(null, new NullLoggerFactory(), null, null);
        plugInManager.RegisterPlugIn<IViewPlugIn, AppearanceSerializerExtended>();
        var (player, output) = PlayerTestHelper.CreateRemotePlayer(plugInManager, new ClientVersion(106, 3, ClientLanguage.Invariant));

        await new ShowMarketStallsPlugIn(player).ShowMarketStallsAsync([stall], true).ConfigureAwait(false);

        var data = output.ToArray();
        var characterSize = data.AsSpan().GetPacketSize();
        AddCharacterToScopeExtended characterPacket = data.AsMemory(0, characterSize);
        MarketStallsExtended stallsPacket = data.AsMemory(characterSize);
        Assert.That((characterPacket.Id, characterPacket.Name), Is.EqualTo(((ushort)(0x1234 | 0x8000), "TenLetters")));
        Assert.That((characterPacket.CurrentPositionX, characterPacket.CurrentPositionY), Is.EqualTo((120, 130)));
        Assert.That(stallsPacket.Header.Length, Is.EqualTo(data.Length - characterSize));
        Assert.That((stallsPacket.StallCount, stallsPacket[0].StallId, stallsPacket[0].ItemCount), Is.EqualTo((1, 0x1234, 300)));
    }

    private static MarketListing CreateListing(Guid accountId, string sellerName, int price, int socketCount)
    {
        var deposit = new BasicModel.ItemStorage();
        deposit.Items.Add(new BasicModel.Item { Definition = new BasicModel.ItemDefinition { Name = "Sword" }, SocketCount = socketCount, Durability = 1 });
        return new BasicModel.MarketListing
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            SellerName = sellerName,
            Price = price,
            ExpiresAt = DateTime.UtcNow.AddDays(1),
            Deposit = deposit,
        };
    }

    private static async Task<byte[]> SendAsync(Func<MarketViewPlugIn, ValueTask> show)
    {
        var plugInManager = new PlugInManager(null, new NullLoggerFactory(), null, null);
        plugInManager.RegisterPlugIn<IViewPlugIn, ItemSerializerExtended>();
        var (player, output) = PlayerTestHelper.CreateRemotePlayer(plugInManager, new ClientVersion(106, 3, ClientLanguage.Invariant));
        player.Account = new BasicModel.Account { Id = AccountId };
        await show(new MarketViewPlugIn(player)).ConfigureAwait(false);
        return output.ToArray();
    }
}
