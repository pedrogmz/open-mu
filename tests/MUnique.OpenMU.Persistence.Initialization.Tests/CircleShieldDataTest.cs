// <copyright file="CircleShieldDataTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Quests;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.Persistence.InMemory;

/// <summary>
/// Tests the 'Circle Shield' buff skill of the grow lancer.
/// </summary>
[TestFixture]
internal class CircleShieldDataTest
{
    private const short Marlon = 229;

    /// <summary>
    /// Tests that a new database contains the skill, its effect and the quest reward.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task NewDatabaseContainsCircleShieldAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;

        AssertCircleShield(gameConfiguration);
    }

    /// <summary>
    /// Tests that the update adds the skill, its effect and the quest reward to an existing database,
    /// and that applying it a second time changes nothing.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task UpdateAddsCircleShieldToExistingDatabaseAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        var skill = gameConfiguration.Skills.Single(s => s.Number == (short)SkillNumber.CircleShield);
        GetHeroStatusQuest(gameConfiguration).Rewards.Remove(GetHeroStatusQuest(gameConfiguration).Rewards.Single(r => r.SkillReward == skill));
        gameConfiguration.Skills.Remove(skill);
        gameConfiguration.MagicEffects.Remove(gameConfiguration.MagicEffects.Single(e => e.Number == (short)MagicEffectNumber.CircleShield));
        var skillCount = gameConfiguration.Skills.Count;
        var effectCount = gameConfiguration.MagicEffects.Count;

        var update = new AddCircleShieldUpdatePlugIn();
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);

        Assert.That(gameConfiguration.Skills, Has.Count.EqualTo(skillCount + 1));
        Assert.That(gameConfiguration.MagicEffects, Has.Count.EqualTo(effectCount + 1));
        AssertCircleShield(gameConfiguration);
    }

    private static void AssertCircleShield(GameConfiguration gameConfiguration)
    {
        var skill = gameConfiguration.Skills.Single(s => s.Number == (short)SkillNumber.CircleShield);
        var growLancers = gameConfiguration.DetermineCharacterClasses(CharacterClasses.AllGrowLancers, ignoreMissing: false);
        Assert.Multiple(() =>
        {
            Assert.That(skill.SkillType, Is.EqualTo(SkillType.Buff));
            Assert.That(skill.QualifiedCharacters, Is.EquivalentTo(growLancers));
            Assert.That(skill.Requirements.Single(r => r.Attribute == Stats.Level).MinimumValue, Is.EqualTo(220));
            Assert.That(skill.ConsumeRequirements.Single(r => r.Attribute == Stats.CurrentMana).MinimumValue, Is.EqualTo(100));
            Assert.That(skill.ConsumeRequirements.Single(r => r.Attribute == Stats.CurrentAbility).MinimumValue, Is.EqualTo(50));
            Assert.That(skill.MagicEffectDef?.Number, Is.EqualTo((short)MagicEffectNumber.CircleShield));
            Assert.That(skill.MagicEffectDef?.PowerUpDefinitions, Is.Empty);
            Assert.That(skill.MagicEffectDef?.Duration?.ConstantValue.Value, Is.EqualTo(30));
            Assert.That(gameConfiguration.MagicEffects.Count(e => e.Number == (short)MagicEffectNumber.CircleShield), Is.EqualTo(1));
            Assert.That(GetHeroStatusQuest(gameConfiguration).Rewards.Count(r => r.RewardType == QuestRewardType.Skill && r.SkillReward == skill), Is.EqualTo(1));
        });
    }

    private static QuestDefinition GetHeroStatusQuest(GameConfiguration gameConfiguration)
    {
        return gameConfiguration.Monsters.Single(m => m.Number == Marlon).Quests
            .Single(q => q.Number == 2 && q.QualifiedCharacter?.Number == (int)CharacterClassNumber.MirageLancer);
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
