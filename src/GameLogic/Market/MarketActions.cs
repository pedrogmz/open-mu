// <copyright file="MarketActions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

using System.Globalization;
using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.GameLogic.CashShop;
using MUnique.OpenMU.GameLogic.PlayerShopCurrencies;
using MUnique.OpenMU.GameLogic.Views.Inventory;
using MUnique.OpenMU.Persistence;

/// <summary>
/// The actions of the players on the market.
/// </summary>
/// <remarks>
/// Every action is one single save of the context of the acting player, which moves the item and closes or creates the
/// listing: either everything of it is saved, or nothing. If two players act on the same listing at the same time, the
/// database rejects the later one. The changes in memory are only undone when it's known that they weren't saved;
/// otherwise, the player is disconnected and continues with the state of the database.
/// </remarks>
public class MarketActions
{
    /// <summary>
    /// The start of the <see cref="CashShopCoinGrant.Reference"/> of the coins of a sale; the identifier of the listing follows.
    /// </summary>
    internal const string SaleReferencePrefix = "market-sale:";

    private const CashShopCoinType CoinType = CashShopCoinType.WCoinC;

    private enum SaveResult
    {
        Saved,
        NotSaved,
        Unknown,
    }

    /// <summary>
    /// Moves an item from the inventory of the player to the market.
    /// </summary>
    /// <param name="player">The player who sells the item.</param>
    /// <param name="itemSlot">The slot of the item in the inventory.</param>
    /// <param name="price">The price in coins.</param>
    /// <returns>The result.</returns>
    public ValueTask<MarketResult> ListItemAsync(Player player, byte itemSlot, int price)
        => RunAsync(player, (configuration, account, character) => ListItemAsync(player, configuration, account, character, itemSlot, price));

    /// <summary>
    /// Buys an item: takes its price from the coins of the player and moves the item to the inventory.
    /// </summary>
    /// <param name="player">The player who buys the item.</param>
    /// <param name="listingId">The identifier of the listing.</param>
    /// <returns>The result.</returns>
    public ValueTask<MarketResult> BuyItemAsync(Player player, Guid listingId)
        => RunAsync(player, (configuration, account, character) => CloseListingAsync(player, configuration, account, character, listingId, true));

    /// <summary>
    /// Moves an item, which wasn't sold, back to the inventory of its seller, no matter if the listing is expired.
    /// </summary>
    /// <param name="player">The seller.</param>
    /// <param name="listingId">The identifier of the listing.</param>
    /// <returns>The result.</returns>
    public ValueTask<MarketResult> TakeBackItemAsync(Player player, Guid listingId)
        => RunAsync(player, (configuration, account, character) => CloseListingAsync(player, configuration, account, character, listingId, false));

    private static async ValueTask<MarketResult> RunAsync(Player player, Func<MarketConfiguration, Account, Character, ValueTask<MarketResult>> action)
    {
        var result = await player.RunPersistenceExclusiveAsync(async () =>
        {
            if (player.IsTemplatePlayer
                || player.Account is not { } account
                || player.SelectedCharacter is not { } character
                || player.Inventory is null
                || player.ShopStorage is not { } shop
                || player.PlayerState.CurrentState != PlayerState.NpcDialogOpened
                || player.OpenedNpc?.Definition.NpcWindow != NpcWindow.JuliaWarpMarketServer
                || MarketFeaturePlugIn.GetConfiguration(player.GameContext) is not { } configuration)
            {
                return MarketResult.NotAvailable;
            }

            // A purchase in the personal store changes the inventory of its owner while holding this lock.
            using (await shop.StoreLock.LockAsync().ConfigureAwait(false))
            {
                try
                {
                    // What happened before is saved first. So a rejected save is caused by the action, and undoing the
                    // action is enough. The item is also known to the database then.
                    if (!await player.SaveProgressAsync().ConfigureAwait(false))
                    {
                        return MarketResult.Failed;
                    }
                }
                catch (Exception ex)
                {
                    player.Logger.LogError(ex, "Couldn't save player {Player} before an action on the market.", player);
                    return MarketResult.Failed;
                }

                return await action(configuration, account, character).ConfigureAwait(false);
            }
        }).ConfigureAwait(false);

        if (result == MarketResult.Disconnected)
        {
            await player.DisconnectAsync().ConfigureAwait(false);
        }

        return result;
    }

