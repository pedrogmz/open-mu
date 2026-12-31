// <copyright file="IllusionKnightSkillHitsTest.cs" company="MUnique">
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
/// Tests how often and whom the skills of the illusion knight hit.
/// </summary>
[TestFixture]
internal class IllusionKnightSkillHitsTest
{
    private const int MonsterHealth = 1_000_000;
    private const short WindGlaive = 289;
    private const short BladeStorm = 290;
    private static readonly Point PlayerPosition = new(100, 100);
    private static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Tests the shape of the fan of Charge Slash: it covers the surroundings of the target and what's behind it, but not the way to it.
    /// </summary>
    /// <param name="startX">The x offset of the start of the rush from the target.</param>
    /// <param name="startY">The y offset of the start of the rush from the target.</param>
    /// <param name="x">The x offset of the point from the target.</param>
    /// <param name="y">The y offset of the point from the target.</param>
    /// <param name="expected">If set to <c>true</c>, the point should be within the fan.</param>
    [TestCase(-4, 0, 0, 0, true)]
    [TestCase(-4, 0, 1, 0, true)]
    [TestCase(-4, 0, 3, 0, true)]
    [TestCase(-4, 0, 3, 1, true)]
    [TestCase(-4, 0, 1, 2, true)]
    [TestCase(-4, 0, 4, 0, false)]
    [TestCase(-4, 0, 1, 3, false)]
    [TestCase(-4, 0, -3, 0, false)]
    [TestCase(0, 4, 0, -3, true)]
    [TestCase(0, 4, 0, 3, false)]
    [TestCase(-4, -4, 2, 0, true)]
    [TestCase(-4, -4, 0, 3, true)]
    [TestCase(-4, -4, 3, 3, false)]
    [TestCase(-4, -4, -3, -3, false)]
    [TestCase(0, 0, 1, 1, true)]
    [TestCase(0, 0, 2, 0, false)]
    public void ChargeSlashFan(int startX, int startY, int x, int y, bool expected)
    {
        var start = new Point((byte)(PlayerPosition.X + startX), (byte)(PlayerPosition.Y + startY));
        var point = new Point((byte)(PlayerPosition.X + x), (byte)(PlayerPosition.Y + y));

        Assert.That(ChargeSlashSkillPlugIn.IsWithinFan(start, PlayerPosition, point), Is.EqualTo(expected));
    }

    /// <summary>
    /// Tests that Charge Slash and its master skills hit the target and the ones around it twice.
    /// The player stays at the start here, as moving to the target needs a weapon; <see cref="SkillBehaviourGoldenTest"/> covers it.
    /// </summary>
    /// <param name="plugInType">The type of the plugin.</param>
    /// <param name="key">The expected number of the skill.</param>
    [TestCase(typeof(ChargeSlashSkillPlugIn), 288)]
    [TestCase(typeof(ChargeSlashStrengthenerSkillPlugIn), 574)]
    [TestCase(typeof(ChargeSlashMasterySkillPlugIn), 575)]
    public async Task ChargeSlashHitsTwiceWithinItsFanAsync(Type plugInType, short key)
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var target = await AddMonsterAsync(player, 5, 0).ConfigureAwait(false);
        var behind = await AddMonsterAsync(player, 7, 0).ConfigureAwait(false);
        var beforeTheRush = await AddMonsterAsync(player, 1, 0).ConfigureAwait(false);
        var hitTargets = RecordHits(player);
        var plugIn = (TargetedSkillDefaultPlugin)Activator.CreateInstance(plugInType)!;
        Assert.That(plugIn.Key, Is.EqualTo(key));
        await LearnAsync(player, key, SkillType.DirectHit, 6).ConfigureAwait(false);

        await plugIn.PerformSkillAsync(player, target, (ushort)key).ConfigureAwait(false);

