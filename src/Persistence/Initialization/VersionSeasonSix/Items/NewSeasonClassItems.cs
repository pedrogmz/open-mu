// <copyright file="NewSeasonClassItems.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Items;

/// <summary>
/// Completes the items of the classes of later seasons (grow lancer, rune wizard and illusion knight): the items of
/// season 6 which they can use as well, and the guardian options of their items of level 380.
/// </summary>
/// <remarks>
/// Their own weapons, armors and wings are created by <see cref="Weapons"/>, <see cref="Armors"/> and <see cref="Wings"/>.
/// </remarks>
internal static class NewSeasonClassItems
{
    /// <summary>
    /// The level requirement of the items which can have the guardian option (the "380 items").
    /// </summary>
    private const int GuardianOptionLevelRequirement = 380;

    /// <summary>
    /// The number of the first class of later seasons, the grow lancer.
    /// </summary>
    private const int FirstNewSeasonClassNumber = (int)CharacterClassNumber.GrowLancer;

    /// <summary>
    /// Gets the items of season 6 which the classes of later seasons can use as well, with these classes.
    /// </summary>
    /// <remarks>
    /// Taken from the item data of season 22, for the classes up to their third class. Items which every class can use
    /// (jewels, potions, ...) have no class restriction, so they are not listed.
    /// </remarks>
    internal static IReadOnlyList<(byte Group, short Number, CharacterClasses Classes)> SharedItems { get; } =
    [
            (0, 0, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Kris
            (0, 1, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Short Sword
            (0, 2, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards), // Rapier
            (0, 5, CharacterClasses.AllIllusionKnights), // Blade
            (0, 13, CharacterClasses.AllIllusionKnights), // Double Blade
            (1, 0, CharacterClasses.AllGrowLancers), // Small Axe
            (1, 1, CharacterClasses.AllGrowLancers), // Hand Axe
            (2, 4, CharacterClasses.AllRuneWizards), // Crystal Morning Star
            (2, 5, CharacterClasses.AllRuneWizards), // Crystal Sword
            (6, 0, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards), // Small Shield
            (6, 1, CharacterClasses.AllGrowLancers), // Horn Shield
            (6, 2, CharacterClasses.AllGrowLancers), // Kite Shield
            (6, 3, CharacterClasses.AllRuneWizards), // Elven Shield
            (6, 4, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards), // Buckler
            (6, 5, CharacterClasses.AllGrowLancers), // Dragon Slayer Shield
            (6, 6, CharacterClasses.AllRuneWizards), // Skull Shield
            (6, 16, CharacterClasses.RuneSpellMasterAndGrandRuneMaster), // Elemental Shield
            (6, 19, CharacterClasses.RuneSpellMasterAndGrandRuneMaster), // Frost Barrier
            (12, 1, CharacterClasses.AllRuneWizards), // Wings of Heaven
            (12, 4, CharacterClasses.RuneSpellMasterAndGrandRuneMaster), // Wings of Soul
            (12, 41, CharacterClasses.AllGrowLancers), // Wings of Curse
            (12, 133, CharacterClasses.AllRuneWizards), // Small Wings of Heaven
            (12, 262, CharacterClasses.AllGrowLancers | CharacterClasses.MirageKnightAndIllusionMaster), // Cloak of Death
            (12, 264, CharacterClasses.RuneSpellMasterAndGrandRuneMaster), // Wings of Magic
            (13, 0, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Guardian Angel
            (13, 1, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Imp
            (13, 2, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Horn of Uniria
            (13, 3, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Horn of Dinorant
            (13, 8, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Ring of Ice
            (13, 9, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Ring of Poison
            (13, 10, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Transformation Ring
            (13, 12, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pendant of Lighting
            (13, 13, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pendant of Fire
            (13, 20, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Wizard's Ring
            (13, 21, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Ring of Fire
            (13, 22, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Ring of Earth
            (13, 23, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Ring of Wind
            (13, 24, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Ring of Magic
            (13, 25, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pendant of Ice
            (13, 26, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pendant of Wind
            (13, 27, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pendant of Water
            (13, 28, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pendant of Ability
            (13, 37, CharacterClasses.AllGrowLancers | CharacterClasses.RuneSpellMasterAndGrandRuneMaster | CharacterClasses.MirageKnightAndIllusionMaster), // Horn of Fenrir
            (13, 38, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Moonstone Pendant
            (13, 39, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Elite Skeleton Transformation Ring
            (13, 40, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Jack O'lantern Transformation Ring
            (13, 41, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Christmas Transformation Ring
            (13, 42, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Game Master Transformation Ring
            (13, 64, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Demon
            (13, 65, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Spirit of Guardian
            (13, 67, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pet Rudolf
            (13, 68, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Snowman Transformation Ring
            (13, 76, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Panda Transformation Ring
            (13, 80, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pet Panda
            (13, 106, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pet Unicorn
            (13, 107, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Lethal Wizard's Ring
            (13, 109, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Sapphire Ring
            (13, 110, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Ruby Ring
            (13, 111, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Topaz Ring
            (13, 112, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Amethyst Ring
            (13, 113, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Ruby Necklace
            (13, 114, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Emerald Necklace
            (13, 115, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Sapphire Necklace
            (13, 122, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Skeleton Transformation Ring
            (13, 123, CharacterClasses.AllGrowLancers | CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights), // Pet Skeleton
    ];

    /// <summary>
    /// Completes the items of the classes of later seasons in the given configuration.
    /// </summary>
    /// <param name="gameConfiguration">The game configuration.</param>
    internal static void Apply(GameConfiguration gameConfiguration)
    {
        AddClassesToSharedItems(gameConfiguration);
        AddGuardianOptions(gameConfiguration);
    }

    private static void AddClassesToSharedItems(GameConfiguration gameConfiguration)
    {
        foreach (var (group, number, classes) in SharedItems)
        {
            var item = gameConfiguration.Items.FirstOrDefault(i => i.Group == group && i.Number == number);
            if (item is null || item.QualifiedCharacters.Count == 0)
            {
                // Without a class restriction, every class can use it already.
                continue;
            }

            var missingClasses = gameConfiguration.DetermineCharacterClasses(classes, ignoreMissing: true)
                .Where(characterClass => !item.QualifiedCharacters.Contains(characterClass))
                .ToList();
            missingClasses.ForEach(item.QualifiedCharacters.Add);
        }
    }

    private static void AddGuardianOptions(GameConfiguration gameConfiguration)
    {
        foreach (var item in gameConfiguration.Items.Where(IsGuardianOptionItemOfNewSeasonClass))
        {
            var optionGroup = item.Group <= (byte)ItemGroups.Staff ? ItemGroups.Weapon : (ItemGroups)item.Group;
            var option = gameConfiguration.ItemOptions.FirstOrDefault(o => o.PossibleOptions.Any(po => po.OptionType == ItemOptionTypes.GuardianOption && po.Number == (int)optionGroup));
            if (option is not null && !item.PossibleItemOptions.Contains(option))
            {
                item.PossibleItemOptions.Add(option);
            }
        }
    }

    private static bool IsGuardianOptionItemOfNewSeasonClass(ItemDefinition item)
    {
        var isWeaponOrArmor = item.Group <= (byte)ItemGroups.Staff || item.Group is >= (byte)ItemGroups.Helm and <= (byte)ItemGroups.Boots;
        return isWeaponOrArmor
               && item.QualifiedCharacters.Count > 0
               && item.QualifiedCharacters.All(characterClass => characterClass.Number >= FirstNewSeasonClassNumber)
               && item.Requirements.Any(requirement => requirement.Attribute?.Id == Stats.Level.Id && requirement.MinimumValue == GuardianOptionLevelRequirement);
    }
}
