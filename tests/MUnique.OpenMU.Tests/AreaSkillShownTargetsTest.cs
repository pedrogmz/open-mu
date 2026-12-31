// <copyright file="AreaSkillShownTargetsTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using Moq;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.PlayerActions.Skills;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.GameLogic.Views.World;
using MUnique.OpenMU.Pathfinding;
using BasicModel = MUnique.OpenMU.Persistence.BasicModel;

/// <summary>
/// Tests which area skills show their targets to the game client, by <see cref="IShowChainLightningPlugIn"/>.
/// </summary>
[TestFixture]
internal class AreaSkillShownTargetsTest
{
    private const short ChainLightning = 215;
    private const short SpinStep = 271;
    private const short Breche = 279;
    private const short Oversting = 293;
    private const short WildBreath = 294;
    private const short BrecheStrengthener = 547;
    private const short LightningStorm = 285;
    private const short RunicSpear = 295;
    private const short RunePhrase = 296;
    private const short RunicSpearStrengthener = 561;
    private const short ChargeSlash = 288;
    private const short WindGlaive = 289;
    private const short BladeStorm = 290;
    private const short ChargeSlashStrengthener = 574;
    private const short ChargeSlashMastery = 575;
    private const short WindGlaiveStrengthener = 576;
    private const short WindGlaiveMastery = 577;
    private const int MonsterHealth = 10_000_000;
    private static readonly Point PlayerPosition = new(100, 100);

    /// <summary>
    /// Tests that the skills with an effect at each target show all of their targets at once, the nearest ones first.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    [TestCase(Breche)]
    [TestCase(Oversting)]
    [TestCase(WildBreath)]
    [TestCase(BrecheStrengthener)]
    [TestCase(LightningStorm)]
    [TestCase(RunicSpear)]
    [TestCase(RunePhrase)]
    [TestCase(RunicSpearStrengthener)]
    [TestCase(WindGlaive)]
    [TestCase(BladeStorm)]
    [TestCase(WindGlaiveStrengthener)]
    [TestCase(WindGlaiveMastery)]
    public async Task ShowsAllTargetsOnceAsync(short skillNumber)
    {
        var (player, monsters) = await CreateFightAsync(3).ConfigureAwait(false);
        var farthest = monsters.MaxBy(player.GetDistanceTo)!;

        var shown = await CastAsync(player, skillNumber, SkillType.AreaSkillAutomaticHits, farthest).ConfigureAwait(false);

        Assert.That(shown, Has.Count.EqualTo(1));
        Assert.That(shown[0].SkillNumber, Is.EqualTo(skillNumber));
        Assert.That(shown[0].Targets, Is.EquivalentTo(monsters));
        Assert.That(shown[0].Targets[^1], Is.SameAs(farthest), "The farthest target comes last, although it's the aimed one.");
    }

    /// <summary>
    /// Tests that a skill which hits its target directly shows it, when it has an effect there.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    [TestCase(ChargeSlash)]
    [TestCase(ChargeSlashStrengthener)]
    [TestCase(ChargeSlashMastery)]
    public async Task ShowsTargetOfDirectHitAsync(short skillNumber)
    {
        var (player, monsters) = await CreateFightAsync(2).ConfigureAwait(false);
        var shown = await PrepareCastAsync(player, skillNumber, SkillType.DirectHit).ConfigureAwait(false);

        await new TargetedSkillDefaultPlugin().PerformSkillAsync(player, monsters[0], (ushort)skillNumber).ConfigureAwait(false);

        Assert.That(shown, Has.Count.EqualTo(1));
        Assert.That(shown[0].SkillNumber, Is.EqualTo(skillNumber));
        Assert.That(shown[0].Targets, Is.EqualTo(new[] { monsters[0] }));
    }

    /// <summary>
    /// Tests that no targets are shown when the skill hits nothing.
    /// </summary>
    [Test]
    public async Task ShowsNothingWithoutTargetsAsync()
    {
        var (player, _) = await CreateFightAsync(0).ConfigureAwait(false);

        var shown = await CastAsync(player, Breche, SkillType.AreaSkillAutomaticHits, null).ConfigureAwait(false);

        Assert.That(shown, Is.Empty);
    }

    /// <summary>
    /// Tests that only a limited number of targets is shown, although all of them get attacked.
    /// </summary>
    [Test]
    public async Task ShowsLimitedNumberOfTargetsAsync()
    {
        var (player, monsters) = await CreateFightAsync(40).ConfigureAwait(false);

        var shown = await CastAsync(player, Breche, SkillType.AreaSkillAutomaticHits, monsters[0]).ConfigureAwait(false);

        Assert.That(shown.Single().Targets, Has.Count.EqualTo(32));
    }

