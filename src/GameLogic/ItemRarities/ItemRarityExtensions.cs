// <copyright file="ItemRarityExtensions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Persistence;

/// <summary>
/// Extensions for the rarities of items.
/// </summary>
/// <remarks>
/// A rarity is stored as <see cref="ItemOptionLink"/> with an option of the type <see cref="ItemOptionTypes.Rarity"/>.
/// The number of the option is the <see cref="ItemRarityKind"/>, the level of the link is the roll and its index is the place.
/// </remarks>
public static class ItemRarityExtensions
{
    /// <summary>
    /// The highest number of rarities which an item can have.
    /// </summary>
    public const int MaximumRarities = 2;

    private const byte ShieldGroup = 6;

    /// <summary>
    /// Gets the rarities of the item, in the order of their places.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The links of the rarities.</returns>
    public static IReadOnlyList<ItemOptionLink> GetRarities(this Item item)
    {
        List<ItemOptionLink>? result = null;
        foreach (var link in item.ItemOptions)
        {
            if (link.ItemOption?.OptionType == ItemOptionTypes.Rarity)
            {
                (result ??= []).Add(link);
            }
        }

        if (result is null)
        {
            return [];
        }

        result.Sort((a, b) => a.Index.CompareTo(b.Index));
        return result;
    }

    /// <summary>
    /// Gets the definition of the rarity of the link.
    /// </summary>
    /// <param name="link">The link.</param>
    /// <returns>The definition, or <see langword="null"/> when the rarity is unknown.</returns>
    public static ItemRarityDefinition? GetRarityDefinition(this ItemOptionLink link) => ItemRarityCatalog.Find(link.ItemOption?.Number ?? 0);

    /// <summary>
    /// Gets the value of a rarity of this item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="kind">The kind of the rarity.</param>
    /// <returns>The value, or 0 when the item doesn't have the rarity.</returns>
    public static float GetRarityValue(this Item item, ItemRarityKind kind)
    {
        foreach (var link in item.ItemOptions)
        {
            if (link.ItemOption is { } option && option.Number == (int)kind && option.OptionType == ItemOptionTypes.Rarity)
            {
                return ItemRarityCatalog.Find(option.Number)?.GetValue(link.Level) ?? 0;
            }
        }

        return 0;
    }

    /// <summary>
    /// Determines which kind of equipment the item is.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The kind of equipment, or <see cref="ItemRarityTargets.None"/> when it can't get rarities.</returns>
    public static ItemRarityTargets GetRarityTarget(this Item item)
    {
        if (item.Definition is not { ItemSlot: { } slotType } definition || definition.IsAmmunition || item.IsTimeLimited())
        {
            return ItemRarityTargets.None;
        }

        if (item.IsTrainablePet() || slotType.ItemSlots.Contains(InventoryConstants.PetSlot))
        {
            return ItemRarityTargets.Pet;
        }

        if (slotType.ItemSlots.Contains(InventoryConstants.WingsSlot))
        {
            return ItemRarityTargets.Wings;
        }

        if (definition.Group == ShieldGroup)
        {
            return ItemRarityTargets.Shield;
        }

        if (slotType.ItemSlots.Any(slot => slot <= InventoryConstants.RightHandSlot))
        {
            return ItemRarityTargets.Weapon;
        }

        if (slotType.ItemSlots.Any(slot => slot >= InventoryConstants.PendantSlot && slot <= InventoryConstants.Ring2Slot))
        {
            return ItemRarityTargets.Jewelry;
        }

        return slotType.ItemSlots.Any(slot => slot < InventoryConstants.WingsSlot) ? ItemRarityTargets.Armor : ItemRarityTargets.None;
    }

