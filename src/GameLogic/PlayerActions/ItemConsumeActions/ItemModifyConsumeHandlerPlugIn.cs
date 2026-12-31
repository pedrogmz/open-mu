// -----------------------------------------------------------------------
// <copyright file="ItemModifyConsumeHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

using MUnique.OpenMU.GameLogic.ItemRarities;
using MUnique.OpenMU.GameLogic.Views.Inventory;
using MUnique.OpenMU.Persistence;

/// <summary>
/// Consume handler to modify items which are specified by the target slot.
/// </summary>
public abstract class ItemModifyConsumeHandlerPlugIn : BaseConsumeHandlerPlugIn
{
    /// <inheritdoc/>
    public override async ValueTask<bool> ConsumeItemAsync(Player player, Item item, Item? targetItem, FruitUsage fruitUsage)
    {
        if (player.PlayerState.CurrentState != PlayerState.EnteredWorld)
        {
            return false;
        }

        if (targetItem is null)
        {
            return false;
        }

        if (targetItem.ItemSlot <= InventoryConstants.LastEquippableItemSlotIndex)
        {
            // It shouldn't be possible to upgrade an equipped item.
            // The original server allowed this, however people managed to downgrade their maxed out weapons to +6 when some
            // visual bugs on the client occured :D Example: On the server side there is a jewel of bless on a certain slot,
            // but client shows a health potion. When the client then consumes the potion it would apply the bless to item slot 0.
            return false;
        }

        if (!this.CheckPreconditions(player, item))
        {
            return false;
        }

        if (!this.ModifyItem(player, targetItem))
        {
            return false;
        }

        var isBlessOrSoul = this.Key == ItemConstants.JewelOfBless || this.Key == ItemConstants.JewelOfSoul;
        if (!isBlessOrSoul || !Rand.NextRandomBool(targetItem.GetRarityValue(ItemRarityKind.JewelEcho) / 100.0))
        {
            await this.ConsumeSourceItemAsync(player, item).ConfigureAwait(false);
        }

        await player.InvokeViewPlugInAsync<IItemUpgradedPlugIn>(p => p.ItemUpgradedAsync(targetItem)).ConfigureAwait(false);
        return true;
    }

    /// <summary>
    /// Gets the additional success chance which the rarities of an item give for this jewel, in percent.
    /// </summary>
    /// <param name="item">The item which is modified.</param>
    /// <returns>The additional chance.</returns>
    protected int GetRarityChanceBonus(Item item)
    {
        var bonus = item.GetRarityValue(ItemRarityKind.Alchemist);
        if (this.Key == ItemConstants.JewelOfBless)
        {
            bonus += item.GetRarityValue(ItemRarityKind.BlessChance);
        }
        else if (this.Key == ItemConstants.JewelOfSoul)
        {
            bonus += item.GetRarityValue(ItemRarityKind.SoulChance);
        }
        else if (this.Key == ItemConstants.JewelOfLife)
        {
            bonus += item.GetRarityValue(ItemRarityKind.LifeChance);
        }
        else if (this.Key == ItemConstants.JewelOfHarmony)
        {
            bonus += item.GetRarityValue(ItemRarityKind.HarmonyChance);
        }
        else
        {
            // The other jewels only get the general bonus.
        }

        return (int)Math.Round(bonus);
    }

    /// <summary>
    /// Modifies the item.
    /// </summary>
    /// <param name="player">The player who uses the jewel.</param>
    /// <param name="item">The item which should be modified.</param>
    /// <returns>Flag, indicating whether the modification of the item occurred.</returns>
    protected virtual bool ModifyItem(Player player, Item item) => this.ModifyItem(item, player.PersistenceContext);

    /// <summary>
    /// Modifies the item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="persistenceContext">The persistence context.</param>
    /// <returns>Flag indicating whether the modification of the item occured.</returns>
    protected abstract bool ModifyItem(Item item, IContext persistenceContext);
}