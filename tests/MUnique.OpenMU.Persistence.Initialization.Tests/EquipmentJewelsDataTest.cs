// <copyright file="EquipmentJewelsDataTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic.ItemRarities;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.Persistence.InMemory;

/// <summary>
/// Tests the data of the equipment jewels and the item rarities.
/// </summary>
[TestFixture]
internal class EquipmentJewelsDataTest
{
    /// <summary>
    /// Tests that a new database has the data, and that the update adds the same to an existing one, but only once.
    /// </summary>
    [Test]
    public async Task UpdateAddsTheSameAsANewDatabaseAsync()
    {
        var contextProvider = new InMemoryPersistenceContextProvider();
        await new VersionSeasonSix.DataInitialization(contextProvider, new NullLoggerFactory()).CreateInitialDataAsync(1, false).ConfigureAwait(false);
        using var context = contextProvider.CreateNewConfigurationContext();
        var configuration = (await context.GetAsync<GameConfiguration>().ConfigureAwait(false)).Single();
        AssertData(configuration);

        configuration.Items.Where(IsJewel).ToList().ForEach(item => configuration.Items.Remove(item));
        configuration.ItemOptions.Remove(configuration.ItemOptions.Single(IsRarities));
        configuration.ItemOptionTypes.Remove(configuration.ItemOptionTypes.Single(type => type == ItemOptionTypes.Rarity));

        var update = new AddEquipmentJewelsUpdatePlugIn();
        await update.ApplyUpdateAsync(context, configuration).ConfigureAwait(false);
        AssertData(configuration);
        await update.ApplyUpdateAsync(context, configuration).ConfigureAwait(false);
        AssertData(configuration);
    }

    private static bool IsJewel(ItemDefinition item) => item is { Group: 14, Number: >= 170 and <= 176 };

    private static bool IsRarities(ItemOptionDefinition definition) => definition.PossibleOptions.Any(option => option.OptionType == ItemOptionTypes.Rarity);

    private static void AssertData(GameConfiguration configuration)
    {
        Assert.That(configuration.Items.Count(IsJewel), Is.EqualTo(7));
        Assert.That(configuration.Items.Where(IsJewel), Has.All.Matches<ItemDefinition>(item => !item.DropsFromMonsters && item.Name.ValueInNeutralLanguage.StartsWith("Jewel of", StringComparison.Ordinal)));
        Assert.That(configuration.ItemOptionTypes.Count(type => type == ItemOptionTypes.Rarity), Is.EqualTo(1));
        var options = configuration.ItemOptions.Single(IsRarities).PossibleOptions;
        Assert.That(options.Select(option => (int)option.Number), Is.EquivalentTo(ItemRarityCatalog.All.Select(rarity => (int)rarity.Kind)));
        Assert.That(options, Has.All.Matches<IncreasableItemOption>(option => option.Weight > 0));
        Assert.That(configuration.Items, Has.None.Matches<ItemDefinition>(item => item.PossibleItemOptions.Any(IsRarities)));
    }
}
