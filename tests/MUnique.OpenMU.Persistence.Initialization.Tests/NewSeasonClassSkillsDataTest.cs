// <copyright file="NewSeasonClassSkillsDataTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.PlugIns.CharacterCreated;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;
using MUnique.OpenMU.Persistence.InMemory;

/// <summary>
/// Tests the skills and skill books of the classes of later seasons (grow lancer, rune wizard and illusion knight).
/// </summary>
[TestFixture]
internal class NewSeasonClassSkillsDataTest
{
    private static readonly SkillNumber[] OwnSkills =
    [
        SkillNumber.Clash, SkillNumber.SpinStep, SkillNumber.MagicPin, SkillNumber.HarshStrike, SkillNumber.ShiningPeak, SkillNumber.Breche, SkillNumber.Oversting, SkillNumber.WildBreath,
        SkillNumber.MagicalShot, SkillNumber.MagicArrow, SkillNumber.PlasmaBall, SkillNumber.RunicSpear, SkillNumber.LightningStorm, SkillNumber.RunePhrase,
        SkillNumber.ChargeSlash, SkillNumber.WindGlaive, SkillNumber.BladeStorm,
    ];

    private static readonly (byte Group, short Number, SkillNumber Skill)[] SkillBooks =
    [
        (12, 271, SkillNumber.SpinStep), (12, 273, SkillNumber.MagicPin), (12, 274, SkillNumber.HarshStrike), (12, 275, SkillNumber.ShiningPeak),
        (12, 277, SkillNumber.Breche), (12, 95, SkillNumber.Oversting), (12, 98, SkillNumber.WildBreath),
        (15, 37, SkillNumber.MagicArrow), (15, 38, SkillNumber.PlasmaBall), (15, 39, SkillNumber.LightningStorm), (15, 70, SkillNumber.RunicSpear), (15, 71, SkillNumber.RunePhrase),
        (12, 89, SkillNumber.ChargeSlash), (12, 90, SkillNumber.WindGlaive), (12, 91, SkillNumber.BladeStorm),
    ];

    private static readonly CharacterClassNumber[] GrowLancers = [CharacterClassNumber.GrowLancer, CharacterClassNumber.MirageLancer, CharacterClassNumber.ShiningLancer];

    private static readonly CharacterClassNumber[] RuneWizards = [CharacterClassNumber.RuneWizard, CharacterClassNumber.RuneSpellMaster, CharacterClassNumber.GrandRuneMaster];

    private static readonly CharacterClassNumber[] IllusionKnights = [CharacterClassNumber.IllusionKnight, CharacterClassNumber.MirageKnight, CharacterClassNumber.IllusionMaster];

    /// <summary>
    /// Tests that a new database contains the skills and skill books of the classes of later seasons.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task NewDatabaseContainsSkillsOfNewSeasonClassesAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;

