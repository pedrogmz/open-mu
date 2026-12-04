// <copyright file="NewSeasonClassQuestsDataTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Quests;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.Persistence.InMemory;

/// <summary>
/// Tests the class evolution quests of the classes of later seasons (grow lancer, rune wizard and illusion knight).
/// </summary>
[TestFixture]
internal class NewSeasonClassQuestsDataTest
{
    private const short SebinaThePriestess = 235;
    private const short Marlon = 229;
    private const byte ScrollOfEmperor = 23;
    private const byte BrokenSword = 24;
    private const byte SoulShardOfWizard = 26;

    private static readonly CharacterClassNumber[] FirstClasses = [CharacterClassNumber.GrowLancer, CharacterClassNumber.RuneWizard, CharacterClassNumber.IllusionKnight];

    private static readonly CharacterClassNumber[] SecondClasses = [CharacterClassNumber.MirageLancer, CharacterClassNumber.RuneSpellMaster, CharacterClassNumber.MirageKnight];

    /// <summary>
    /// Tests that a new database contains the class evolution quests of the classes of later seasons.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task NewDatabaseContainsQuestsOfNewSeasonClassesAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;

        AssertQuests(gameConfiguration);
    }

    /// <summary>
    /// Tests that the update adds the quests to an existing database, and that applying it twice changes nothing.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task UpdateAddsQuestsToExistingDatabaseAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        RemoveQuestsOfNewSeasonClasses(gameConfiguration);
        var dropItemGroupCount = gameConfiguration.DropItemGroups.Count;

        var update = new AddNewSeasonClassQuestsUpdatePlugIn();
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);

        // Each quest has one item requirement with its own drop item group.
        Assert.That(gameConfiguration.DropItemGroups, Has.Count.EqualTo(dropItemGroupCount + FirstClasses.Length * 2 + SecondClasses.Length));
        AssertQuests(gameConfiguration);
    }

    private static void AssertQuests(GameConfiguration gameConfiguration)
    {
        Assert.Multiple(() =>
        {
            foreach (var characterClass in FirstClasses)
            {
                var scrollOfEmperor = GetQuest(gameConfiguration, SebinaThePriestess, 0, characterClass);
                Assert.That(scrollOfEmperor.MinimumCharacterLevel, Is.EqualTo(150), characterClass.ToString());
                Assert.That(scrollOfEmperor.RequiredItems.Single().Item?.Number, Is.EqualTo(ScrollOfEmperor), characterClass.ToString());
                Assert.That(scrollOfEmperor.Name.ValueInNeutralLanguage, Does.Contain("Scroll of Emperor"), characterClass.ToString());

                var treasuresOfMu = GetQuest(gameConfiguration, SebinaThePriestess, 1, characterClass);
                var expectedItem = characterClass == CharacterClassNumber.RuneWizard ? SoulShardOfWizard : BrokenSword;
                Assert.That(treasuresOfMu.RequiredItems.Single().Item?.Number, Is.EqualTo(expectedItem), characterClass.ToString());
                Assert.That(treasuresOfMu.Rewards.Select(r => r.RewardType), Does.Contain(QuestRewardType.CharacterEvolutionFirstToSecond), characterClass.ToString());
                Assert.That(treasuresOfMu.RequiredItems.Single().DropItemGroup?.Description.SourceKey, Does.StartWith("DropGroupDescriptions/"), characterClass.ToString());
            }

            foreach (var characterClass in SecondClasses)
            {
                var heroStatus = GetQuest(gameConfiguration, Marlon, 2, characterClass);
                Assert.That(heroStatus.MinimumCharacterLevel, Is.EqualTo(220), characterClass.ToString());
                Assert.That(heroStatus.RequiredItems.Single().Item?.Number, Is.EqualTo(ScrollOfEmperor), characterClass.ToString());
                Assert.That(heroStatus.Name.ValueInNeutralLanguage, Does.Contain("Hero Status"), characterClass.ToString());
            }

            // The first classes evolve into the second classes, which do the hero status quest.
            foreach (var (first, second) in FirstClasses.Zip(SecondClasses))
            {
                Assert.That(gameConfiguration.CharacterClasses.Single(c => c.Number == (int)first).NextGenerationClass?.Number, Is.EqualTo((int)second));
            }
        });
    }

    private static void RemoveQuestsOfNewSeasonClasses(GameConfiguration gameConfiguration)
    {
        foreach (var npc in gameConfiguration.Monsters.Where(m => m.Number is SebinaThePriestess or Marlon))
        {
            foreach (var quest in npc.Quests.Where(q => q.QualifiedCharacter is { } c && IsNewSeasonClass(c)).ToList())
            {
                npc.Quests.Remove(quest);
                foreach (var requirement in quest.RequiredItems)
                {
                    gameConfiguration.DropItemGroups.Remove(requirement.DropItemGroup!);
                }
            }
        }
    }

    private static bool IsNewSeasonClass(CharacterClass characterClass)
    {
        return characterClass.Number >= (int)CharacterClassNumber.GrowLancer;
    }

    private static QuestDefinition GetQuest(GameConfiguration gameConfiguration, short npcNumber, short questNumber, CharacterClassNumber characterClass)
    {
        var npc = gameConfiguration.Monsters.Single(m => m.Number == npcNumber);
        return npc.Quests.Single(q => q.Number == questNumber && q.QualifiedCharacter?.Number == (int)characterClass);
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
