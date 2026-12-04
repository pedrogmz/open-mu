// <copyright file="NewSeasonClassMasterTreesDataTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Quests;
using MUnique.OpenMU.GameServer.RemoteView;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;
using MUnique.OpenMU.Persistence.InMemory;

/// <summary>
/// Tests the buff skills and master skill trees of the classes of later seasons (grow lancer, rune wizard and illusion knight).
/// </summary>
[TestFixture]
internal class NewSeasonClassMasterTreesDataTest
{
    private const short SebinaThePriestess = 235;
    private const short Marlon = 229;

    private static readonly (SkillNumber Skill, MagicEffectNumber Effect)[] BuffSkills =
    [
        (SkillNumber.Obsidian, MagicEffectNumber.Obsidian),
        (SkillNumber.Wrath, MagicEffectNumber.Wrath),
        (SkillNumber.Burst, MagicEffectNumber.Burst),
        (SkillNumber.Haste, MagicEffectNumber.Haste),
        (SkillNumber.IllusionBlade, MagicEffectNumber.IllusionBlade),
    ];

    private static readonly (byte Group, short Number, SkillNumber Skill)[] SkillBooks =
    [
        (12, 272, SkillNumber.Obsidian), (12, 276, SkillNumber.Wrath), (12, 87, SkillNumber.IllusionBlade), (12, 88, SkillNumber.IllusionAvatar),
    ];

    private static readonly (SkillNumber Skill, CharacterClassNumber Class)[] OwnMasterSkills =
    [
        (SkillNumber.SpinStepStrengthener, CharacterClassNumber.ShiningLancer),
        (SkillNumber.HarshStrikeStrengthener, CharacterClassNumber.ShiningLancer),
        (SkillNumber.WeaponMasteryShiningLancer, CharacterClassNumber.ShiningLancer),
        (SkillNumber.SpinStepMastery, CharacterClassNumber.ShiningLancer),
        (SkillNumber.HarshStrikeMastery, CharacterClassNumber.ShiningLancer),
        (SkillNumber.ObsidianStrengthener, CharacterClassNumber.ShiningLancer),
        (SkillNumber.MagicPinStrengthener, CharacterClassNumber.ShiningLancer),
        (SkillNumber.BrecheStrengthener, CharacterClassNumber.ShiningLancer),
        (SkillNumber.SpearStrengthenerShiningLancer, CharacterClassNumber.ShiningLancer),
        (SkillNumber.ShieldStrengthenerShiningLancer, CharacterClassNumber.ShiningLancer),
        (SkillNumber.SpearMasteryShiningLancer, CharacterClassNumber.ShiningLancer),
        (SkillNumber.ShieldMasteryShiningLancer, CharacterClassNumber.ShiningLancer),
        (SkillNumber.WrathStrengthener, CharacterClassNumber.ShiningLancer),
        (SkillNumber.RunicSpearStrengthener, CharacterClassNumber.GrandRuneMaster),
        (SkillNumber.MagicArrowStrengthener, CharacterClassNumber.GrandRuneMaster),
        (SkillNumber.MagicArrowMastery, CharacterClassNumber.GrandRuneMaster),
        (SkillNumber.BurstStrengthener, CharacterClassNumber.GrandRuneMaster),
        (SkillNumber.HasteStrengthener, CharacterClassNumber.GrandRuneMaster),
        (SkillNumber.MagicMasteryGrandRuneMaster, CharacterClassNumber.GrandRuneMaster),
        (SkillNumber.BurstMastery, CharacterClassNumber.GrandRuneMaster),
        (SkillNumber.HasteMastery, CharacterClassNumber.GrandRuneMaster),
        (SkillNumber.ChargeSlashStrengthener, CharacterClassNumber.IllusionMaster),
        (SkillNumber.ChargeSlashMastery, CharacterClassNumber.IllusionMaster),
        (SkillNumber.WindGlaiveStrengthener, CharacterClassNumber.IllusionMaster),
        (SkillNumber.WindGlaiveMastery, CharacterClassNumber.IllusionMaster),
        (SkillNumber.IllusionBladeStrengthener, CharacterClassNumber.IllusionMaster),
        (SkillNumber.IllusionBladeMastery, CharacterClassNumber.IllusionMaster),
        (SkillNumber.IllusionAvatarStrengthener, CharacterClassNumber.IllusionMaster),
        (SkillNumber.BladeStrengthener, CharacterClassNumber.IllusionMaster),
        (SkillNumber.BladeMastery, CharacterClassNumber.IllusionMaster),
    ];

