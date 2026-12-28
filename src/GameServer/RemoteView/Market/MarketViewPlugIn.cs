// <copyright file="MarketViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView.Market;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic.Market;
using MUnique.OpenMU.GameLogic.Views.Market;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The view of the market for the open source client.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketViewPlugIn_Name), Description = nameof(PlugInResources.MarketViewPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("2E2492A6-BD1D-4E8C-93CC-DEF479C2AC83")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class MarketViewPlugIn : IMarketViewPlugIn
{
    /// <summary>
    /// The size of the item name in the <see cref="MarketHistoryExtended.MarketHistoryEntry"/>.
    /// </summary>
    private const int ItemNameSize = 60;

    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="MarketViewPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public MarketViewPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc />
    public async ValueTask ShowStateAsync(MarketState state)
    {
        if (this._player.Connection is not { } connection)
        {
            return;
        }

        int Write()
        {
            var size = MarketStateExtendedRef.Length;
            var span = connection.Output.GetSpan(size)[..size];
            span.Clear();
            var packet = new MarketStateExtendedRef(span);
            if (state.Configuration is { } configuration)
            {
                packet.IsAvailable = true;
                packet.CommissionPercentage = (byte)Math.Clamp(configuration.CommissionPercentage, 0, 100);
                packet.ListingCount = ToUShort(state.ListingCount);
                packet.MaximumListings = ToUShort(configuration.MaximumListingsPerAccount);
                packet.Coins = ToUInt(state.Coins);
                packet.MinimumPrice = ToUInt(configuration.MinimumPrice);
                packet.MaximumPrice = ToUInt(configuration.MaximumPrice);
                packet.ListingDurationMinutes = (uint)Math.Clamp(configuration.ListingDuration.TotalMinutes, 0, uint.MaxValue);
                packet.RecentIncome = ToUInt(state.RecentIncome);
            }

            return size;
        }

        await connection.SendAsync(Write).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public ValueTask ShowSearchResultAsync(MarketListingPage page, byte token)
        => this.SendListingsAsync(MarketListingsExtended.MarketListingsKind.Search, page, token, string.Empty);

    /// <inheritdoc />
    public ValueTask ShowSellerAsync(string sellerName, IReadOnlyList<MarketListing> listings)
        => this.SendListingsAsync(MarketListingsExtended.MarketListingsKind.Seller, new MarketListingPage(listings, 0, 1, listings.Count), 0, sellerName);

    /// <inheritdoc />
    public ValueTask ShowOwnListingsAsync(IReadOnlyList<MarketListing> listings)
        => this.SendListingsAsync(MarketListingsExtended.MarketListingsKind.Own, new MarketListingPage(listings, 0, 1, listings.Count), 0, string.Empty);

    /// <inheritdoc />
    public async ValueTask ShowHistoryAsync(IReadOnlyList<MarketTransaction> transactions)
    {
        if (this._player.Connection is not { } connection || this._player.Account is not { } account)
        {
            return;
        }

        var accountId = account.GetId();
        var entries = transactions.Take(byte.MaxValue).ToList();

        int Write()
        {
            var size = MarketHistoryExtendedRef.GetRequiredSize(entries.Count);
            var span = connection.Output.GetSpan(size)[..size];
            span.Clear();
            var packet = new MarketHistoryExtendedRef(span)
            {
                Count = (byte)entries.Count,
            };

            for (var i = 0; i < entries.Count; i++)
            {
                var transaction = entries[i];
                var entry = packet[i];
                var kind = GetHistoryKind(transaction, accountId);
                entry.Kind = kind;
                entry.OtherName = kind switch
                {
                    MarketHistoryExtended.MarketHistoryKind.Sold => transaction.BuyerName ?? string.Empty,
                    MarketHistoryExtended.MarketHistoryKind.Bought => transaction.SellerName,
                    _ => string.Empty,
                };
                entry.Timestamp = (uint)new DateTimeOffset(DateTime.SpecifyKind(transaction.Timestamp, DateTimeKind.Utc)).ToUnixTimeSeconds();
                entry.Price = ToUInt(transaction.Price);
                entry.Commission = ToUInt(transaction.Commission);
                entry.ItemName = Shorten(MarketItemDescription.GetName(transaction.ItemDescription), ItemNameSize);
            }

            return size;
        }

        await connection.SendAsync(Write).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask ShowActionResultAsync(MarketActionKind action, MarketResult result, Guid listingId)
    {
        if (this._player.Connection is not { } connection)
        {
            return;
        }

        int Write()
        {
            var size = MarketActionResultExtendedRef.Length;
            var packet = new MarketActionResultExtendedRef(connection.Output.GetSpan(size)[..size])
            {
                Action = Convert(action),
                Result = Convert(result),
            };
            listingId.TryWriteBytes(packet.ListingId);
            return size;
        }

        await connection.SendAsync(Write).ConfigureAwait(false);
    }

    private static MarketActionResultExtended.MarketActionKind Convert(MarketActionKind action) => action switch
    {
        MarketActionKind.ListItem => MarketActionResultExtended.MarketActionKind.ListItem,
        MarketActionKind.Buy => MarketActionResultExtended.MarketActionKind.Buy,
        MarketActionKind.TakeBack => MarketActionResultExtended.MarketActionKind.TakeBack,
        _ => throw new ArgumentOutOfRangeException(nameof(action), action, null),
    };

    private static MarketActionResultExtended.MarketActionResultCode Convert(MarketResult result) => result switch
    {
        MarketResult.Success => MarketActionResultExtended.MarketActionResultCode.Success,
        MarketResult.NotAvailable => MarketActionResultExtended.MarketActionResultCode.NotAvailable,
        MarketResult.ItemNotFound => MarketActionResultExtended.MarketActionResultCode.ItemNotFound,
        MarketResult.ItemNotSellable => MarketActionResultExtended.MarketActionResultCode.ItemNotSellable,
        MarketResult.PriceNotAllowed => MarketActionResultExtended.MarketActionResultCode.PriceNotAllowed,
        MarketResult.TooManyListings => MarketActionResultExtended.MarketActionResultCode.TooManyListings,
        MarketResult.ListingNotFound => MarketActionResultExtended.MarketActionResultCode.ListingNotFound,
        MarketResult.OwnListing => MarketActionResultExtended.MarketActionResultCode.OwnListing,
        MarketResult.NotEnoughCoins => MarketActionResultExtended.MarketActionResultCode.NotEnoughCoins,
        MarketResult.InventoryFull => MarketActionResultExtended.MarketActionResultCode.InventoryFull,
        MarketResult.Failed => MarketActionResultExtended.MarketActionResultCode.Failed,
        _ => MarketActionResultExtended.MarketActionResultCode.Failed,
    };

    private static MarketHistoryExtended.MarketHistoryKind GetHistoryKind(MarketTransaction transaction, Guid accountId) => transaction.Kind switch
    {
        MarketTransactionKind.Sale when transaction.SellerAccountId == accountId => MarketHistoryExtended.MarketHistoryKind.Sold,
        MarketTransactionKind.Sale => MarketHistoryExtended.MarketHistoryKind.Bought,
        MarketTransactionKind.Expiration => MarketHistoryExtended.MarketHistoryKind.Expired,
        _ => MarketHistoryExtended.MarketHistoryKind.TakenBack,
    };

    private static string Shorten(string text, int maximumBytes)
    {
        var size = 0;
        var length = 0;
        foreach (var rune in text.EnumerateRunes())
        {
            size += rune.Utf8SequenceLength;
            if (size > maximumBytes)
            {
                return text[..length];
            }

            length += rune.Utf16SequenceLength;
        }

        return text;
    }

    private static uint ToUInt(int value) => (uint)Math.Max(value, 0);

    private static ushort ToUShort(int value) => (ushort)Math.Clamp(value, 0, ushort.MaxValue);

    private async ValueTask SendListingsAsync(MarketListingsExtended.MarketListingsKind kind, MarketListingPage page, byte token, string sellerName)
    {
        if (this._player.Connection is not { } connection)
        {
            return;
        }

        var itemSerializer = this._player.ItemSerializer;
        var ownAccountId = this._player.Account?.GetId();
        var now = DateTime.UtcNow;
        var listings = page.Listings
            .Select(listing => (Listing: listing, Item: listing.Deposit?.Items.FirstOrDefault()))
            .Where(entry => entry.Item?.Definition is not null)
            .Take(byte.MaxValue)
            .ToList();

        int Write()
        {
            var headerSize = MarketListingsExtendedRef.GetRequiredSize(0, 0);
            var maximumSize = headerSize + (listings.Count * MarketListingsExtendedRef.MarketListingEntryRef.GetRequiredSize(itemSerializer.NeededSpace));
            var span = connection.Output.GetSpan(maximumSize)[..maximumSize];
            span.Clear();
            _ = new MarketListingsExtendedRef(span)
            {
                Kind = kind,
                Token = token,
                Count = (byte)listings.Count,
                Page = ToUShort(page.Page),
                PageCount = ToUShort(page.PageCount),
                TotalCount = ToUInt(page.TotalCount),
                SellerName = sellerName,
            };

            var actualSize = headerSize;
            foreach (var (listing, item) in listings)
            {
                var entry = new MarketListingsExtendedRef.MarketListingEntryRef(span[actualSize..])
                {
                    Price = ToUInt(listing.Price),
                    SecondsLeft = (uint)Math.Clamp((listing.ExpiresAt - now).TotalSeconds, 0, uint.MaxValue),
                    SellerName = listing.SellerName,
                    IsOwn = listing.AccountId == ownAccountId,
                };
                listing.Id.TryWriteBytes(entry.ListingId);
                var itemSize = itemSerializer.SerializeItem(entry.ItemData, item!);
                entry.ItemLength = (byte)itemSize;
                actualSize += MarketListingsExtendedRef.MarketListingEntryRef.GetRequiredSize(itemSize);
            }

            span[..actualSize].SetPacketSize();
            return actualSize;
        }

        await connection.SendAsync(Write).ConfigureAwait(false);
    }
}
