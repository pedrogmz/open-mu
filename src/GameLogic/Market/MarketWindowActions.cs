// <copyright file="MarketWindowActions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

using MUnique.OpenMU.GameLogic.CashShop;
using MUnique.OpenMU.GameLogic.Views.Market;
using MUnique.OpenMU.Persistence;

/// <summary>
/// What players do in the windows of the market: looking at the items, and carrying out the <see cref="MarketActions"/>.
/// </summary>
/// <remarks>
/// Everything requires that the player talks to the NPC of the market, except looking at the items of a stall and buying them.
/// </remarks>
public class MarketWindowActions
{
    /// <summary>
    /// The longest text for which a player can search.
    /// </summary>
    internal const int MaximumSearchTextLength = 30;

    private const int MaximumHistoryLength = 50;

    /// <summary>
    /// The number of entries which fit into a message.
    /// </summary>
    private const int MaximumListLength = byte.MaxValue;

    private static readonly TimeSpan RecentIncomeTime = TimeSpan.FromDays(1);

    private readonly MarketActions _actions = new();

    /// <summary>
    /// Shows whether the market is open, and the coins of the account.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <returns>The task.</returns>
    public async ValueTask ShowStateAsync(Player player)
    {
        if (player.Account is not { } account || !(MarketActions.IsTalkingToMarketNpc(player) || IsAtStall(player)))
        {
            return;
        }

        var state = default(MarketState);
        if (MarketFeaturePlugIn.GetConfiguration(player.GameContext) is { } configuration)
        {
            using var context = CreateContext(player);
            var listingCount = await context.CountOpenMarketListingsAsync(account.GetId()).ConfigureAwait(false);
            var recent = await context.GetMarketTransactionsAsync(account.GetId(), DateTime.UtcNow - RecentIncomeTime, int.MaxValue).ConfigureAwait(false);
            var income = recent
                .Where(transaction => transaction.Kind == MarketTransactionKind.Sale && transaction.SellerAccountId == account.GetId())
                .Sum(transaction => (long)transaction.Price - transaction.Commission);
            state = new MarketState(configuration, listingCount, account.GetCashShopCoins(CashShopCoinType.WCoinC), (int)Math.Min(income, int.MaxValue));
        }

        await player.InvokeViewPlugInAsync<IMarketViewPlugIn>(p => p.ShowStateAsync(state)).ConfigureAwait(false);
    }

    /// <summary>
    /// Shows the listings which are found by a search.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="search">The search.</param>
    /// <param name="token">The token which the answer repeats.</param>
    /// <returns>The task.</returns>
    public async ValueTask SearchAsync(Player player, MarketSearch search, byte token)
    {
        if (!IsAvailable(player) || search.Text.Length > MaximumSearchTextLength)
        {
            return;
        }

        var listings = await GetCatalog(player).GetListingsAsync(player.GameContext).ConfigureAwait(false);
        var page = search.SelectPage(listings, player.GameContext.Configuration.JewelMixes);
        await player.InvokeViewPlugInAsync<IMarketViewPlugIn>(p => p.ShowSearchResultAsync(page, token)).ConfigureAwait(false);
    }

    /// <summary>
    /// Shows the listings of a seller.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="sellerName">The name of the character.</param>
    /// <returns>The task.</returns>
    public async ValueTask ShowSellerAsync(Player player, string sellerName)
    {
        if (!IsAvailable(player))
        {
            return;
        }

        var listings = await GetListingsAsync(player, listing => string.Equals(listing.SellerName, sellerName, StringComparison.OrdinalIgnoreCase)).ConfigureAwait(false);

        // The requested name isn't sent back, because it may be anything.
        var name = listings.FirstOrDefault()?.SellerName ?? string.Empty;
        await player.InvokeViewPlugInAsync<IMarketViewPlugIn>(p => p.ShowSellerAsync(name, listings)).ConfigureAwait(false);
    }

    /// <summary>
    /// Shows the listings of a stall on the market map. The player can buy them there, without talking to the NPC.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="stallId">The identifier of the stall on the map.</param>
    /// <returns>The task.</returns>
    public async ValueTask ShowStallAsync(Player player, ushort stallId)
    {
        if (MarketFeaturePlugIn.GetConfiguration(player.GameContext) is null)
        {
            return;
        }

        player.VisitedMarketStall = player.CurrentMap?.GetObject(stallId) as MarketStall;
        if (!(IsAtStall(player) || (MarketActions.IsTalkingToMarketNpc(player) && MarketActions.IsNearVisitedStall(player))) || player.VisitedMarketStall is not { } stall)
        {
            // It's gone, e.g. because everything was sold.
            await player.InvokeViewPlugInAsync<IMarketViewPlugIn>(p => p.ShowSellerAsync(string.Empty, [])).ConfigureAwait(false);
            return;
        }

        var listings = await GetListingsAsync(player, listing => listing.CharacterId == stall.CharacterId).ConfigureAwait(false);
        await this.ShowStateAsync(player).ConfigureAwait(false);
        await player.InvokeViewPlugInAsync<IMarketViewPlugIn>(p => p.ShowSellerAsync(stall.SellerName, listings)).ConfigureAwait(false);
    }