    private static readonly CharacterClassNumber[] ThirdClasses = [CharacterClassNumber.ShiningLancer, CharacterClassNumber.GrandRuneMaster, CharacterClassNumber.IllusionMaster];

    /// <summary>
    /// Tests that a new database contains the buff skills and master skill trees of the classes of later seasons.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task NewDatabaseContainsMasterTreesOfNewSeasonClassesAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;

        AssertMasterTrees(gameConfiguration);
    }

    /// <summary>
    /// Tests that the update adds the buff skills and master skill trees to an existing database, and that applying it twice changes nothing.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task UpdateAddsMasterTreesToExistingDatabaseAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        RemoveMasterTreesOfNewSeasonClasses(gameConfiguration);
        var skillCount = gameConfiguration.Skills.Count;
        var itemCount = gameConfiguration.Items.Count;
        var effectCount = gameConfiguration.MagicEffects.Count;

        var update = new AddNewSeasonClassMasterTreesUpdatePlugIn();
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);

        Assert.That(gameConfiguration.Skills, Has.Count.EqualTo(skillCount + OwnMasterSkills.Length + BuffSkills.Length + 1)); // + Illusion Avatar
        Assert.That(gameConfiguration.Items, Has.Count.EqualTo(itemCount + SkillBooks.Length));
        Assert.That(gameConfiguration.MagicEffects, Has.Count.EqualTo(effectCount + BuffSkills.Length));
        AssertMasterTrees(gameConfiguration);
    }

    private static void AssertMasterTrees(GameConfiguration gameConfiguration)
    {
        Assert.Multiple(() =>
        {
            foreach (var (skillNumber, effectNumber) in BuffSkills)
            {
                Assert.That(GetSkill(gameConfiguration, skillNumber).MagicEffectDef?.Number, Is.EqualTo((short)effectNumber), skillNumber.ToString());
            }

            foreach (var (group, number, skillNumber) in SkillBooks)
            {
                var book = gameConfiguration.Items.SingleOrDefault(item => item.Group == group && item.Number == number);
                Assert.That(book?.Skill?.Number, Is.EqualTo((short)skillNumber), $"{group}/{number}");
                Assert.That(book?.QualifiedCharacters, Is.EquivalentTo(book?.Skill?.QualifiedCharacters ?? []), $"{group}/{number}");
            }

            foreach (var (skillNumber, characterClass) in OwnMasterSkills)
            {
                var skill = GetSkill(gameConfiguration, skillNumber);
                Assert.That(skill.QualifiedCharacters.Select(c => (CharacterClassNumber)c.Number), Is.EquivalentTo(new[] { characterClass }), skillNumber.ToString());
                Assert.That(skill.MasterDefinition?.Root, Is.Not.Null, skillNumber.ToString());
                Assert.That(skill.MasterDefinition?.Rank, Is.InRange(1, 5), skillNumber.ToString());
                Assert.That(skill.Name.ValueInNeutralLanguage, Is.Not.Empty, skillNumber.ToString());

                if (skill.MasterDefinition?.ReplacedSkill?.MagicEffectDef is { } effect && skill.MasterDefinition.TargetAttribute is { } targetAttribute)
                {
                    Assert.That(effect.PowerUpDefinitions.Select(p => p.TargetAttribute), Does.Contain(targetAttribute), skillNumber.ToString());
                }
            }

            foreach (var (skillNumber, _) in SkillsInitializer.SharedNewSeasonClassMasterSkills)
            {
                Assert.That(GetSkill(gameConfiguration, skillNumber).QualifiedCharacters.Any(IsNewSeasonClass), Is.True, skillNumber.ToString());
            }

            foreach (var characterClass in ThirdClasses)
            {
                AssertRanksAreReachable(gameConfiguration, characterClass);
            }

            AssertSkillReward(GetQuest(gameConfiguration, SebinaThePriestess, 1, CharacterClassNumber.RuneWizard), SkillNumber.Burst);
            AssertSkillReward(GetQuest(gameConfiguration, Marlon, 2, CharacterClassNumber.RuneSpellMaster), SkillNumber.Haste);
        });
    }

    /// <summary>
    /// A master skill of rank r can only be learned when a master skill of rank r - 1 of the same root has been learned.
    /// So, every rank up to the highest rank of a root needs a master skill of the class.
    /// </summary>
    private static void AssertRanksAreReachable(GameConfiguration gameConfiguration, CharacterClassNumber characterClass)
    {
        var masterSkills = gameConfiguration.Skills
            .Where(skill => skill.MasterDefinition?.Root is not null && skill.QualifiedCharacters.Any(c => c.Number == (int)characterClass))
            .ToList();
        Assert.That(masterSkills.Select(skill => skill.MasterDefinition!.Root).Distinct().Count(), Is.EqualTo(3), characterClass.ToString());

        // The client finds the node of a master skill by its index. The indexes of the own master skills are on their rank;
        // the shared nodes have the indexes of season 6.
        var characterClassDefinition = gameConfiguration.CharacterClasses.Single(c => c.Number == (int)characterClass);
        var indexes = masterSkills.ToDictionary(skill => skill, skill => skill.GetMasterSkillIndex(characterClassDefinition));
        Assert.That(indexes.Values, Is.All.GreaterThan(0), characterClass.ToString());
        Assert.That(indexes.Values, Is.Unique, characterClass.ToString());
        foreach (var (skill, index) in indexes.Where(entry => OwnMasterSkills.Any(own => (short)own.Skill == entry.Key.Number)))
        {
            Assert.That(((index - 1) % 36 / 4) + 1, Is.EqualTo(skill.MasterDefinition!.Rank), $"{characterClass}: index of {skill.Number}");
        }

        foreach (var root in masterSkills.GroupBy(skill => skill.MasterDefinition!.Root!))
        {
            var ranks = root.Select(skill => (int)skill.MasterDefinition!.Rank).ToHashSet();
            Assert.That(ranks, Is.EquivalentTo(Enumerable.Range(1, 5)), $"{characterClass}, root {root.Key.Name.ValueInNeutralLanguage}");

            foreach (var skill in root)
            {
                foreach (var requiredSkill in skill.MasterDefinition!.RequiredMasterSkills)
                {
                    Assert.That(requiredSkill.QualifiedCharacters.Any(c => c.Number == (int)characterClass), Is.True, $"{characterClass}: {skill.Number} requires {requiredSkill.Number}");
                }
            }
        }
    }

    private static void AssertSkillReward(QuestDefinition quest, SkillNumber skillNumber)
    {
        Assert.That(quest.Rewards.Where(r => r.RewardType == QuestRewardType.Skill).Select(r => r.SkillReward?.Number), Is.EquivalentTo(new short?[] { (short)skillNumber }), quest.Name.ValueInNeutralLanguage);
    }

    private static void RemoveMasterTreesOfNewSeasonClasses(GameConfiguration gameConfiguration)
    {
        foreach (var (group, number, _) in SkillBooks)
        {
            gameConfiguration.Items.Remove(gameConfiguration.Items.Single(item => item.Group == group && item.Number == number));
        }

        foreach (var quest in gameConfiguration.Monsters.SelectMany(m => m.Quests))
        {
            foreach (var reward in quest.Rewards.Where(r => r.SkillReward is { } skill && BuffSkills.Any(b => (short)b.Skill == skill.Number)).ToList())
            {
                quest.Rewards.Remove(reward);
            }
        }

        foreach (var skillNumber in OwnMasterSkills.Select(s => s.Skill).Concat(BuffSkills.Select(b => b.Skill)).Append(SkillNumber.IllusionAvatar))
        {
            gameConfiguration.Skills.Remove(GetSkill(gameConfiguration, skillNumber));
        }

        foreach (var (_, effectNumber) in BuffSkills)
        {
            gameConfiguration.MagicEffects.Remove(gameConfiguration.MagicEffects.Single(e => e.Number == (short)effectNumber));
        }

        foreach (var skill in gameConfiguration.Skills.Where(skill => skill.MasterDefinition is not null))
        {
            foreach (var characterClass in skill.QualifiedCharacters.Where(IsNewSeasonClass).ToList())
            {
                skill.QualifiedCharacters.Remove(characterClass);
            }
        }
    }

    private static bool IsNewSeasonClass(CharacterClass characterClass)
    {
        return characterClass.Number >= (int)CharacterClassNumber.GrowLancer;
    }

    private static Skill GetSkill(GameConfiguration gameConfiguration, SkillNumber skillNumber)
    {
        return gameConfiguration.Skills.Single(skill => skill.Number == (short)skillNumber);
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
