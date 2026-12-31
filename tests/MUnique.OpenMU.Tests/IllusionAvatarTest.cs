// <copyright file="IllusionAvatarTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using System.Collections.Concurrent;
using System.Diagnostics;
using Moq;
using MUnique.OpenMU.AttributeSystem;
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
/// Tests the copy of the player which the illusion avatar skill puts on the map.
/// </summary>
[TestFixture]
internal class IllusionAvatarTest
{
    private const int MonsterHealth = 100_000_000;
    private const int AttackRange = 6;
    private static readonly Point PlayerPosition = new(100, 100);
    private static readonly Point AimedPosition = new(103, 100);
    private static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Tests that the avatar appears on the aimed tile, with the damage, the life and the chances of its owner.
    /// </summary>
    [Test]
    public async Task AvatarGetsTheValuesOfItsOwnerAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        player.Attributes!.AddElement(new ConstantElement(0.25f), Stats.CriticalDamageChance);
        player.Attributes.AddElement(new ConstantElement(0.125f), Stats.ExcellentDamageChance);
        player.Attributes.AddElement(new ConstantElement(400), Stats.TotalLevel);

        var avatar = await CastAsync(player, AimedPosition).ConfigureAwait(false);

        var expectedHealth = (int)(player.Attributes[Stats.TotalLevel] / 20.0 * player.Attributes[Stats.MaximumHealth]);
        Assert.That(expectedHealth, Is.GreaterThan(player.Attributes[Stats.MaximumHealth]));
        Assert.That(avatar.Position, Is.EqualTo(AimedPosition));
        Assert.That(avatar.SummonedBy, Is.SameAs(player));
        Assert.That(avatar.Health, Is.EqualTo(expectedHealth));
        Assert.That(avatar.Attributes[Stats.MaximumHealth], Is.EqualTo(expectedHealth));
        Assert.That(avatar.Attributes[Stats.MinimumPhysBaseDmg], Is.EqualTo(player.Attributes[Stats.MinimumPhysBaseDmg] * 1.5).Within(0.01));
        Assert.That(avatar.Attributes[Stats.MaximumPhysBaseDmg], Is.EqualTo(player.Attributes[Stats.MaximumPhysBaseDmg] * 2).Within(0.01));
        Assert.That(avatar.Attributes[Stats.CriticalDamageChance], Is.EqualTo(0.25f));
        Assert.That(avatar.Attributes[Stats.ExcellentDamageChance], Is.EqualTo(0.125f));
    }

    /// <summary>
    /// Tests that a new avatar replaces the last one, and that a tile which is too far away isn't used.
    /// </summary>
    [Test]
    public async Task NewAvatarReplacesTheLastOneAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var first = await CastAsync(player, AimedPosition).ConfigureAwait(false);

        var second = await CastAsync(player, new Point(150, 150)).ConfigureAwait(false);

        Assert.That(second, Is.Not.SameAs(first));
        Assert.That(second.Position, Is.EqualTo(PlayerPosition));
        Assert.That(player.CurrentMap!.GetAttackablesInRange(PlayerPosition, 10).OfType<Monster>(), Is.EqualTo(new[] { second }));
    }

    /// <summary>
    /// Tests that the avatar jumps to its target and hits it and the ones around it twice, but neither players nor other summons.
    /// </summary>
    [Test]
    public async Task AvatarHitsTwiceWithinItsFanAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var other = await PlayerTestHelper.CreatePlayerAsync(player.GameContext).ConfigureAwait(false);
        other.Position = new Point(108, 100);
        await player.CurrentMap!.AddAsync(other).ConfigureAwait(false);
        var target = await AddMonsterAsync(player, 108, 100).ConfigureAwait(false);
        var beside = await AddMonsterAsync(player, 108, 100).ConfigureAwait(false);
        var farAway = await AddMonsterAsync(player, 108, 112).ConfigureAwait(false);
        var otherSummon = await AddMonsterAsync(player, 108, 100, new SummonedMonsterIntelligence(other)).ConfigureAwait(false);
        var hits = RecordHits(player);
        var avatar = await CastAsync(player, AimedPosition).ConfigureAwait(false);

        var (_, intelligence) = player.Summon!.Value;
        intelligence.Start();
        await WaitForAsync(() => hits.Count >= 4).ConfigureAwait(false);
        intelligence.Pause();
        await Task.Delay(100).ConfigureAwait(false);

        Assert.That(avatar.Position.X, Is.InRange(108, 109));
        Assert.That(avatar.Position.Y, Is.InRange(100, 101));
        Assert.That(hits.Take(4).GroupBy(hit => hit).Select(group => group.Count()), Is.EqualTo(new[] { 2, 2 }));
        Assert.That(hits.Distinct(), Is.EquivalentTo(new[] { target, beside }));
        Assert.That(hits, Has.No.Member(farAway));
        Assert.That(hits, Has.No.Member(otherSummon));
        Assert.That(hits, Has.No.Member(other));
    }

    /// <summary>
    /// Tests that the avatar attacks the monster which its owner hit, even when another one is nearer, but not a player.
    /// </summary>
    [Test]
    public async Task AvatarAttacksTheTargetOfItsOwnerAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var other = await PlayerTestHelper.CreatePlayerAsync(player.GameContext).ConfigureAwait(false);
        await AddMonsterAsync(player, 104, 100).ConfigureAwait(false);
        var targetOfOwner = await AddMonsterAsync(player, 103, 106).ConfigureAwait(false);
        var hits = RecordHits(player);
        await CastAsync(player, AimedPosition).ConfigureAwait(false);
        var plugIn = new IllusionAvatarTargetPlugIn();

        await plugIn.AttackerHitTargetAsync(player, targetOfOwner, default, null).ConfigureAwait(false);
        await plugIn.AttackerHitTargetAsync(player, other, default, null).ConfigureAwait(false);
        var (_, intelligence) = player.Summon!.Value;
        intelligence.Start();
        await WaitForAsync(() => !hits.IsEmpty).ConfigureAwait(false);
        intelligence.Pause();

        Assert.That(hits.First(), Is.SameAs(targetOfOwner));
    }

    /// <summary>
    /// Tests that the avatar appears beside its owner again, when it's too far away.
    /// </summary>
    [Test]
    public async Task AvatarReturnsToItsOwnerAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        var avatar = await CastAsync(player, AimedPosition).ConfigureAwait(false);
        player.Position = new Point(120, 100);

        var (_, intelligence) = player.Summon!.Value;
        intelligence.Start();
        await WaitForAsync(() => avatar.Position != AimedPosition).ConfigureAwait(false);
        intelligence.Pause();

        Assert.That(avatar.Position, Is.EqualTo(new Point(121, 100)));
    }

    /// <summary>
    /// Tests that the avatar also returns when its owner teleports out of its sight, which pauses its intelligence.
    /// </summary>
    [Test]
    public async Task AvatarReturnsWhenItsOwnerTeleportsOutOfSightAsync()
    {
        var player = await CreatePlayerAsync().ConfigureAwait(false);
        await player.CurrentMap!.MoveAsync(player, PlayerPosition, new Nito.AsyncEx.AsyncLock(), MoveType.Instant).ConfigureAwait(false);
        var avatar = await CastAsync(player, AimedPosition).ConfigureAwait(false);
        Assert.That(avatar.Observers, Has.Member(player));

        await player.MoveAsync(new Point(160, 160)).ConfigureAwait(false);
        await WaitForAsync(() => avatar.Position != AimedPosition).ConfigureAwait(false);

        Assert.That(avatar.Position, Is.EqualTo(new Point(161, 160)));
        await WaitForAsync(() => avatar.Observers.Contains(player)).ConfigureAwait(false);
        Assert.That(avatar.Observers, Has.Member(player));
    }

    private static async ValueTask<Player> CreatePlayerAsync()
    {
        var gameContext = GameContextTestHelper.CreateGameContext();
        var player = await PlayerTestHelper.CreatePlayerAsync(gameContext).ConfigureAwait(false);
        player.Position = PlayerPosition;
        await player.PlayerState.TryAdvanceToAsync(PlayerState.EnteredWorld).ConfigureAwait(false);
        var definition = CreateDefinition(IllusionAvatarSkillPlugIn.AvatarNumber);
        definition.AttackRange = AttackRange;
        definition.ViewRange = 8;
        definition.AttackDelay = TimeSpan.FromMilliseconds(50);
        definition.MoveDelay = TimeSpan.FromMilliseconds(50);
        definition.Attributes.Add(new BasicModel.MonsterAttribute { AttributeDefinition = Stats.AttackRatePvm, Value = 5000 });
        gameContext.Configuration.Monsters.Add(definition);
        return player;
    }

    private static async ValueTask<Monster> CastAsync(Player player, Point position)
    {
        var plugIn = new IllusionAvatarSkillPlugIn();
        var skill = new BasicModel.Skill { Id = Guid.NewGuid(), Number = plugIn.Key, SkillType = SkillType.SummonMonster, Range = 6 };
        await plugIn.PerformAsync(player, new SkillEntry { Skill = skill }, position, 0).ConfigureAwait(false);
        var (avatar, intelligence) = player.Summon!.Value;
        intelligence.Pause();
        return avatar;
    }

    private static BasicModel.MonsterDefinition CreateDefinition(short number)
    {
        var definition = new BasicModel.MonsterDefinition { Id = Guid.NewGuid(), Number = number, ObjectKind = NpcObjectKind.Monster };
        definition.Attributes.Add(new BasicModel.MonsterAttribute { AttributeDefinition = Stats.MaximumHealth, Value = MonsterHealth });
        return definition;
    }

    private static async ValueTask<Monster> AddMonsterAsync(Player player, byte x, byte y, INpcIntelligence? intelligence = null)
    {
        var definition = CreateDefinition(1);
        var map = player.CurrentMap!;
        var spawnArea = new MonsterSpawnArea { MonsterDefinition = definition, GameMap = map.Definition, X1 = x, X2 = x, Y1 = y, Y2 = y };
        var monster = new Monster(spawnArea, definition, map, NullDropGenerator.Instance, intelligence ?? new Mock<INpcIntelligence>().Object, player.GameContext.PlugInManager, player.GameContext.PathFinderPool);
        monster.Initialize();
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

    private static async Task WaitForAsync(Func<bool> condition)
    {
        var watch = Stopwatch.StartNew();
        while (!condition() && watch.Elapsed < LongestWait)
        {
            await Task.Delay(5).ConfigureAwait(false);
        }
    }
}