    /// <summary>
    /// Shows the listings of the own account, including the expired ones.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <returns>The task.</returns>
    public async ValueTask ShowOwnListingsAsync(Player player)
    {
        if (!IsAvailable(player) || player.Account is not { } account)
        {
            return;
        }

        // Not the context of the player: it must not track the items of the market.
        using var context = CreateContext(player);
        var listings = (await context.GetOpenMarketListingsAsync(account.GetId()).ConfigureAwait(false)).Take(MaximumListLength).ToList();
        await player.InvokeViewPlugInAsync<IMarketViewPlugIn>(p => p.ShowOwnListingsAsync(listings)).ConfigureAwait(false);
    }

    /// <summary>
    /// Shows the last transactions of the own account.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <returns>The task.</returns>
    public async ValueTask ShowHistoryAsync(Player player)
    {
        if (!IsAvailable(player) || player.Account is not { } account)
        {
            return;
        }

        using var context = CreateContext(player);
        var transactions = await context.GetMarketTransactionsAsync(account.GetId(), DateTime.UnixEpoch, MaximumHistoryLength).ConfigureAwait(false);
        await player.InvokeViewPlugInAsync<IMarketViewPlugIn>(p => p.ShowHistoryAsync(transactions)).ConfigureAwait(false);
    }

    /// <summary>
    /// Offers an item of the inventory, and shows the result.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="itemSlot">The slot of the item in the inventory.</param>
    /// <param name="price">The price in coins.</param>
    /// <returns>The task.</returns>
    public async ValueTask ListItemAsync(Player player, byte itemSlot, int price)
        => await this.FinishAsync(player, MarketActionKind.ListItem, Guid.Empty, await this._actions.ListItemAsync(player, itemSlot, price).ConfigureAwait(false)).ConfigureAwait(false);

    /// <summary>
    /// Buys an item, and shows the result.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="listingId">The identifier of the listing.</param>
    /// <returns>The task.</returns>
    public async ValueTask BuyItemAsync(Player player, Guid listingId)
        => await this.FinishAsync(player, MarketActionKind.Buy, listingId, await this._actions.BuyItemAsync(player, listingId).ConfigureAwait(false)).ConfigureAwait(false);

    /// <summary>
    /// Takes back an own item, and shows the result.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="listingId">The identifier of the listing.</param>
    /// <returns>The task.</returns>
    public async ValueTask TakeBackItemAsync(Player player, Guid listingId)
        => await this.FinishAsync(player, MarketActionKind.TakeBack, listingId, await this._actions.TakeBackItemAsync(player, listingId).ConfigureAwait(false)).ConfigureAwait(false);

    private static bool IsAvailable(Player player)
        => MarketActions.IsTalkingToMarketNpc(player) && MarketFeaturePlugIn.GetConfiguration(player.GameContext) is not null;

    private static MarketCatalog GetCatalog(Player player)
        => player.GameContext.FeaturePlugIns.GetPlugIn<MarketFeaturePlugIn>()?.Catalog ?? throw new InvalidOperationException("The market is closed.");

    /// <summary>
    /// Determines whether the player looks at a stall while walking around, i.e. without talking to an NPC or trading.
    /// </summary>
    private static bool IsAtStall(Player player)
        => player.PlayerState.CurrentState == PlayerState.EnteredWorld && MarketActions.IsNearVisitedStall(player);

    private static async ValueTask<IReadOnlyList<MarketListing>> GetListingsAsync(Player player, Func<MarketListing, bool> filter)
        => (await GetCatalog(player).GetListingsAsync(player.GameContext).ConfigureAwait(false))
            .Where(filter)
            .OrderByDescending(listing => listing.CreatedAt)
            .Take(MaximumListLength)
            .ToList();

    private static IPlayerContext CreateContext(Player player)
        => player.GameContext.PersistenceContextProvider.CreateNewPlayerContext(player.GameContext.Configuration);

    private async ValueTask FinishAsync(Player player, MarketActionKind action, Guid listingId, MarketResult result)
    {
        if (result == MarketResult.Disconnected)
        {
            return;
        }

        if (player.GameContext.FeaturePlugIns.GetPlugIn<MarketFeaturePlugIn>() is { } plugIn)
        {
            await plugIn.Catalog.InvalidateAsync().ConfigureAwait(false);
        }

        await player.InvokeViewPlugInAsync<IMarketViewPlugIn>(p => p.ShowActionResultAsync(action, result, listingId)).ConfigureAwait(false);
        await this.ShowStateAsync(player).ConfigureAwait(false);
    }
}