        AssertSkills(gameConfiguration);
    }

    /// <summary>
    /// Tests that the update adds the skills and skill books to an existing database, and that applying it twice changes nothing.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task UpdateAddsSkillsToExistingDatabaseAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        RemoveSkillsOfNewSeasonClasses(gameConfiguration);
        var skillCount = gameConfiguration.Skills.Count;
        var itemCount = gameConfiguration.Items.Count;

        var update = new AddNewSeasonClassSkillsUpdatePlugIn();
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        await update.ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);

        Assert.That(gameConfiguration.Skills, Has.Count.EqualTo(skillCount + OwnSkills.Length));
        Assert.That(gameConfiguration.Items, Has.Count.EqualTo(itemCount + SkillBooks.Length));
        AssertSkills(gameConfiguration);
    }

    /// <summary>
    /// Tests that the area skills of the rune wizard hit as in season 22, in a new database and after the update of an older one.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    /// <param name="diameter">The diameter around the aimed point, or 0 for a skill which hits around the caster.</param>
    /// <param name="hitsPerTarget">The hits per target.</param>
    /// <param name="hitsPerAttack">The hits per attack.</param>
    /// <returns>The task.</returns>
    [TestCase(SkillNumber.LightningStorm, 8, 3, 24)]
    [TestCase(SkillNumber.RunicSpear, 14, 2, 12)]
    [TestCase(SkillNumber.RunicSpearStrengthener, 14, 2, 12)]
    [TestCase(SkillNumber.RunePhrase, 0, 2, 12)]
    public async Task RuneWizardAreaSkillsHitAsInSeason22Async(SkillNumber skillNumber, float diameter, int hitsPerTarget, int hitsPerAttack)
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        var settings = gameConfiguration.Skills.Single(skill => skill.Number == (short)skillNumber).AreaSkillSettings!;
        AssertSettings();

        // The settings before the update.
        settings.UseTargetAreaFilter = true;
        settings.TargetAreaDiameter = 3;
        settings.DelayBetweenHits = TimeSpan.Zero;
        settings.MinimumNumberOfHitsPerTarget = 1;
        settings.MaximumNumberOfHitsPerTarget = 1;
        settings.MaximumNumberOfHitsPerAttack = 0;
        await new RuneWizardAreaSkillHitsUpdatePlugIn().ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        AssertSettings();

        // Changed by an administrator: the update leaves them.
        settings.TargetAreaDiameter = 5;
        await new RuneWizardAreaSkillHitsUpdatePlugIn().ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        Assert.That(settings.TargetAreaDiameter, Is.EqualTo(5));

        void AssertSettings()
        {
            Assert.That(settings.UseFrustumFilter, Is.False);
            Assert.That(settings.UseTargetAreaFilter, Is.EqualTo(diameter > 0));
            Assert.That(settings.TargetAreaDiameter, Is.EqualTo(diameter));
            Assert.That(settings.MinimumNumberOfHitsPerTarget, Is.EqualTo(hitsPerTarget));
            Assert.That(settings.MaximumNumberOfHitsPerTarget, Is.EqualTo(hitsPerTarget));
            Assert.That(settings.MaximumNumberOfHitsPerAttack, Is.EqualTo(hitsPerAttack));
        }
    }

    /// <summary>
    /// Tests that the area skills of the illusion knight hit as in season 22, in a new database and after the update of an older one.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    /// <param name="distance">The length of the triangle in front of the caster, or 0 for a skill which hits around the caster.</param>
    /// <param name="hitsPerAttack">The hits per attack, or 0 without a limit.</param>
    /// <returns>The task.</returns>
    [TestCase(SkillNumber.WindGlaive, 7, 0)]
    [TestCase(SkillNumber.WindGlaiveStrengthener, 7, 0)]
    [TestCase(SkillNumber.WindGlaiveMastery, 7, 0)]
    [TestCase(SkillNumber.BladeStorm, 0, 24)]
    public async Task IllusionKnightAreaSkillsHitAsInSeason22Async(SkillNumber skillNumber, float distance, int hitsPerAttack)
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        var settings = gameConfiguration.Skills.Single(skill => skill.Number == (short)skillNumber).AreaSkillSettings!;
        AssertSettings();

        // The settings before the update.
        var isTriangle = distance > 0;
        settings.FrustumStartWidth = isTriangle ? 1.5f : 0;
        settings.FrustumDistance = isTriangle ? 5 : 0;
        settings.UseTargetAreaFilter = !isTriangle;
        settings.TargetAreaDiameter = isTriangle ? 0 : 4;
        settings.DelayBetweenHits = TimeSpan.Zero;
        settings.MinimumNumberOfHitsPerTarget = 1;
        settings.MaximumNumberOfHitsPerTarget = 1;
        settings.MaximumNumberOfHitsPerAttack = 0;
        await new IllusionKnightSkillHitsUpdatePlugIn().ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        AssertSettings();

        // Changed by an administrator: the update leaves them.
        settings.MinimumNumberOfHitsPerTarget = 1;
        await new IllusionKnightSkillHitsUpdatePlugIn().ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        Assert.That(settings.MinimumNumberOfHitsPerTarget, Is.EqualTo(1));

        void AssertSettings()
        {
            Assert.That(settings.UseFrustumFilter, Is.EqualTo(distance > 0));
            Assert.That(settings.FrustumStartWidth, Is.Zero);
            Assert.That(settings.FrustumEndWidth, Is.EqualTo(distance > 0 ? 2 : 0));
            Assert.That(settings.FrustumDistance, Is.EqualTo(distance));
            Assert.That(settings.UseTargetAreaFilter, Is.False);
            Assert.That(settings.MinimumNumberOfHitsPerTarget, Is.EqualTo(3));
            Assert.That(settings.MaximumNumberOfHitsPerTarget, Is.EqualTo(3));
            Assert.That(settings.MaximumNumberOfHitsPerAttack, Is.EqualTo(hitsPerAttack));
        }
    }

    /// <summary>
    /// Tests that Charge Slash and its master skills hit twice, in a new database and after the update of an older one.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    /// <returns>The task.</returns>
    [TestCase(SkillNumber.ChargeSlash)]
    [TestCase(SkillNumber.ChargeSlashStrengthener)]
    [TestCase(SkillNumber.ChargeSlashMastery)]
    public async Task ChargeSlashHitsTwiceAsync(SkillNumber skillNumber)
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        var skill = gameConfiguration.Skills.Single(s => s.Number == (short)skillNumber);
        Assert.That(skill.NumberOfHitsPerAttack, Is.EqualTo(2));
        Assert.That(skill.MovesToTarget, Is.True);

        skill.NumberOfHitsPerAttack = 1;
        await new IllusionKnightSkillHitsUpdatePlugIn().ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        Assert.That(skill.NumberOfHitsPerAttack, Is.EqualTo(2));
    }

    /// <summary>
    /// Tests that the Illusion Avatar skills summon the copy of the player, in a new database and after the update of an older one.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task IllusionAvatarSummonsItsMonsterAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        var skill = gameConfiguration.Skills.Single(s => s.Number == (short)SkillNumber.IllusionAvatar);
        var masterSkill = gameConfiguration.Skills.Single(s => s.Number == (short)SkillNumber.IllusionAvatarStrengthener);
        AssertConfiguration();

        // The configuration before the update.
        gameConfiguration.Monsters.Remove(gameConfiguration.Monsters.Single(m => m.Number == IllusionAvatar.MonsterNumber));
        skill.SkillType = SkillType.DirectHit;
        masterSkill.SkillType = SkillType.DirectHit;
        masterSkill.MasterDefinition!.ValueFormula = SkillsInitializer.Formula883;
        await new IllusionAvatarUpdatePlugIn().ApplyUpdateAsync(context, gameConfiguration).ConfigureAwait(false);
        AssertConfiguration();

        void AssertConfiguration()
        {
            Assert.That(skill.SkillType, Is.EqualTo(SkillType.SummonMonster));
            Assert.That(masterSkill.SkillType, Is.EqualTo(SkillType.SummonMonster));
            Assert.That(masterSkill.MasterDefinition!.ValueFormula, Is.EqualTo("level / 10"));
            var monster = gameConfiguration.Monsters.Single(m => m.Number == IllusionAvatar.MonsterNumber);
            Assert.That(monster.AttackRange, Is.EqualTo(6));
            Assert.That(monster.AttackSkill?.Number, Is.EqualTo((short)SkillNumber.ChargeSlash));
        }
    }

    /// <summary>
    /// Tests that the classes of later seasons get their starting skills when they are created.
    /// </summary>
    /// <param name="classNumber">The number of the created class.</param>
    /// <param name="skillNumber">The expected starting skill.</param>
    /// <param name="plugInType">The type of the plugin which adds the skill.</param>
    /// <returns>The task.</returns>
    [TestCase(CharacterClassNumber.GrowLancer, SkillNumber.Clash, typeof(AddClashForGrowLancer))]
    [TestCase(CharacterClassNumber.RuneWizard, SkillNumber.Lance, typeof(AddLanceForRuneWizard))]
    [TestCase(CharacterClassNumber.RuneWizard, SkillNumber.MagicalShot, typeof(AddMagicalShotForRuneWizard))]
    [TestCase(CharacterClassNumber.IllusionKnight, SkillNumber.CrescentMoonSlash, typeof(AddCrescentMoonSlashForIllusionKnight))]
    public async Task CreatedCharacterGetsStartingSkillAsync(CharacterClassNumber classNumber, SkillNumber skillNumber, Type plugInType)
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;
        var account = context.CreateNew<Account>();
        var character = context.CreateNew<Character>();
        character.CharacterClass = gameConfiguration.CharacterClasses.Single(c => c.Number == (int)classNumber);
        var plugIn = (ICharacterCreatedPlugIn)Activator.CreateInstance(plugInType)!;

        plugIn.CharacterCreated(account, character, context, gameConfiguration, NullLogger.Instance);

        Assert.That(character.LearnedSkills.Select(entry => entry.Skill?.Number), Is.EquivalentTo(new short?[] { (short)skillNumber }));
    }

    /// <summary>
    /// Tests that the wrath buff of the grow lancer increases its physical damage by (strength + agility) / 3.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task WrathIncreasesGrowLancerPhysicalDamageAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;

        var growLancer = gameConfiguration.CharacterClasses.Single(c => c.Number == (int)CharacterClassNumber.GrowLancer);
        using var attributes = CreateAttributeSystem(gameConfiguration, CharacterClassNumber.GrowLancer);

        var expectedBonus = (attributes[Stats.TotalStrength] + attributes[Stats.TotalAgility]) / 3f;
        Assert.That(expectedBonus, Is.GreaterThan(0), "the class needs strength and agility");
        Assert.That(
            growLancer.AttributeCombinations.Any(relationship => relationship.TargetAttribute == Stats.TotalStrengthAndAgility),
            Is.True,
            "the class defines TotalStrengthAndAgility");
        Assert.That(attributes[Stats.TotalStrengthAndAgility], Is.EqualTo(attributes[Stats.TotalStrength] + attributes[Stats.TotalAgility]), "TotalStrengthAndAgility");

        var before = attributes[Stats.MinimumPhysBaseDmg];
        var beforeBaseDamageBonus = attributes[Stats.BaseDamageBonus];
        var wrath = gameConfiguration.MagicEffects.Single(effect => effect.Number == (short)MagicEffectNumber.Wrath);
        var baseDamageBonus = wrath.PowerUpDefinitions.Single(powerUp => powerUp.TargetAttribute == Stats.BaseDamageBonus);
        attributes.AddElement(attributes.CreateElement(baseDamageBonus), Stats.BaseDamageBonus);

        Assert.That(attributes[Stats.BaseDamageBonus] - beforeBaseDamageBonus, Is.EqualTo(expectedBonus).Within(0.01f), "BaseDamageBonus");
        Assert.That(attributes[Stats.MinimumPhysBaseDmg] - before, Is.EqualTo(expectedBonus).Within(0.01f), "MinimumPhysBaseDmg");
    }

    /// <summary>
    /// Tests that each buff of the classes of later seasons increases the attribute it's meant to increase.
    /// </summary>
    /// <returns>The task.</returns>
    [Test]
    public async Task BuffsOfNewSeasonClassesIncreaseTheirAttributesAsync()
    {
        var (context, gameConfiguration) = await CreateSeason6ConfigurationAsync().ConfigureAwait(false);
        using var _ = context;

        (CharacterClassNumber Class, MagicEffectNumber Effect, AttributeDefinition Target)[] cases =
        [
            (CharacterClassNumber.GrowLancer, MagicEffectNumber.Obsidian, Stats.SkillDamageBonus),
            (CharacterClassNumber.GrowLancer, MagicEffectNumber.Wrath, Stats.BaseDamageBonus),
            (CharacterClassNumber.RuneSpellMaster, MagicEffectNumber.Burst, Stats.SkillDamageBonus),
            (CharacterClassNumber.RuneSpellMaster, MagicEffectNumber.Haste, Stats.AttackSpeedAny),
            (CharacterClassNumber.IllusionKnight, MagicEffectNumber.IllusionBlade, Stats.AttackSpeedAny),
        ];

        foreach (var (classNumber, effectNumber, target) in cases)
        {
            using var attributes = CreateAttributeSystem(gameConfiguration, classNumber);
            var before = attributes[target];
            var effect = gameConfiguration.MagicEffects.Single(effect => effect.Number == (short)effectNumber);
            foreach (var powerUp in effect.PowerUpDefinitions)
            {
                attributes.AddElement(attributes.CreateElement(powerUp), powerUp.TargetAttribute!);
            }

            Assert.That(attributes[target], Is.GreaterThan(before), $"{effectNumber} on {classNumber}");
        }
    }

    private static AttributeSystem CreateAttributeSystem(GameConfiguration gameConfiguration, CharacterClassNumber classNumber)
    {
        var characterClass = gameConfiguration.CharacterClasses.Single(c => c.Number == (int)classNumber);
        var statAttributes = characterClass.StatAttributes
            .Select(definition => (IAttribute)new StatAttribute(definition.Attribute!, definition.BaseValue))
            .ToList();
        var baseAttributes = characterClass.BaseAttributeValues
            .Concat(gameConfiguration.GlobalBaseAttributeValues)
            .Cast<IAttribute>()
            .ToList();
        return new AttributeSystem(
            statAttributes,
            baseAttributes,
            characterClass.AttributeCombinations.Concat(gameConfiguration.GlobalAttributeCombinations));
    }

    private static void AssertSkills(GameConfiguration gameConfiguration)
    {
        Assert.Multiple(() =>
        {
            foreach (var skillNumber in OwnSkills)
            {
                var skill = gameConfiguration.Skills.SingleOrDefault(s => s.Number == (short)skillNumber);
                Assert.That(skill, Is.Not.Null, skillNumber.ToString());
                Assert.That(skill?.QualifiedCharacters.All(IsNewSeasonClass), Is.True, skillNumber.ToString());
            }

            foreach (var (group, number, skillNumber) in SkillBooks)
            {
                var book = gameConfiguration.Items.SingleOrDefault(item => item.Group == group && item.Number == number);
                Assert.That(book?.Skill?.Number, Is.EqualTo((short)skillNumber), $"{group}/{number}");
                Assert.That(book?.QualifiedCharacters, Is.EquivalentTo(book?.Skill?.QualifiedCharacters ?? []), $"{group}/{number}");
            }

            AssertSkillClasses(gameConfiguration, SkillNumber.SpinStep, GrowLancers);
            AssertSkillClasses(gameConfiguration, SkillNumber.Oversting, CharacterClassNumber.ShiningLancer);
            AssertSkillClasses(gameConfiguration, SkillNumber.RunicSpear, CharacterClassNumber.RuneSpellMaster, CharacterClassNumber.GrandRuneMaster);
            AssertSkillClasses(gameConfiguration, SkillNumber.BladeStorm, CharacterClassNumber.IllusionMaster);
            Assert.That(GetSkill(gameConfiguration, SkillNumber.PlasmaBall).AreaSkillSettings, Is.Not.Null);

            // Skills and scrolls of season 6 which the classes can use as well:
            AssertSkillContainsClasses(gameConfiguration, SkillNumber.Poison, RuneWizards);
            AssertSkillContainsClasses(gameConfiguration, SkillNumber.IceStorm, CharacterClassNumber.RuneSpellMaster, CharacterClassNumber.GrandRuneMaster);
            Assert.That(GetSkill(gameConfiguration, SkillNumber.IceStorm).QualifiedCharacters.Any(c => c.Number == (int)CharacterClassNumber.RuneWizard), Is.False);
            AssertSkillContainsClasses(gameConfiguration, SkillNumber.Lunge, GrowLancers);
            AssertSkillContainsClasses(gameConfiguration, SkillNumber.CrescentMoonSlash, IllusionKnights);
            AssertSkillContainsClasses(gameConfiguration, SkillNumber.Stun, [.. RuneWizards, .. IllusionKnights]);
            Assert.That(GetSkill(gameConfiguration, SkillNumber.Stun).QualifiedCharacters.Any(c => c.Number == (int)CharacterClassNumber.GrowLancer), Is.False);
            Assert.That(GetItem(gameConfiguration, 15, 0).QualifiedCharacters.Select(c => (CharacterClassNumber)c.Number), Is.SupersetOf(RuneWizards)); // Scroll of Poison
        });
    }

    private static void RemoveSkillsOfNewSeasonClasses(GameConfiguration gameConfiguration)
    {
        foreach (var (group, number, _) in SkillBooks)
        {
            gameConfiguration.Items.Remove(GetItem(gameConfiguration, group, number));
        }

        foreach (var skillNumber in OwnSkills)
        {
            gameConfiguration.Skills.Remove(GetSkill(gameConfiguration, skillNumber));
        }

        foreach (var skill in gameConfiguration.Skills)
        {
            foreach (var characterClass in skill.QualifiedCharacters.Where(IsNewSeasonClass).ToList())
            {
                skill.QualifiedCharacters.Remove(characterClass);
            }
        }

        foreach (var scroll in gameConfiguration.Items.Where(item => item.Group == 15))
        {
            foreach (var characterClass in scroll.QualifiedCharacters.Where(IsNewSeasonClass).ToList())
            {
                scroll.QualifiedCharacters.Remove(characterClass);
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

    private static ItemDefinition GetItem(GameConfiguration gameConfiguration, byte group, short number)
    {
        return gameConfiguration.Items.Single(item => item.Group == group && item.Number == number);
    }

    private static void AssertSkillClasses(GameConfiguration gameConfiguration, SkillNumber skillNumber, params CharacterClassNumber[] classes)
    {
        var skill = GetSkill(gameConfiguration, skillNumber);
        Assert.That(skill.QualifiedCharacters.Select(c => (CharacterClassNumber)c.Number), Is.EquivalentTo(classes), skillNumber.ToString());
    }

    private static void AssertSkillContainsClasses(GameConfiguration gameConfiguration, SkillNumber skillNumber, params CharacterClassNumber[] classes)
    {
        var skill = GetSkill(gameConfiguration, skillNumber);
        Assert.That(skill.QualifiedCharacters.Select(c => (CharacterClassNumber)c.Number), Is.SupersetOf(classes), skillNumber.ToString());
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
