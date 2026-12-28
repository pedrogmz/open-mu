// <copyright file="GuardPhrasesDataTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.PlugIns.GuardPhrases;
using MUnique.OpenMU.Persistence.InMemory;

/// <summary>
/// Tests the initial configuration of the guard phrases.
/// </summary>
[TestFixture]
internal class GuardPhrasesDataTest
{
    /// <summary>
    /// Tests that a new database contains the active plugin, configured with the default phrases and with the guards,
    /// which are referenced instead of being copied.
    /// </summary>
    [Test]
    public async Task NewDatabaseContainsGuardsAndPhrasesAsync()
    {
        var contextProvider = new InMemoryPersistenceContextProvider();
        var dataInitialization = new VersionSeasonSix.DataInitialization(contextProvider, new NullLoggerFactory());
        await dataInitialization.CreateInitialDataAsync(1, true).ConfigureAwait(false);
        using var context = contextProvider.CreateNewContext();
        var gameConfiguration = (await context.GetAsync<GameConfiguration>().ConfigureAwait(false)).First();

        var plugInConfiguration = gameConfiguration.PlugInConfigurations.Single(c => c.TypeId == typeof(GuardPhrasesFeaturePlugIn).GUID);
        var json = plugInConfiguration.CustomConfiguration!;
        TestContext.Out.WriteLine(json);

        Assert.That(plugInConfiguration.IsActive, Is.True);
        Assert.That(json, Does.Not.Contain("\"Designation\""), "The guards should be referenced instead of being serialized completely.");
        Assert.That(json.Split("\"$ref\"").Length - 1, Is.EqualTo(5), "The guards 220, 224, 239, 247 and 249");
        Assert.That(json.Split("\"Text\"").Length - 1, Is.EqualTo(DefaultGuardPhrases.All.Count));
    }
}