    /// <summary>
    /// Tests that another area skill doesn't show its targets.
    /// </summary>
    [Test]
    public async Task OtherSkillsDontShowTargetsAsync()
    {
        var (player, monsters) = await CreateFightAsync(3).ConfigureAwait(false);

        var shown = await CastAsync(player, SpinStep, SkillType.AreaSkillAutomaticHits, monsters[0]).ConfigureAwait(false);

        Assert.That(shown, Is.Empty);
    }

    /// <summary>
    /// Tests that chain lightning still shows its chain of three targets once, starting at the aimed one.
    /// </summary>
    [Test]
    public async Task ChainLightningShowsItsChainAsync()
    {
        var (player, monsters) = await CreateFightAsync(3).ConfigureAwait(false);
        player.GameContext.PlugInManager.RegisterPlugIn<IAreaSkillPlugIn, ChainLightningSkillPlugIn>();

        var shown = await CastAsync(player, ChainLightning, SkillType.AreaSkillExplicitTarget, monsters[0]).ConfigureAwait(false);

        Assert.That(shown, Has.Count.EqualTo(1));
        Assert.That(shown[0].SkillNumber, Is.EqualTo(ChainLightning));
        Assert.That(shown[0].Targets, Has.Count.EqualTo(3));
        Assert.That(shown[0].Targets[0], Is.SameAs(monsters[0]));
    }

    private static async ValueTask<(Player Player, List<Monster> Monsters)> CreateFightAsync(int monsterCount)
    {
        var player = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        player.Position = PlayerPosition;
        var monsters = new List<Monster>();
        for (var i = 0; i < monsterCount; i++)
        {
            var monster = CreateMonster(player, new Point((byte)(PlayerPosition.X + 1 + (i % 2)), PlayerPosition.Y));
            await player.CurrentMap!.AddAsync(monster).ConfigureAwait(false);
            monsters.Add(monster);
        }

        return (player, monsters);
    }

    private static Monster CreateMonster(Player player, Point position)
    {
        // An own id: definitions are equal by id, and the monster stats are cached per definition across tests.
        var definition = new BasicModel.MonsterDefinition { Id = Guid.NewGuid(), ObjectKind = NpcObjectKind.Monster };
        definition.Attributes.Add(new BasicModel.MonsterAttribute { AttributeDefinition = Stats.MaximumHealth, Value = MonsterHealth });
        var map = player.CurrentMap!;
        var spawnArea = new MonsterSpawnArea
        {
            MonsterDefinition = definition,
            GameMap = map.Definition,
            X1 = position.X,
            Y1 = position.Y,
            X2 = position.X,
            Y2 = position.Y,
            Quantity = 1,
        };
        var monster = new Monster(spawnArea, definition, map, NullDropGenerator.Instance, new Mock<INpcIntelligence>().Object, player.GameContext.PlugInManager, player.GameContext.PathFinderPool);
        monster.Initialize();
        monster.Attributes[Stats.CurrentHealth] = MonsterHealth;
        return monster;
    }

    /// <summary>
    /// Casts the skill and returns the targets which got shown to the player, per call.
    /// </summary>
    private static async ValueTask<List<(short SkillNumber, List<IAttackable> Targets)>> CastAsync(Player player, short skillNumber, SkillType skillType, IAttackable? target)
    {
        var shown = await PrepareCastAsync(player, skillNumber, skillType).ConfigureAwait(false);
        await new AreaSkillAttackAction().AttackAsync(player, target?.Id ?? ushort.MaxValue, (ushort)skillNumber, player.Position, 0).ConfigureAwait(false);
        return shown;
    }

    /// <summary>
    /// Gives the skill to the player and returns the list to which the shown targets will be added, per call.
    /// </summary>
    private static async ValueTask<List<(short SkillNumber, List<IAttackable> Targets)>> PrepareCastAsync(Player player, short skillNumber, SkillType skillType)
    {
        var shown = new List<(short SkillNumber, List<IAttackable> Targets)>();
        Mock.Get(player.ViewPlugIns.GetPlugIn<IShowChainLightningPlugIn>()!)
            .Setup(p => p.ShowLightningChainAnimationAsync(player, It.IsAny<Skill>(), It.IsAny<IReadOnlyCollection<IAttackable>>()))
            .Callback((IAttacker _, Skill skill, IReadOnlyCollection<IAttackable> targets) => shown.Add((skill.Number, targets.ToList())))
            .Returns(ValueTask.CompletedTask);

        var skill = new BasicModel.Skill { Id = Guid.NewGuid(), Number = skillNumber, SkillType = skillType, DamageType = DamageType.Physical, Range = 5, Target = SkillTarget.Explicit };
        await player.SkillList!.AddLearnedSkillAsync(skill).ConfigureAwait(false);
        await player.PlayerState.TryAdvanceToAsync(PlayerState.EnteredWorld).ConfigureAwait(false);
        return shown;
    }
}
