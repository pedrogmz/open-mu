// <copyright file="MarketFeaturePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using MUnique.OpenMU.GameLogic.CashShop;
using MUnique.OpenMU.GameLogic.PlayerShopCurrencies;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The market, on which players sell their items to other players for cash shop coins.
/// </summary>
/// <remarks>
/// When it's deactivated, e.g. for maintenance, the items and the coins stay saved, and that time doesn't count for the
/// expiration of the listings.
/// </remarks>
[PlugIn]
[Display(Name = nameof(PlugInResources.MarketFeaturePlugIn_Name), Description = nameof(PlugInResources.MarketFeaturePlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("5A9E3625-6C33-42C2-822D-B9D093FF29C7")]
public class MarketFeaturePlugIn : IFeaturePlugIn, IPeriodicTaskPlugIn, IPlayerStateChangedPlugIn, ISupportCustomConfiguration<MarketConfiguration>, ISupportDefaultCustomConfiguration, IDisabledByDefault
{
    /// <summary>
    /// The interval in which the open market is remembered.
    /// </summary>
    private static readonly TimeSpan ClockInterval = TimeSpan.FromMinutes(1);

    /// <summary>
    /// The interval in which the stalls of the sellers are updated.
    /// </summary>
    private static readonly TimeSpan StallsInterval = TimeSpan.FromSeconds(5);

    /// <summary>
    /// After this time without a call, the market was closed.
    /// </summary>
    private static readonly TimeSpan MaximumClockInterval = TimeSpan.FromMinutes(5);

    /// <summary>
    /// The accounts whose items were sold, and which may be online. The coins of a seller are never changed by the
    /// buyer, because just the game server which holds the account in memory may do that.
    /// </summary>
    /// <remarks>
    /// It's static, because each game server has an own instance of this feature, and the periodic task is yet another
    /// one; and the seller may be on another game server than the buyer.
    /// </remarks>
    private static readonly ConcurrentDictionary<Guid, bool> AccountsWithSales = new();

    private readonly PerServerSchedule _clockSchedule = new();

    private readonly PerServerSchedule _stallsSchedule = new();

    /// <summary>
    /// The stalls of each game server.
    /// </summary>
    private readonly ConditionalWeakTable<IGameContext, MarketStalls> _stalls = new();

    private int _isSubscribedToDeactivation;

    /// <inheritdoc />
    public MarketConfiguration? Configuration { get; set; }

    /// <summary>
    /// Gets the listings which can be bought.
    /// </summary>
    internal MarketCatalog Catalog { get; } = new();

    /// <summary>
    /// Gets the configuration of the market, if it's open.
    /// </summary>
    /// <param name="gameContext">The game context.</param>
    /// <returns>The configuration, or <c>null</c> when the market is closed.</returns>
    public static MarketConfiguration? GetConfiguration(IGameContext gameContext)
        => gameContext.FeaturePlugIns.GetPlugIn<MarketFeaturePlugIn>() is { } plugIn ? plugIn.Configuration ?? new MarketConfiguration() : null;

    /// <inheritdoc />
    public object CreateDefaultConfig() => new MarketConfiguration();

    /// <inheritdoc />
    public async ValueTask PlayerStateChangedAsync(Player player, State previousState, State currentState)
    {
        if (previousState != PlayerState.CharacterSelection || currentState != PlayerState.EnteredWorld)
        {
            return;
        }

        await ReceiveCoinsAsync(player).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask ExecuteTaskAsync(GameContext gameContext)
    {
        if (this._clockSchedule.TryStartRun(gameContext, ClockInterval))
        {
            await KeepOpenAsync(gameContext).ConfigureAwait(false);
        }

        if (this._stallsSchedule.TryStartRun(gameContext, StallsInterval))
        {
            if (Interlocked.Exchange(ref this._isSubscribedToDeactivation, 1) == 0)
            {
                gameContext.PlugInManager.PlugInDeactivated += this.OnPlugInDeactivated;
            }

            await UpdateStallsAsync(gameContext, this._stalls.GetValue(gameContext, context => new MarketStalls(context))).ConfigureAwait(false);
        }

        if (AccountsWithSales.IsEmpty)
        {
            return;
        }

        // The seller may be on another game server of this process. Who is offline receives the coins when entering the game.
        foreach (var player in await gameContext.GetPlayersAsync().ConfigureAwait(false))
        {
            if (player.Account is { } account
                && player.PlayerState.CurrentState is { } state
                && (state == PlayerState.EnteredWorld || state == PlayerState.NpcDialogOpened)
                && AccountsWithSales.ContainsKey(account.GetId()))
            {
                await ReceiveCoinsAsync(player).ConfigureAwait(false);
            }
        }
    }

    /// <inheritdoc />
    public void ForceStart()
    {
        this._clockSchedule.ForceStart();
        this._stallsSchedule.ForceStart();
    }

    /// <summary>
    /// Remembers that an account sold an item, so that it soon receives the coins if it's online.
    /// </summary>
    /// <param name="accountId">The identifier of the account of the seller.</param>
    internal static void AddSale(Guid accountId) => AccountsWithSales[accountId] = true;

    private static async ValueTask KeepOpenAsync(IGameContext gameContext)
    {
        try
        {
            using var context = gameContext.PersistenceContextProvider.CreateNewPlayerContext(gameContext.Configuration);
            var closedFor = await context.KeepMarketOpenAsync(DateTime.UtcNow, MaximumClockInterval).ConfigureAwait(false);
            if (closedFor > TimeSpan.Zero)
            {
                gameContext.LoggerFactory.CreateLogger<MarketFeaturePlugIn>().LogInformation("The market was closed for {ClosedFor}; the listings expire later by that time.", closedFor);
            }
        }
        catch (Exception ex)
        {
            gameContext.LoggerFactory.CreateLogger<MarketFeaturePlugIn>().LogError(ex, "Couldn't save that the market is open.");
        }
    }

    private static async Task UpdateStallsAsync(IGameContext gameContext, MarketStalls stalls)
    {
        try
        {
            await stalls.UpdateAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            gameContext.LoggerFactory.CreateLogger<MarketFeaturePlugIn>().LogError(ex, "Couldn't update the stalls of the market.");
        }
    }

    private static async ValueTask ReceiveCoinsAsync(Player player)
    {
        if (player.Account is not { } account)
        {
            return;
        }

        // It's removed first, so that a sale in the meantime isn't missed.
        AccountsWithSales.TryRemove(account.GetId(), out _);
        try
        {
            var sales = await player.RunPersistenceExclusiveAsync(async () =>
            {
                var grants = await player.PersistenceContext.GetPendingCashShopCoinGrantsAsync(account.GetId()).ConfigureAwait(false);
                var result = grants
                    .Where(grant => grant.AppliedAt is null && grant.Reference?.StartsWith(MarketActions.SaleReferencePrefix, StringComparison.Ordinal) is true)
                    .Select(grant => (Item: grant.Reason, grant.Amount))
                    .ToList();
                if (grants.Count > 0)
                {
                    await player.ApplyPendingCashShopCoinGrantsAsync().ConfigureAwait(false);
                }

                return result;
            }).ConfigureAwait(false);

            foreach (var sale in sales)
            {
                await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.MarketItemSold), sale.Item, sale.Amount, player.GetCoinName(CashShopCoinType.WCoinC)).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            AddSale(account.GetId());
            player.Logger.LogError(ex, "Couldn't give the coins of the sold items to player {Player}; it's tried again.", player);
        }
    }

    /// <summary>
    /// Removes the stalls, because the periodic task isn't executed anymore.
    /// </summary>
    private void OnPlugInDeactivated(object? sender, PlugInEventArgs e)
    {
        if (e.PlugInType != this.GetType())
        {
            return;
        }

        foreach (var (gameContext, stalls) in this._stalls)
        {
            // Without the feature there are no sellers. It handles its exceptions itself.
            _ = UpdateStallsAsync(gameContext, stalls);
        }
    }
}