    private static async ValueTask<MarketResult> ListItemAsync(Player player, MarketConfiguration configuration, Account account, Character character, byte itemSlot, int price)
    {
        if (itemSlot < InventoryConstants.EquippableSlotsCount
            || player.ShopStorage!.ContainsSlot(itemSlot)
            || player.Inventory!.GetItem(itemSlot) is not { Definition: { } definition } item)
        {
            return MarketResult.ItemNotFound;
        }

        if (!definition.IsTradable || !definition.IsPersonalStoreSellable || definition.IsBoundToCharacter || item.IsTimeLimited())
        {
            return MarketResult.ItemNotSellable;
        }

        if (!configuration.IsPriceAllowed(price))
        {
            return MarketResult.PriceNotAllowed;
        }

        var context = player.PersistenceContext;
        if (await context.CountOpenMarketListingsAsync(account.GetId()).ConfigureAwait(false) >= configuration.MaximumListingsPerAccount)
        {
            return MarketResult.TooManyListings;
        }

        var now = DateTime.UtcNow;
        var listing = context.CreateNew<MarketListing>();
        var deposit = context.CreateNew<ItemStorage>();
        listing.AccountId = account.GetId();
        listing.CharacterId = character.GetId();
        listing.SellerName = character.Name;
        listing.Price = price;
        listing.CreatedAt = now;
        listing.ExpiresAt = now + configuration.ListingDuration;
        listing.Status = MarketListingStatus.Open;
        listing.Deposit = deposit;

        // Otherwise, the next owner would offer it for this price after moving it into the own personal store.
        item.SetStorePrice(null);
        await player.Inventory.RemoveItemAsync(item).ConfigureAwait(false);
        deposit.Items.Add(item);

        var saveResult = await SaveAsync(player, listing.Id).ConfigureAwait(false);
        if (saveResult == SaveResult.Unknown)
        {
            return MarketResult.Disconnected;
        }

        if (saveResult == SaveResult.NotSaved)
        {
            deposit.Items.Remove(item);
            await player.Inventory.AddItemAsync(itemSlot, item).ConfigureAwait(false);
            context.Detach(listing);
            return MarketResult.Failed;
        }

        // From now on, the item belongs to the market, so this context must not write it anymore.
        context.Detach(listing);
        player.Logger.LogInformation(
            "Market: {Player} listed {Item} (item id {ItemId}) for {Price} coins, listing {ListingId}.",
            player,
            GetDescription(item),
            item.GetId(),
            price,
            listing.Id);
        await player.InvokeViewPlugInAsync<IItemRemovedPlugIn>(p => p.RemoveItemAsync(itemSlot)).ConfigureAwait(false);
        return MarketResult.Success;
    }

    private static async ValueTask<MarketResult> CloseListingAsync(Player player, MarketConfiguration configuration, Account account, Character character, Guid listingId, bool isPurchase)
    {
        var context = player.PersistenceContext;
        if (isPurchase)
        {
            try
            {
                // The coins of the own sales can be spent right away.
                await player.ApplyPendingCashShopCoinGrantsAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                player.Logger.LogError(ex, "Couldn't apply the coin grants of player {Player} before a purchase on the market.", player);
                return MarketResult.Failed;
            }
        }

        if (await context.GetMarketListingAsync(listingId).ConfigureAwait(false) is not { } listing)
        {
            return MarketResult.ListingNotFound;
        }

        var keepsTracking = false;
        try
        {
            var now = DateTime.UtcNow;
            var isExpired = listing.ExpiresAt <= now;
            var isOwn = listing.AccountId == account.GetId();
            if (listing.Status != MarketListingStatus.Open
                || (isPurchase ? isExpired : !isOwn)
                || listing.Deposit is not { } deposit
                || deposit.Items.SingleOrDefault() is not { Definition: not null } item)
            {
                return MarketResult.ListingNotFound;
            }

            if (isPurchase && isOwn)
            {
                return MarketResult.OwnListing;
            }

            var coins = account.GetCashShopCoins(CoinType);
            if (isPurchase && coins < listing.Price)
            {
                return MarketResult.NotEnoughCoins;
            }

            if (player.Inventory!.CheckInvSpace(item) is null)
            {
                return MarketResult.InventoryFull;
            }

            var depositSlot = item.ItemSlot;
            deposit.Items.Remove(item);
            if (!await player.Inventory.AddItemAsync(item).ConfigureAwait(false))
            {
                item.ItemSlot = depositSlot;
                deposit.Items.Add(item);
                return MarketResult.InventoryFull;
            }

            var transaction = context.CreateNew<MarketTransaction>();
            transaction.ListingId = listing.Id;
            transaction.Kind = isPurchase ? MarketTransactionKind.Sale : isExpired ? MarketTransactionKind.Expiration : MarketTransactionKind.Withdrawal;
            transaction.Timestamp = now;
            transaction.SellerAccountId = listing.AccountId;
            transaction.SellerCharacterId = listing.CharacterId;
            transaction.SellerName = listing.SellerName;
            transaction.ItemId = item.GetId();
            transaction.ItemDescription = GetDescription(item);
            transaction.Price = listing.Price;
            listing.Status = isPurchase ? MarketListingStatus.Sold : MarketListingStatus.Returned;

            CashShopCoinGrant? grant = null;
            if (isPurchase)
            {
                transaction.BuyerAccountId = account.GetId();
                transaction.BuyerCharacterId = character.GetId();
                transaction.BuyerName = character.Name;
                transaction.Commission = configuration.CalculateCommission(listing.Price);
                account.SetCashShopCoins(CoinType, coins - listing.Price);
                if (listing.Price > transaction.Commission)
                {
                    grant = context.CreateNew<CashShopCoinGrant>();
                    grant.AccountId = listing.AccountId;
                    grant.CoinType = CoinType;
                    grant.Amount = listing.Price - transaction.Commission;
                    grant.Reason = transaction.ItemDescription;
                    grant.GrantedBy = character.Name;
                    grant.Reference = $"{SaleReferencePrefix}{listing.Id}";
                    grant.CreatedAt = now;
                }
            }

            var saveResult = await SaveAsync(player, transaction.Id).ConfigureAwait(false);
            if (saveResult == SaveResult.Unknown)
            {
                // The changes stay together in the context, so the save of the logout either saves all of them or is rejected.
                keepsTracking = true;
                return MarketResult.Disconnected;
            }

            context.Detach(transaction);
            if (grant is not null)
            {
                context.Detach(grant);
            }

            if (saveResult == SaveResult.NotSaved)
            {
                account.SetCashShopCoins(CoinType, coins);
                await player.Inventory.RemoveItemAsync(item).ConfigureAwait(false);
                deposit.Items.Add(item);
                return MarketResult.ListingNotFound;
            }

            LogTransaction(player, transaction);
            if (isPurchase)
            {
                MarketFeaturePlugIn.AddSale(listing.AccountId);
            }

            await player.InvokeViewPlugInAsync<IItemAppearPlugIn>(p => p.ItemAppearAsync(item)).ConfigureAwait(false);
            return MarketResult.Success;
        }
        finally
        {
            if (!keepsTracking)
            {
                // With the item, if it's still in the deposit. Otherwise, the next action would find the outdated listing.
                context.Detach(listing);
            }
        }
    }

