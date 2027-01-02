// <copyright file="AlignItemNamesWithClientTest.cs" company="MUnique">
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
/// Tests that the items of the summoner, the rage fighter and the dark lord have the names of the game client in the season 6 data,
/// and that the update gives them to existing databases.
/// </summary>
[TestFixture]
internal class AlignItemNamesWithClientTest
{
    private static readonly (short Number, string SetName, string BonusPrefix)[] Sets =
    [
        (39, "Violent Wind", "Violent"),
        (42, "Demonic", "Demonic"),
        (43, "Storm Blitz", "Storm"),
        (44, "Eternal Wing", "Eternal"),
        (51, "Royal", "Royal"),
        (59, "Sacred Fire", "Sacred"),
        (60, "Storm Jahad", "Storm"),
        (61, "Piercing Groove", "Piercing"),
    ];

    /// <summary>
    /// Tests that a new season 6 database has the names of the client, linked to their sources.
    /// </summary>
    [Test]
    public async Task NewDatabaseHasClientNamesAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;

        AssertNames(gameConfiguration);
    }

    /// <summary>
    /// Tests that the update renames the items and set bonuses of a database which was created with the previous names,
    /// that it keeps a name which was changed in the configuration, and that applying it twice keeps the result.
    /// </summary>
    [Test]
    public async Task UpdateRenamesItemsAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        var expectedNames = GetAllNames(gameConfiguration);
        SetPreviousNames(gameConfiguration);
        var customizedBoots = GetItem(gameConfiguration, (byte)ItemGroups.Boots, 42);
        var expectedBootsName = LocalizedString.FromResource(() => Properties.ItemNames.BlackRoseBoots);
        customizedBoots.Name = new LocalizedString("My Boots");

        var update = new AlignItemNamesWithClientPlugIn();
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);

        Assert.That(customizedBoots.Name.ValueInNeutralLanguage, Is.EqualTo("My Boots"));
        customizedBoots.Name = expectedBootsName;
        AssertNames(gameConfiguration);
        Assert.That(GetAllNames(gameConfiguration), Is.EqualTo(expectedNames));
    }

    private static void AssertNames(GameConfiguration gameConfiguration)
    {
        foreach (var (number, setName, bonusPrefix) in Sets)
        {
            var pieces = gameConfiguration.Items
                .Where(item => item.Number == number && item.Group is >= (byte)ItemGroups.Helm and <= (byte)ItemGroups.Boots)
                .ToList();
            Assert.That(pieces, Has.Count.GreaterThanOrEqualTo(4));
            Assert.That(pieces.Select(item => item.Name.ValueInNeutralLanguage), Has.All.StartWith(setName + " "));
            Assert.That(pieces.Select(item => item.Name.SourceKey), Has.All.StartWith("ItemNames/"));

            var bonuses = GetSetBonuses(gameConfiguration, number);
            Assert.That(bonuses.Select(set => set.Name.ValueInNeutralLanguage), Is.EquivalentTo(GetSetBonusNames(bonusPrefix)));
            Assert.That(bonuses.Select(set => set.Name.SourceKey), Has.All.StartWith("ArmorSetNames/"));
        }

        Assert.That(GetItem(gameConfiguration, (byte)ItemGroups.Swords, 33).Name.ValueInNeutralLanguage, Is.EqualTo("Holy Storm Claws"));
        Assert.That(GetItem(gameConfiguration, (byte)ItemGroups.Staff, 14).Name.ValueInNeutralLanguage, Is.EqualTo("Mystery Stick"));
        Assert.That(GetItem(gameConfiguration, (byte)ItemGroups.Staff, 21).Name.ValueInNeutralLanguage, Is.EqualTo("Book of Samut"));
    }

    private static void SetPreviousNames(GameConfiguration gameConfiguration)
    {
        foreach (var renamed in AlignItemNamesWithClientPlugIn.RenamedItems)
        {
            GetItem(gameConfiguration, renamed.Group, renamed.Number).Name = new LocalizedString(renamed.PreviousName);
        }

        foreach (var (number, prefix) in AlignItemNamesWithClientPlugIn.PreviousSetBonusPrefixes)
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
            .Select(name => name ?? string.Empty)
            .ToList();
    }

    private static IEnumerable<string> GetSetBonusNames(string prefix)
    {
        yield return prefix + " Defense Rate Bonus";
        for (var level = 10; level <= 15; level++)
        {
            yield return $"{prefix} Defense Bonus (Level {level})";
        }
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
