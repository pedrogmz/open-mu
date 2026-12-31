// <copyright file="RuneWizardSkillHitsTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using System.Collections.Concurrent;
using System.Diagnostics;
using Moq;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.PlayerActions.Skills;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.GameLogic.Views.World;
using MUnique.OpenMU.Pathfinding;
using BasicModel = MUnique.OpenMU.Persistence.BasicModel;

/// <summary>
/// Tests how often and whom the skills of the rune wizard hit: the plasma ball, the magic arrows and
/// the area skills which hit their targets several times.
/// </summary>
[TestFixture]
internal class RuneWizardSkillHitsTest
{
    private const int MonsterHealth = 1_000_000;
    private const short MagicArrow = 283;
    private const short PlasmaBall = 284;
    private const short RunicSpear = 295;
    private static readonly Point PlayerPosition = new(100, 100);
    private static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Tests that the ball strikes the monster near its way until it's at the end, and nobody who's out of its range.
    /// </summary>
    [Test]
    public async Task PlasmaBallStrikesUntilTheEndOfItsWayAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var near = await AddMonsterAsync(player, 3, 0).ConfigureAwait(false);
        await AddMonsterAsync(player, -12, 0).ConfigureAwait(false);
        var shown = RecordShownTargets(player);
        var plugIn = new PlasmaBallSkillPlugIn
        {
            Configuration = new PlasmaBallSkillConfiguration { TravelDistance = 2, TilesPerSecond = 10, StrikeInterval = TimeSpan.FromMilliseconds(50) },
        };

        await plugIn.PerformAsync(player, await LearnAsync(player, PlasmaBall).ConfigureAwait(false), near.Position, 0).ConfigureAwait(false);
        await WaitUntilQuietAsync(shown).ConfigureAwait(false);