    /// <summary>
    /// Saves an action, and finds out whether it's saved when an error occurs.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="recordId">The identifier of the listing or of the transaction which is created by the action.</param>
    private static async ValueTask<SaveResult> SaveAsync(Player player, Guid recordId)
    {
        try
        {
            if (await player.SaveProgressAsync().ConfigureAwait(false))
            {
                return SaveResult.Saved;
            }
        }
        catch (PersistenceConflictException ex)
        {
            // Even that isn't enough to know it: when the connection is lost during the commit, the context tries it
            // again, and then the database rejects what it has saved before.
            player.Logger.LogWarning(ex, "The database rejected an action of player {Player} on the market, record {RecordId}.", player, recordId);
            try
            {
                using var context = player.GameContext.PersistenceContextProvider.CreateNewPlayerContext(player.GameContext.Configuration);
                if (!await context.IsMarketRecordSavedAsync(recordId).ConfigureAwait(false))
                {
                    return SaveResult.NotSaved;
                }
            }
            catch (Exception checkException)
            {
                player.Logger.LogError(checkException, "Couldn't check the market record {RecordId}.", recordId);
            }
        }
        catch (Exception ex)
        {
            player.Logger.LogError(ex, "Couldn't save an action of player {Player} on the market, record {RecordId}.", player, recordId);
        }

        player.Logger.LogWarning("Market: it's not known whether the record {RecordId} of player {Player} is saved, so the player is disconnected.", recordId, player);
        return SaveResult.Unknown;
    }

    private static void LogTransaction(Player player, MarketTransaction transaction)
    {
        if (transaction.Kind == MarketTransactionKind.Sale)
        {
            player.Logger.LogInformation(
                "Market: {Buyer} bought {Item} (item id {ItemId}) of {Seller} for {Price} coins, commission {Commission}, listing {ListingId}.",
                player,
                transaction.ItemDescription,
                transaction.ItemId,
                transaction.SellerName,
                transaction.Price,
                transaction.Commission,
                transaction.ListingId);
            return;
        }

        player.Logger.LogInformation(
            "Market: {Player} took back {Item} (item id {ItemId}) of the listing {ListingId}, {Kind}.",
            player,
            transaction.ItemDescription,
            transaction.ItemId,
            transaction.ListingId,
            transaction.Kind);
    }

    /// <summary>
    /// Gets the description of the item with its options, in the default language and without its slot.
    /// </summary>
    private static string GetDescription(Item item)
    {
        var text = item.ToString(CultureInfo.InvariantCulture);
        var slotEnd = text.IndexOf(": ", StringComparison.Ordinal);
        return slotEnd < 0 ? text : text[(slotEnd + 2)..];
    }
}
