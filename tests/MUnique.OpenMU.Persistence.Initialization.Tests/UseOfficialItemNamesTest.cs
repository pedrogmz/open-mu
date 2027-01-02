// <copyright file="UseOfficialItemNamesTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.Items;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.Persistence.InMemory;

/// <summary>
/// Tests that items have the names of the official client in the season 6 data, and that the update gives them to existing databases.
/// </summary>
[TestFixture]
internal class UseOfficialItemNamesTest
{
    private static readonly (byte Group, short Number, string Name)[] OfficialNames =
    [
        (0, 3, "Katana"),
        (0, 14, "Lightning Sword"),
        (0, 26, "Flameberge"),
        (0, 28, "Rune Bastard Sword"),
        (0, 102, "Zeno Blade"),
        (1, 6, "Nikea Axe"),
        (2, 29, "El Haz Rune Mace"),
        (2, 31, "Light Lord Rune Mace"),
        (4, 23, "Dark Stinger"),
        (5, 13, "Platina Wing Staff"),
        (5, 33, "Chrome Staff"),
        (6, 10, "Large Round Shield"),
        (6, 42, "El Haz Shield"),
        (7, 19, "Holy Spirit Helm"),
        (8, 19, "Holy Spirit Armor"),
        (9, 19, "Holy Spirit Pants"),
        (10, 19, "Holy Spirit Gloves"),
        (11, 19, "Holy Spirit Boots"),
        (8, 24, "Red Spirit Armor"),
        (7, 50, "Divine Helm"),
        (8, 50, "Divine Armor"),
        (9, 50, "Divine Pants"),
        (10, 50, "Divine Gloves"),
        (11, 50, "Divine Boots"),
        (7, 117, "Rune Sphinx Mask"),
        (8, 117, "Rune Sphinx Armor"),
        (9, 117, "Rune Sphinx Pants"),
        (10, 117, "Rune Sphinx Gloves"),
        (11, 117, "Rune Sphinx Boots"),
        (7, 119, "Kenaz Hood"),
        (8, 119, "Kenaz Armor"),
        (9, 119, "Kenaz Pants"),
        (10, 119, "Kenaz Gloves"),
        (11, 119, "Kenaz Boots"),
        (7, 121, "Light Lord Rune Helm"),
        (8, 121, "Light Lord Rune Armor"),
        (9, 121, "Light Lord Rune Pants"),
        (10, 121, "Light Lord Rune Gloves"),
        (11, 121, "Light Lord Rune Boots"),
        (12, 173, "Steel Cloak"),
        (12, 174, "Pitch Black Cloak"),
        (12, 176, "Cloak of Sacrifice"),
        (13, 12, "Pendant of Lightning"),
        (13, 67, "Pet Rudolph"),
        (12, 262, "Cloak of Death"),
    ];

    private static readonly (short Number, string BonusPrefix)[] SetBonusPrefixes =
    [
        (19, "Holy"),
        (50, "Divine"),
        (119, "Kenaz"),
        (121, "Light"),
    ];

    /// <summary>
    /// Tests that a new season 6 database has the official names, linked to their sources.
    /// </summary>
    [Test]
    public async Task NewDatabaseHasOfficialNamesAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;

        AssertNames(gameConfiguration);
    }

    /// <summary>
    /// Tests that the update renames a database which was created with the previous names,
    /// that it keeps a name which was changed in the configuration, and that applying it twice keeps the result.
    /// </summary>
    [Test]
    public async Task UpdateRenamesItemsAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        var expectedNames = GetAllNames(gameConfiguration);
        SetPreviousNames(gameConfiguration);
        Assert.That(GetAllNames(gameConfiguration), Is.Not.EqualTo(expectedNames));
        var customizedCloak = GetItem(gameConfiguration, 12, 174);
        var expectedCloakName = LocalizedString.FromResource(() => Properties.ItemNames.BlackCloak);
        customizedCloak.Name = new LocalizedString("My Cloak");

        var update = new UseOfficialItemNamesUpdatePlugIn();
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);

        Assert.That(customizedCloak.Name.ValueInNeutralLanguage, Is.EqualTo("My Cloak"));
        customizedCloak.Name = expectedCloakName;
        AssertNames(gameConfiguration);
        Assert.That(GetAllNames(gameConfiguration), Is.EqualTo(expectedNames));
    }

    private static void AssertNames(GameConfiguration gameConfiguration)
    {
        foreach (var (group, number, name) in OfficialNames)
        {
            var item = GetItem(gameConfiguration, group, number);
            Assert.That(item.Name.ValueInNeutralLanguage, Is.EqualTo(name));
            Assert.That(item.Name.SourceKey, Does.StartWith("ItemNames/"));
        }

        foreach (var (number, prefix) in SetBonusPrefixes)
        {
            var bonuses = GetSetBonuses(gameConfiguration, number);
            Assert.That(bonuses, Has.Count.EqualTo(7));
            Assert.That(bonuses.Select(set => set.Name.ValueInNeutralLanguage), Has.All.StartWith(prefix + " Defense "));
            Assert.That(bonuses.Select(set => set.Name.SourceKey), Has.All.StartWith("ArmorSetNames/"));
        }
    }

    private static void SetPreviousNames(GameConfiguration gameConfiguration)
    {
        foreach (var renamed in UseOfficialItemNamesUpdatePlugIn.RenamedItems)
        {
            GetItem(gameConfiguration, renamed.Group, renamed.Number).Name = new LocalizedString(renamed.PreviousName);
        }

        foreach (var renamed in UseOfficialItemNamesUpdatePlugIn.RenamedCloakOptions)
        {
            var officialName = LocalizedString.FromResource(renamed.Name).ValueInNeutralLanguage;
            GetItem(gameConfiguration, 12, renamed.Number).PossibleItemOptions
                .Single(option => option.Name.ValueInNeutralLanguage == officialName)
                .Name = new LocalizedString(renamed.PreviousName);
        }

        foreach (var (number, prefix) in UseOfficialItemNamesUpdatePlugIn.PreviousSetBonusPrefixes)
        {
            foreach (var set in GetSetBonuses(gameConfiguration, number))
            {
                set.Name = new LocalizedString(set.SetLevel > 0
                    ? $"{prefix} Defense Bonus (Level {set.SetLevel})"
                    : prefix + " Defense Rate Bonus");
            }
        }
    }

    private static List<string> GetAllNames(GameConfiguration gameConfiguration)
    {
        return gameConfiguration.Items.Select(item => item.Name.ToString())
            .Concat(gameConfiguration.ItemSetGroups.Select(set => set.Name.ToString()))
            .Concat(gameConfiguration.ItemOptions.Select(option => option.Name.ToString()))
            .Select(name => name ?? string.Empty)
            .ToList();
    }

    private static ItemDefinition GetItem(GameConfiguration gameConfiguration, byte group, short number)
    {
        return gameConfiguration.Items.Single(item => item.Group == group && item.Number == number);
    }

    private static List<ItemSetGroup> GetSetBonuses(GameConfiguration gameConfiguration, short number)
    {
        return gameConfiguration.ItemSetGroups
            .Where(set => set.Items.Count > 0 && set.Items.All(item => item.ItemDefinition?.Number == number && item.ItemDefinition.Group is >= (byte)ItemGroups.Helm and <= (byte)ItemGroups.Boots))
            .ToList();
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