    /// <summary>
    /// Adds a random rarity to the item, unless it already has the maximum number of rarities.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="options">The configured options of all rarities.</param>
    /// <param name="persistenceContext">The persistence context of the item.</param>
    /// <param name="randomizer">The randomizer.</param>
    /// <returns><see langword="true"/> when a rarity was added; otherwise, <see langword="false"/>.</returns>
    public static bool TryAddRandomRarity(this Item item, IEnumerable<IncreasableItemOption> options, IContext persistenceContext, IRandomizer randomizer)
    {
        var target = item.GetRarityTarget();
        if (target == ItemRarityTargets.None)
        {
            return false;
        }

        var current = item.GetRarities();
        if (current.Count >= MaximumRarities)
        {
            return false;
        }

        var candidates = options
            .Where(option => option.Weight > 0
                             && ItemRarityCatalog.Find(option.Number) is { } definition
                             && (definition.Targets & target) != 0
                             && current.All(link => link.ItemOption!.Number != option.Number)
                             && IsUseful(definition.Kind, item))
            .ToList();
        if (candidates.Count == 0)
        {
            return false;
        }

        var selected = SelectByWeight(candidates, randomizer);
        var newLink = persistenceContext.CreateNew<ItemOptionLink>();
        newLink.ItemOption = selected;
        newLink.Level = RollValue(randomizer);
        newLink.Index = current.Any(link => link.Index == 0) ? 1 : 0;
        item.ItemOptions.Add(newLink);
        if (selected.Number == (int)ItemRarityKind.Awakening)
        {
            item.HasSkill = true;
        }

        return true;
    }

    /// <summary>
    /// Rolls the value of the worst rarity of the item again.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="randomizer">The randomizer.</param>
    /// <returns><see langword="true"/> when there was a rarity with a value; otherwise, <see langword="false"/>.</returns>
    public static bool TryRerollWorstRarity(this Item item, IRandomizer randomizer)
    {
        if (item.GetRarities().Where(link => link.GetRarityDefinition() is { IsFixed: false }).MinBy(link => link.Level) is not { } worst)
        {
            return false;
        }

        worst.Level = RollValue(randomizer);
        return true;
    }

    /// <summary>
    /// Removes the worst rarity of the item. Rarities without a value count as the best.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns><see langword="true"/> when a rarity was removed; otherwise, <see langword="false"/>.</returns>
    public static bool TryRemoveWorstRarity(this Item item)
    {
        if (item.GetRarities().MinBy(GetEffectiveRoll) is not { } worst)
        {
            return false;
        }

        item.RemoveRarity(worst);
        return true;
    }

    /// <summary>
    /// Rolls a value. Low values are more frequent than high ones.
    /// </summary>
    /// <param name="randomizer">The randomizer.</param>
    /// <returns>The roll, from <see cref="ItemRarityDefinition.MinimumRoll"/> to <see cref="ItemRarityDefinition.MaximumRoll"/>.</returns>
    internal static int RollValue(IRandomizer randomizer)
    {
        var random = randomizer.NextInt(0, 10000) / 10000.0;
        return Math.Clamp((int)Math.Ceiling(ItemRarityDefinition.MaximumRoll * random * random), ItemRarityDefinition.MinimumRoll, ItemRarityDefinition.MaximumRoll);
    }

    private static int GetEffectiveRoll(ItemOptionLink link) => link.GetRarityDefinition() is { IsFixed: true } ? ItemRarityDefinition.MaximumRoll : link.Level;

    private static bool IsUseful(ItemRarityKind kind, Item item)
    {
        var definition = item.Definition!;
        return kind switch
        {
            ItemRarityKind.Awakening => !item.HasSkill && definition.Skill is not null,
            ItemRarityKind.FireFalcon => item.IsDarkRaven(),
            ItemRarityKind.WarHorse => ItemConstants.DarkHorse == new ItemIdentifier(definition.Number, definition.Group),
            ItemRarityKind.AlphaWolf => ItemConstants.Fenrir == new ItemIdentifier(definition.Number, definition.Group),
            ItemRarityKind.Lightness => definition.Requirements.Any(r => r.Attribute == Stats.TotalStrengthRequirementValue),
            ItemRarityKind.Dexterity => definition.Requirements.Any(r => r.Attribute == Stats.TotalAgilityRequirementValue),
            _ => true,
        };
    }

    private static IncreasableItemOption SelectByWeight(IReadOnlyList<IncreasableItemOption> candidates, IRandomizer randomizer)
    {
        var remaining = randomizer.NextInt(0, candidates.Sum(option => option.Weight));
        foreach (var candidate in candidates)
        {
            remaining -= candidate.Weight;
            if (remaining < 0)
            {
                return candidate;
            }
        }

        return candidates[^1];
    }

    private static void RemoveRarity(this Item item, ItemOptionLink link)
    {
        item.ItemOptions.Remove(link);
        if (link.ItemOption?.Number == (int)ItemRarityKind.Awakening)
        {
            // The rarity is only given to weapons without their skill, so it was the one which gave it.
            item.HasSkill = false;
        }
    }
}
