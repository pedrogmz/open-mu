// <copyright file="NewSeasonClassItemsDataTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Items;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;
using MUnique.OpenMU.Persistence.InMemory;

/// <summary>
/// Tests the items of the classes of later seasons (grow lancer, rune wizard and illusion knight).
/// </summary>
[TestFixture]
internal class NewSeasonClassItemsDataTest
{
    private const int WeaponCount = 16;
    private const int ShieldCount = 7;
    private const int ArmorPieceCount = 95;
    private const int WingCount = 6;
    private const int ArmorSetCount = 19;

    /// <summary>
    /// The number of the Cloak of Isolation (12,421), the fourth wing of the Shining Lancer.
    /// </summary>
    private const short CloakOfIsolationNumber = 421;

    /// <summary>
    /// The set groups of an armor set: one for the defense rate bonus and one for each set level from 10 to 15.
    /// </summary>
    private const int SetGroupsPerArmorSet = 7;

    private static readonly CharacterClassNumber[] GrowLancers = [CharacterClassNumber.GrowLancer, CharacterClassNumber.MirageLancer, CharacterClassNumber.ShiningLancer];

    private static readonly CharacterClassNumber[] RuneWizards = [CharacterClassNumber.RuneWizard, CharacterClassNumber.RuneSpellMaster, CharacterClassNumber.GrandRuneMaster];

    private static readonly CharacterClassNumber[] IllusionKnights = [CharacterClassNumber.IllusionKnight, CharacterClassNumber.MirageKnight, CharacterClassNumber.IllusionMaster];

    /// <summary>
    /// Tests that a new database contains the items of the classes of later seasons.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task NewDatabaseContainsItemsOfNewSeasonClassesAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;

