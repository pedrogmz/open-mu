// <copyright file="OxQuizRewardDelivery.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using MUnique.OpenMU.GameLogic.CashShop;
using MUnique.OpenMU.GameLogic.Inbox;
using MUnique.OpenMU.GameLogic.PlayerShopCurrencies;
using MUnique.OpenMU.GameLogic.Views.Inventory;
using MUnique.OpenMU.Persistence;

/// <summary>
/// Gives the rewards of the OX event to its winners.
/// </summary>
internal static class OxQuizRewardDelivery
{
    /// <summary>
    /// Gives a reward to the player. Items which don't fit into the inventory are sent to the inbox.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="reward">The reward.</param>
    /// <param name="reference">The unique reference of the reward, so that it's never sent twice to the inbox.</param>
    internal static async ValueTask GiveAsync(Player player, OxQuizReward reward, string reference)
    {
        if (reward.Amount <= 0 || player.SelectedCharacter is not { } character)
        {
            return;
        }

        try
        {
            if (reward.Item is not null)
            {
                await GiveItemsAsync(player, character.Id, reward, reference).ConfigureAwait(false);
            }
            else if (await player.TryAddCashShopCoinsAsync(reward.CoinType, reward.Amount).ConfigureAwait(false))
            {
                player.Logger.LogInformation("Player {player} got {amount} {coinType} as reward of the OX event.", player, reward.Amount, reward.CoinType);
                await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.OxQuizRewardFormat), $"{reward.Amount} {player.GetCoinName(reward.CoinType)}").ConfigureAwait(false);
            }
            else
            {
                player.Logger.LogWarning("Player {player} couldn't get {reward} as reward of the OX event.", player, reward);
            }
        }
        catch (Exception ex)
        {
            // The other winners should still get their rewards.
            player.Logger.LogError(ex, "Error when giving the reward {reward} of the OX event to player {player}.", reward, player);
        }
    }

    /// <summary>
    /// Creates the items of the reward. Stackable items are combined to full stacks.
    /// </summary>
    /// <param name="reward">The reward.</param>
    /// <returns>The items.</returns>
    internal static IEnumerable<TemporaryItem> CreateItems(OxQuizReward reward)
    {
        for (var remaining = reward.Amount; remaining > 0;)
        {
            var item = new TemporaryItem { Definition = reward.Item, Level = reward.ItemLevel };
            var pieces = item.IsStackable() ? Math.Clamp(remaining, 1, Math.Max((int)reward.Item!.Durability, 1)) : 1;
            item.Durability = item.IsStackable() ? pieces : reward.Item!.Durability;
            remaining -= pieces;
            yield return item;
        }
    }

    private static async ValueTask GiveItemsAsync(Player player, Guid characterId, OxQuizReward reward, string reference)
    {
        var remainingItems = new List<TemporaryItem>();
        await player.RunPersistenceExclusiveAsync(async () =>
        {
            foreach (var item in CreateItems(reward))
            {
                if (!await TryAddToInventoryAsync(player, item).ConfigureAwait(false))
                {
                    remainingItems.Add(item);
                }
            }
        }).ConfigureAwait(false);

        player.Logger.LogInformation("Player {player} got {reward} as reward of the OX event, {remaining} items go to the inbox.", player, reward, remainingItems.Count);
        if (remainingItems.Count == 0)
        {
            await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.OxQuizRewardFormat), GetText(player, reward)).ConfigureAwait(false);
            return;
        }

        var subject = player.GetLocalizedMessage(nameof(PlayerMessage.OxQuizInboxSubject));
        var parcel = new InboxParcel(characterId, null, subject, reference, remainingItems, 0, player.Culture);
        if (await InboxSender.SendAsync(player.GameContext.PersistenceContextProvider, player.GameContext.Configuration, parcel).ConfigureAwait(false) is not { } delivery)
        {
            player.Logger.LogError("The reward {reward} of the OX event couldn't be sent to the inbox of player {player}.", reward, player);
            return;
        }

        await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.OxQuizRewardInInboxFormat), GetText(player, reward)).ConfigureAwait(false);
        if (delivery.Letter is { } letter && player.GameContext is IGameServerContext gameServerContext)
        {
            await gameServerContext.FriendServer.ForwardLetterAsync(letter).ConfigureAwait(false);
        }
    }

    private static async ValueTask<bool> TryAddToInventoryAsync(Player player, TemporaryItem item)
    {
        // E.g. during a trade, the inventory must not change.
        if (player.PlayerState.CurrentState != PlayerState.EnteredWorld || player.Inventory is not { } inventory)
        {
            return false;
        }

        var persistentItem = item.MakePersistent(player.PersistenceContext);
        if (!await inventory.AddItemAsync(persistentItem).ConfigureAwait(false))
        {
            await player.PersistenceContext.DeleteAsync(persistentItem).ConfigureAwait(false);
            return false;
        }

        await player.InvokeViewPlugInAsync<IItemAppearPlugIn>(p => p.ItemAppearAsync(persistentItem)).ConfigureAwait(false);
        return true;
    }

    private static string GetText(Player player, OxQuizReward reward)
        => $"{reward.Amount} x {reward.Item?.Name.GetTranslation(player.Culture)}{(reward.ItemLevel > 0 ? $" +{reward.ItemLevel}" : string.Empty)}";
}
