// <copyright file="MarketStallAppearance.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// The appearance of a seller at the time when it was loaded from the database.
/// </summary>
internal sealed class MarketStallAppearance : IAppearanceData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarketStallAppearance"/> class.
    /// </summary>
    /// <param name="character">The character of the seller.</param>
    public MarketStallAppearance(Character character)
    {
        var now = DateTime.UtcNow;
        this.CharacterClass = character.CharacterClass;
        this.CharacterStatus = character.CharacterStatus;
        this.FullAncientSetEquipped = character.HasFullAncientSetEquipped();
        this.EquippedItems = character.Inventory?.Items
            .Where(item => item.Definition is not null && item.ItemSlot <= InventoryConstants.LastEquippableItemSlotIndex && item.IsShownInAppearance(now))
            .Select(item => item.GetAppearance())
            .ToList() ?? [];
    }

    /// <inheritdoc />
    /// <remarks>It never changes; a stall gets a new appearance instead.</remarks>
    public event EventHandler? AppearanceChanged
    {
        add
        {
            // The event is never raised, so there is nothing to subscribe to.
        }

        remove
        {
            // The event is never raised, so there is nothing to unsubscribe from.
        }
    }

    /// <inheritdoc />
    public CharacterClass? CharacterClass { get; }

    /// <inheritdoc />
    public CharacterStatus CharacterStatus { get; }

    /// <inheritdoc />
    public CharacterPose Pose => CharacterPose.Standing;

    /// <inheritdoc />
    public bool FullAncientSetEquipped { get; }

    /// <inheritdoc />
    public IEnumerable<ItemAppearance> EquippedItems { get; }
}