        Assert.That(hitTargets.Count(hit => hit == target), Is.EqualTo(2), "target");
        Assert.That(hitTargets.Count(hit => hit == behind), Is.EqualTo(2), "behind the target");
        Assert.That(hitTargets, Has.No.Member(beforeTheRush));
    }

    /// <summary>
    /// Tests that Charge Slash hits not more than eight targets, and always the aimed one.
    /// </summary>
    [Test]
    public async Task ChargeSlashHitsEightTargetsAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        for (var i = 0; i < 11; i++)
        {
            await AddMonsterAsync(player, 4, 0).ConfigureAwait(false);
        }

        var target = await AddMonsterAsync(player, 4, 0).ConfigureAwait(false);
        var hitTargets = RecordHits(player);
        var plugIn = new ChargeSlashSkillPlugIn();
        await LearnAsync(player, plugIn.Key, SkillType.DirectHit, 6).ConfigureAwait(false);

        await plugIn.PerformSkillAsync(player, target, (ushort)plugIn.Key).ConfigureAwait(false);

        Assert.That(hitTargets.Distinct().Count(), Is.EqualTo(8));
        Assert.That(hitTargets, Has.Count.EqualTo(16));
        Assert.That(hitTargets, Has.Member(target));
    }

    /// <summary>
    /// Tests that Wind Glaive hits all targets within its triangle three times, also farther away than the range of the skill.
    /// </summary>
    [Test]
    public async Task WindGlaiveHitsThreeTimesWithinItsTriangleAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var target = await AddMonsterAsync(player, 2, 0).ConfigureAwait(false);
        var far = await AddMonsterAsync(player, 6, 1).ConfigureAwait(false);
        var beside = await AddMonsterAsync(player, 2, 2).ConfigureAwait(false);
        var behind = await AddMonsterAsync(player, -2, 0).ConfigureAwait(false);
        var hitTargets = RecordHits(player);
        await LearnAsync(player, WindGlaive, SkillType.AreaSkillAutomaticHits, 5, CreateAreaSettings(0, 2, 7, 0)).ConfigureAwait(false);

        await new AreaSkillAttackAction().AttackAsync(player, target.Id, (ushort)WindGlaive, target.Position, 0).ConfigureAwait(false);
        await WaitUntilQuietAsync(hitTargets).ConfigureAwait(false);

        Assert.That(hitTargets.Count(hit => hit == target), Is.EqualTo(3), "target");
        Assert.That(hitTargets.Count(hit => hit == far), Is.EqualTo(3), "far");
        Assert.That(hitTargets, Has.No.Member(beside));
        Assert.That(hitTargets, Has.No.Member(behind));
    }

    /// <summary>
    /// Tests that Blade Storm hits eight targets three times around the caster, not around the aimed point.
    /// </summary>
    [Test]
    public async Task BladeStormHitsAroundTheCasterAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        for (var i = 0; i < 10; i++)
        {
            await AddMonsterAsync(player, i % 2 == 0 ? -6 : 6, 0).ConfigureAwait(false);
        }

        var outside = await AddMonsterAsync(player, 8, 0).ConfigureAwait(false);
        var hitTargets = RecordHits(player);
        await LearnAsync(player, BladeStorm, SkillType.AreaSkillAutomaticHits, 6, CreateAreaSettings(0, 0, 0, 24)).ConfigureAwait(false);

        await new AreaSkillAttackAction().AttackAsync(player, ushort.MaxValue, (ushort)BladeStorm, outside.Position, 0).ConfigureAwait(false);
        await WaitUntilQuietAsync(hitTargets).ConfigureAwait(false);

        Assert.That(hitTargets.GroupBy(hit => hit).Select(group => group.Count()), Is.EqualTo(Enumerable.Repeat(3, 8)));
        Assert.That(hitTargets, Has.No.Member(outside));
    }

    private static BasicModel.AreaSkillSettings CreateAreaSettings(float startWidth, float endWidth, float distance, int hitsPerAttack)
    {
        return new BasicModel.AreaSkillSettings
        {
            Id = Guid.NewGuid(),
            UseFrustumFilter = distance > 0,
            FrustumStartWidth = startWidth,
            FrustumEndWidth = endWidth,
            FrustumDistance = distance,
            MinimumNumberOfHitsPerTarget = 3,
            MaximumNumberOfHitsPerTarget = 3,
            MaximumNumberOfHitsPerAttack = hitsPerAttack,
            DelayBetweenHits = TimeSpan.FromMilliseconds(20),
        };
    }

    private static async ValueTask<Player> CreatePlayerAsync()
    {
        var player = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        player.Position = PlayerPosition;
        await player.PlayerState.TryAdvanceToAsync(PlayerState.EnteredWorld).ConfigureAwait(false);
        return player;
    }

    private static async ValueTask<SkillEntry> LearnAsync(Player player, short number, SkillType skillType, int range, BasicModel.AreaSkillSettings? settings = null)
    {
        var skill = new BasicModel.Skill { Id = Guid.NewGuid(), Number = number, SkillType = skillType, DamageType = DamageType.Physical, Target = SkillTarget.Explicit, Range = (short)range, AreaSkillSettings = settings, NumberOfHitsPerAttack = (short)(skillType == SkillType.DirectHit ? 2 : 1) };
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