        AssertItems(gameConfiguration);
    }

    /// <summary>
    /// Tests that the update adds the items of the classes of later seasons to an existing database, and that applying it twice changes nothing.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task UpdateAddsItemsToExistingDatabaseAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        RemoveItemsOfNewSeasonClasses(gameConfiguration);
        var bonusTableCount = gameConfiguration.ItemLevelBonusTables.Count;
        var itemOptionCount = gameConfiguration.ItemOptions.Count;

        var update = new AddNewSeasonClassItemsUpdatePlugIn();
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);

        Assert.That(gameConfiguration.ItemLevelBonusTables, Has.Count.EqualTo(bonusTableCount));

        // Each wing gets its own option definition (its additional option), the excellent options are shared.
        Assert.That(gameConfiguration.ItemOptions, Has.Count.EqualTo(itemOptionCount + WingCount));
        AssertItems(gameConfiguration);
    }

    private static void AssertItems(GameConfiguration gameConfiguration)
    {
        var ownItems = gameConfiguration.Items.Where(IsItemOfNewSeasonClasses).ToList();
        Assert.Multiple(() =>
        {
            Assert.That(ownItems.Count(item => item.Group <= (byte)ItemGroups.Staff), Is.EqualTo(WeaponCount));
            Assert.That(ownItems.Count(item => item.Group == (byte)ItemGroups.Shields), Is.EqualTo(ShieldCount));
            Assert.That(ownItems.Count(item => item.Group is >= (byte)ItemGroups.Helm and <= (byte)ItemGroups.Boots), Is.EqualTo(ArmorPieceCount));
            // Without the skill books and the Shining Lancer's Cloak of Isolation, a fourth wing (FourthWingsDataTest).
            Assert.That(ownItems.Count(item => item.Group == (byte)ItemGroups.Orbs && item.Skill is null && item.Number != CloakOfIsolationNumber), Is.EqualTo(WingCount));
            Assert.That(ownItems.All(item => item.StatProfile is not null), Is.True);

            var armorSetGroups = gameConfiguration.ItemSetGroups.Where(set => set.AlwaysApplies && set.Items.Any(i => IsItemOfNewSeasonClasses(i.ItemDefinition!))).ToList();
            Assert.That(armorSetGroups, Has.Count.EqualTo(ArmorSetCount * SetGroupsPerArmorSet));
            Assert.That(armorSetGroups.All(set => set.Name.SourceKey?.StartsWith("ArmorSetNames/", StringComparison.Ordinal) == true), Is.True);

            AssertClasses(gameConfiguration, ItemGroups.Spears, 13, GrowLancers); // Lapid Lance
            AssertClasses(gameConfiguration, ItemGroups.Spears, 23, CharacterClassNumber.ShiningLancer); // Russell Light Lance
            AssertClasses(gameConfiguration, ItemGroups.Swords, 103, CharacterClassNumber.MirageKnight, CharacterClassNumber.IllusionMaster); // Dragon Blade
            AssertClasses(gameConfiguration, ItemGroups.Armor, 116, RuneWizards); // Rune Pad Armor
            AssertClasses(gameConfiguration, ItemGroups.Orbs, 467, CharacterClassNumber.GrandRuneMaster); // Wings of Disillusion

            // Items of season 6 which the classes can use as well:
            AssertContainsClasses(gameConfiguration, ItemGroups.Swords, 0, [.. GrowLancers, .. RuneWizards, .. IllusionKnights]); // Kris
            AssertContainsClasses(gameConfiguration, ItemGroups.Misc1, 8, [.. GrowLancers, .. RuneWizards, .. IllusionKnights]); // Ring of Ice
            AssertContainsClasses(gameConfiguration, ItemGroups.Orbs, 4, CharacterClassNumber.RuneSpellMaster, CharacterClassNumber.GrandRuneMaster); // Wings of Soul
            Assert.That(GetItem(gameConfiguration, ItemGroups.Orbs, 4).QualifiedCharacters.Any(c => c.Number == (int)CharacterClassNumber.RuneWizard), Is.False);

            // The items of level 380 get the guardian option of their group, the shields don't.
            Assert.That(HasGuardianOption(GetItem(gameConfiguration, ItemGroups.Scepters, 30)), Is.True); // Frost Rune Mace
            Assert.That(HasGuardianOption(GetItem(gameConfiguration, ItemGroups.Armor, 304)), Is.True); // Primal Armor
            Assert.That(HasGuardianOption(GetItem(gameConfiguration, ItemGroups.Shields, 40)), Is.False); // Grace Shield
            Assert.That(HasGuardianOption(GetItem(gameConfiguration, ItemGroups.Armor, 300)), Is.False); // Illusion Knight Scale Armor
        });
    }

    private static void RemoveItemsOfNewSeasonClasses(GameConfiguration gameConfiguration)
    {
        foreach (var item in gameConfiguration.Items.Where(IsItemOfNewSeasonClasses).ToList())
        {
            gameConfiguration.Items.Remove(item);

            // Only the wings have option definitions with the id of the item; for other items it may be the id of another definition.
            var ownOptions = item.Group == (byte)ItemGroups.Orbs
                ? gameConfiguration.ItemOptions.Where(o => o.GetId() == GuidHelper.CreateGuid<ItemOptionDefinition>(item.GetItemId())).ToList()
                : [];
            foreach (var option in ownOptions)
            {
                gameConfiguration.ItemOptions.Remove(option);
            }

            foreach (var set in gameConfiguration.ItemSetGroups.Where(set => set.Items.Any(i => i.ItemDefinition == item)).ToList())
            {
                gameConfiguration.ItemSetGroups.Remove(set);
            }
        }

        foreach (var item in gameConfiguration.Items)
        {
            foreach (var characterClass in item.QualifiedCharacters.Where(IsNewSeasonClass).ToList())
            {
                item.QualifiedCharacters.Remove(characterClass);
            }
        }
    }

    private static bool IsNewSeasonClass(CharacterClass characterClass)
    {
        return characterClass.Number >= (int)CharacterClassNumber.GrowLancer;
    }

    private static bool IsItemOfNewSeasonClasses(ItemDefinition item)
    {
        return item.QualifiedCharacters.Count > 0 && item.QualifiedCharacters.All(IsNewSeasonClass);
    }

    private static bool HasGuardianOption(ItemDefinition item)
    {
        return item.PossibleItemOptions.Any(o => o.PossibleOptions.Any(po => po.OptionType == ItemOptionTypes.GuardianOption));
    }

    private static ItemDefinition GetItem(GameConfiguration gameConfiguration, ItemGroups group, short number)
    {
        return gameConfiguration.Items.Single(item => item.Group == (byte)group && item.Number == number);
    }

    private static void AssertClasses(GameConfiguration gameConfiguration, ItemGroups group, short number, params CharacterClassNumber[] classes)
    {
        var item = GetItem(gameConfiguration, group, number);
        Assert.That(item.QualifiedCharacters.Select(c => (CharacterClassNumber)c.Number), Is.EquivalentTo(classes), item.Name.ValueInNeutralLanguage);
    }

    private static void AssertContainsClasses(GameConfiguration gameConfiguration, ItemGroups group, short number, params CharacterClassNumber[] classes)
    {
        var item = GetItem(gameConfiguration, group, number);
        Assert.That(item.QualifiedCharacters.Select(c => (CharacterClassNumber)c.Number), Is.SupersetOf(classes), item.Name.ValueInNeutralLanguage);
    }

    private static async Task<(IContext Context, GameConfiguration GameConfiguration)> CreateSeason6ConfigurationAsync()
    {
        var contextProvider = new InMemoryPersistenceContextProvider();
        var dataInitialization = new VersionSeasonSix.DataInitialization(contextProvider, new NullLoggerFactory());
        await dataInitialization.CreateInitialDataAsync(1, true).ConfigureAwait(false);

        var context = contextProvider.CreateNewContext();
        var gameConfiguration = (await context.GetAsync<GameConfiguration>().ConfigureAwait(false)).First();
        return (context, gameConfiguration);
    }
}