        Assert.That(shown, Has.Count.EqualTo(4));
        Assert.That(shown, Has.All.EqualTo(new[] { near }));
    }

    /// <summary>
    /// Tests that a strike hits not more than the configured number of targets, the nearest ones.
    /// </summary>
    [Test]
    public async Task PlasmaBallStrikesTheNearestTargetsAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var far = await AddMonsterAsync(player, 4, 0).ConfigureAwait(false);
        var near = await AddMonsterAsync(player, 2, 0).ConfigureAwait(false);
        var shown = RecordShownTargets(player);
        var plugIn = new PlasmaBallSkillPlugIn
        {
            Configuration = new PlasmaBallSkillConfiguration { TravelDistance = 0.5f, TilesPerSecond = 10, StrikeInterval = TimeSpan.FromMilliseconds(50), MaximumTargetsPerStrike = 1 },
        };

        await plugIn.PerformAsync(player, await LearnAsync(player, PlasmaBall).ConfigureAwait(false), far.Position, 0).ConfigureAwait(false);
        await WaitUntilQuietAsync(shown).ConfigureAwait(false);

        Assert.That(shown.Single(), Is.EqualTo(new[] { near }));
    }

    /// <summary>
    /// Tests that the next ball can't be cast before the cooldown ended.
    /// </summary>
    [Test]
    public async Task PlasmaBallHasCooldownAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var other = await CreatePlayerAsync().ConfigureAwait(false);
        var plugIn = new PlasmaBallSkillPlugIn();
        Assert.That(plugIn.CanPerform(player), Is.True);

        await plugIn.PerformAsync(player, await LearnAsync(player, PlasmaBall).ConfigureAwait(false), new Point(103, 100), 0).ConfigureAwait(false);

        Assert.That(plugIn.CanPerform(player), Is.False);
        Assert.That(plugIn.CanPerform(other), Is.True);
    }

    /// <summary>
    /// Tests that the direction from the rotation is the one to a point which is seen under that rotation.
    /// </summary>
    /// <param name="x">The x offset.</param>
    /// <param name="y">The y offset.</param>
    [TestCase(5, 0)]
    [TestCase(-5, 0)]
    [TestCase(0, 5)]
    [TestCase(0, -5)]
    [TestCase(4, 4)]
    public void PlasmaBallDirectionFollowsRotation(int x, int y)
    {
        var aimed = new Point((byte)(PlayerPosition.X + x), (byte)(PlayerPosition.Y + y));
        var rotation = AreaSkillTargetSelector.ConvertAngleToRotation((float)PlayerPosition.GetAngleDegreeTo(aimed));

        var fromRotation = PlasmaBallSkillPlugIn.GetDirection(PlayerPosition, PlayerPosition, rotation);
        var fromPoint = PlasmaBallSkillPlugIn.GetDirection(PlayerPosition, aimed, 0);

        Assert.That(System.Numerics.Vector2.Distance(fromRotation, fromPoint), Is.LessThan(0.05f));
    }

    /// <summary>
    /// Tests that each arrow is shown and hits as often as it should.
    /// </summary>
    /// <param name="plugInType">The type of the plugin.</param>
    /// <param name="arrows">The expected number of arrows.</param>
    /// <param name="hits">The expected number of hits.</param>
    [TestCase(typeof(MagicArrowSkillPlugIn), 3, 3)]
    [TestCase(typeof(MagicArrowStrengthenerSkillPlugIn), 3, 3)]
    [TestCase(typeof(MagicArrowMasterySkillPlugIn), 4, 8)]
    public async Task MagicArrowsHitTheTargetAsync(Type plugInType, int arrows, int hits)
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var target = await AddMonsterAsync(player, 3, 0).ConfigureAwait(false);
        var samePlace = await AddMonsterAsync(player, 3, 0).ConfigureAwait(false);
        var beside = await AddMonsterAsync(player, 4, 0).ConfigureAwait(false);
        var shown = RecordShownTargets(player);
        var hitTargets = RecordHits(player);
        var plugIn = (TargetedSkillDefaultPlugin)Activator.CreateInstance(plugInType)!;
        await LearnAsync(player, plugIn.Key).ConfigureAwait(false);

        await plugIn.PerformSkillAsync(player, target, (ushort)plugIn.Key).ConfigureAwait(false);
        await WaitUntilQuietAsync(hitTargets).ConfigureAwait(false);

        Assert.That(shown, Has.Count.EqualTo(arrows));
        Assert.That(shown, Has.All.EqualTo(new[] { target }));
        Assert.That(hitTargets.Count(hit => hit == target), Is.EqualTo(hits), "target");
        Assert.That(hitTargets.Count(hit => hit == samePlace), Is.EqualTo(hits), "at the same place");
        Assert.That(hitTargets, Has.No.Member(beside));
    }

    /// <summary>
    /// Tests that an area skill with a fixed number of hits per target hits only as many targets as it has hits for, each one equally often.
    /// </summary>
    [Test]
    public async Task AreaSkillHitsLimitedTargetsEquallyOftenAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        for (var i = 0; i < 5; i++)
        {
            await AddMonsterAsync(player, 1 + (i % 2), 0).ConfigureAwait(false);
        }

        var shown = RecordShownTargets(player);
        var hitTargets = RecordHits(player);
        var settings = new BasicModel.AreaSkillSettings
        {
            Id = Guid.NewGuid(),
            UseTargetAreaFilter = true,
            TargetAreaDiameter = 14,
            MinimumNumberOfHitsPerTarget = 2,
            MaximumNumberOfHitsPerTarget = 2,
            MaximumNumberOfHitsPerAttack = 6,
            DelayBetweenHits = TimeSpan.FromMilliseconds(20),
        };
        await LearnAsync(player, RunicSpear, SkillType.AreaSkillAutomaticHits, settings).ConfigureAwait(false);

        await new AreaSkillAttackAction().AttackAsync(player, ushort.MaxValue, (ushort)RunicSpear, player.Position, 0).ConfigureAwait(false);
        await WaitUntilQuietAsync(hitTargets).ConfigureAwait(false);

        Assert.That(shown.Single(), Has.Length.EqualTo(3));
        Assert.That(hitTargets.GroupBy(hit => hit).Select(group => group.Count()), Is.EqualTo(new[] { 2, 2, 2 }));
    }

    private static async ValueTask<Player> CreatePlayerAsync()
    {
        var player = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        player.Position = PlayerPosition;
        await player.PlayerState.TryAdvanceToAsync(PlayerState.EnteredWorld).ConfigureAwait(false);
        return player;
    }

    private static async ValueTask<SkillEntry> LearnAsync(Player player, short number, SkillType skillType = SkillType.DirectHit, BasicModel.AreaSkillSettings? settings = null)
    {
        var skill = new BasicModel.Skill { Id = Guid.NewGuid(), Number = number, SkillType = skillType, DamageType = DamageType.Physical, Target = SkillTarget.Explicit, Range = 8, AreaSkillSettings = settings };
        await player.SkillList!.AddLearnedSkillAsync(skill).ConfigureAwait(false);
        return player.SkillList.GetSkill((ushort)number)!;
    }

    private static async ValueTask<Monster> AddMonsterAsync(Player player, int x, int y)
    {
        var definition = new BasicModel.MonsterDefinition { Id = Guid.NewGuid(), ObjectKind = NpcObjectKind.Monster };
        definition.Attributes.Add(new BasicModel.MonsterAttribute { AttributeDefinition = Stats.MaximumHealth, Value = MonsterHealth });
        var map = player.CurrentMap!;
        var spawnArea = new MonsterSpawnArea
        {
            MonsterDefinition = definition,
            GameMap = map.Definition,
            X1 = (byte)(PlayerPosition.X + x),
            Y1 = (byte)(PlayerPosition.Y + y),
            X2 = (byte)(PlayerPosition.X + x),
            Y2 = (byte)(PlayerPosition.Y + y),
        };
        var monster = new Monster(spawnArea, definition, map, NullDropGenerator.Instance, new Mock<INpcIntelligence>().Object, player.GameContext.PlugInManager, player.GameContext.PathFinderPool);
        monster.Initialize();
        monster.Attributes[Stats.CurrentHealth] = MonsterHealth;
        await map.AddAsync(monster).ConfigureAwait(false);
        return monster;
    }

    private static ConcurrentQueue<IAttackable[]> RecordShownTargets(Player player)
    {
        var shown = new ConcurrentQueue<IAttackable[]>();
        Mock.Get(player.ViewPlugIns.GetPlugIn<IShowChainLightningPlugIn>()!)
            .Setup(p => p.ShowLightningChainAnimationAsync(player, It.IsAny<Skill>(), It.IsAny<IReadOnlyCollection<IAttackable>>()))
            .Callback((IAttacker _, Skill _, IReadOnlyCollection<IAttackable> targets) => shown.Enqueue(targets.ToArray()))
            .Returns(ValueTask.CompletedTask);
        return shown;
    }

    private static ConcurrentQueue<IAttackable> RecordHits(Player player)
    {
        var hits = new ConcurrentQueue<IAttackable>();
        Mock.Get(player.ViewPlugIns.GetPlugIn<IShowHitPlugIn>()!)
            .Setup(p => p.ShowHitAsync(It.IsAny<IAttackable>(), It.IsAny<HitInfo>()))
            .Callback((IAttackable target, HitInfo _) => hits.Enqueue(target))
            .Returns(ValueTask.CompletedTask);
        return hits;
    }

    /// <summary>
    /// Waits until something was recorded, and then until nothing more came for a while.
    /// </summary>
    private static async Task WaitUntilQuietAsync<T>(ConcurrentQueue<T> recorded)
    {
        const int quietMilliseconds = 700;
        var watch = Stopwatch.StartNew();
        var count = 0;
        var lastChange = TimeSpan.Zero;
        while (watch.Elapsed < LongestWait && (count == 0 || (watch.Elapsed - lastChange).TotalMilliseconds < quietMilliseconds))
        {
            if (recorded.Count != count)
            {
                count = recorded.Count;
                lastChange = watch.Elapsed;
            }

            await Task.Delay(10).ConfigureAwait(false);
        }
    }
}
