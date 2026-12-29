// <copyright file="DevilSquareStateTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using System.Collections.Concurrent;
using System.Reflection;
using Moq;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.MiniGames;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.PlayerActions.MiniGames;
using MUnique.OpenMU.GameServer.RemoteView.MiniGames;
using MUnique.OpenMU.Network.Packets.ServerToClient;

/// <summary>
/// Tests the progress of a devil square, which is shown to its players.
/// </summary>
[TestFixture]
public class DevilSquareStateTests
{
    private const byte BossWaveNumber = 10;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private DevilSquareContext? _game;

    /// <summary>
    /// Disposes the game, so that its background loops don't leak into other tests.
    /// </summary>
    [TearDown]
    public async Task TearDownAsync()
    {
        if (this._game is { } game)
        {
            await game.DisposeAsync().ConfigureAwait(false);
            this._game = null;
        }
    }

    /// <summary>
    /// Tests that the first wave is shown with the time until the next one, and without bosses, because its monsters respawn.
    /// </summary>
    [Test]
    public async Task ShowsCurrentWaveAndTimeUntilNextWaveAsync()
    {
        var received = await this.StartGameAsync(CreateWave(1, 0), CreateWave(2, 3), CreateWave(BossWaveNumber, 4)).ConfigureAwait(false);
        await WaitUntilAsync(() => received.Count >= 2).ConfigureAwait(false);

        var status = received.Last();
        Assert.Multiple(() =>
        {
            Assert.That(status.WaveNumber, Is.EqualTo(1));
            Assert.That(status.WaveCount, Is.EqualTo(3));
            Assert.That(status.TimeUntilNextWave, Is.GreaterThan(TimeSpan.FromMinutes(2)).And.LessThanOrEqualTo(TimeSpan.FromMinutes(3)));
            Assert.That(status.RemainingTime, Is.GreaterThan(TimeSpan.FromMinutes(4)).And.LessThanOrEqualTo(TimeSpan.FromMinutes(5)));
            Assert.That(status.MaximumBosses, Is.Zero);
        });
    }

    /// <summary>
    /// Tests that the most recently started of the overlapping waves is shown, that the killed bosses are subtracted,
    /// and that the kills count for the score of the killer.
    /// </summary>
    [Test]
    public async Task ShowsRemainingBossesAndScoreAsync()
    {
        var received = await this.StartGameAsync(CreateWave(1, 0), CreateWave(BossWaveNumber, 0)).ConfigureAwait(false);
        await WaitUntilAsync(() => !received.IsEmpty).ConfigureAwait(false);

        var status = received.Last();
        Assert.Multiple(() =>
        {
            Assert.That(status.WaveNumber, Is.EqualTo(2));
            Assert.That(status.TimeUntilNextWave, Is.Null);
            Assert.That(status.RemainingBosses, Is.EqualTo(5));
            Assert.That(status.MaximumBosses, Is.EqualTo(5));
            Assert.That(status.Score, Is.Zero);
        });

        this.KillMonster(SpawnTrigger.OnceAtWaveStart, BossWaveNumber);
        this.KillMonster(SpawnTrigger.AutomaticDuringWave, 1);
        await WaitUntilAsync(() => received.Last().Score > 0).ConfigureAwait(false);

        status = received.Last();
        Assert.Multiple(() =>
        {
            Assert.That(status.RemainingBosses, Is.EqualTo(4));
            Assert.That(status.MaximumBosses, Is.EqualTo(5));
            Assert.That(status.Score, Is.EqualTo(2 * this._game!.Definition.GameLevel));
        });
    }

    /// <summary>
    /// Tests that the players get to know when the event ended, so that their clients can hide the progress.
    /// </summary>
    [Test]
    public async Task ShowsEndAsync()
    {
        var received = await this.StartGameAsync(CreateWave(1, 0), CreateWave(2, 3)).ConfigureAwait(false);
        await WaitUntilAsync(() => !received.IsEmpty).ConfigureAwait(false);

        typeof(MiniGameContext).GetMethod("FinishEvent", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(this._game, null);
        await WaitUntilAsync(() => received.Last().RemainingTime == TimeSpan.Zero).ConfigureAwait(false);

        Assert.That(received.Last().TimeUntilNextWave, Is.Null);
    }

    /// <summary>
    /// Tests the message for the client. A started second counts as a whole one, so that only an ended event has no time left.
    /// </summary>
    [Test]
    public async Task SendsStateAsync()
    {
        var (player, output) = PlayerTestHelper.CreateRemotePlayer();
        var view = new DevilSquareStateViewPlugIn(player);

        await view.UpdateStateAsync(new DevilSquareStatus(2, 4, TimeSpan.FromMilliseconds(200), TimeSpan.FromSeconds(300), 70000, 3, 5)).ConfigureAwait(false);

        var data = output.ToArray();
        Assert.That(data, Is.EqualTo(new byte[] { 0xC1, 18, 0xF5, 0x1D, 2, 4, 1, 0, 0x2C, 1, 0x70, 0x11, 1, 0, 3, 0, 5, 0 }));
        Assert.That(new DevilSquareStateExtended(data).Score, Is.EqualTo(70000));
    }

    /// <summary>
    /// Tests that the last wave is marked, because it has no next one.
    /// </summary>
    [Test]
    public async Task SendsLastWaveAsync()
    {
        var (player, output) = PlayerTestHelper.CreateRemotePlayer();
        var view = new DevilSquareStateViewPlugIn(player);

        await view.UpdateStateAsync(new DevilSquareStatus(4, 4, TimeSpan.FromMinutes(5), null, 0, 5, 5)).ConfigureAwait(false);

        Assert.That(new DevilSquareStateExtended(output.ToArray()).SecondsUntilNextWave, Is.EqualTo(0xFFFF));
    }

    private static MiniGameSpawnWave CreateWave(byte number, int startMinute)
    {
        return new MiniGameSpawnWave { WaveNumber = number, StartTime = TimeSpan.FromMinutes(startMinute), EndTime = TimeSpan.FromMinutes(5) };
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.Add(Timeout);
        while (!condition() && DateTime.UtcNow < deadline)
        {
            await Task.Delay(20).ConfigureAwait(false);
        }

        Assert.That(condition(), Is.True, "The condition wasn't met in time.");
    }

    private void KillMonster(SpawnTrigger trigger, byte waveNumber)
    {
        var spawnArea = new MonsterSpawnArea { SpawnTrigger = trigger, WaveNumber = waveNumber };
        var monsterDefinition = new Mock<MonsterDefinition>();
        monsterDefinition.SetupGet(m => m.Attributes).Returns(new List<MonsterAttribute>());
        var monster = new Mock<AttackableNpcBase>(
            spawnArea,
            monsterDefinition.Object,
            this._game!.Map,
            null!,
            Mock.Of<IDropGenerator>(),
            this._game.GameContext.PlugInManager);
        var death = new DeathInformation(0, "Fighter", default, 0);
        typeof(DevilSquareContext).GetMethod("OnMonsterDied", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(this._game, [monster.Object, death]);
    }

    private async Task<ConcurrentQueue<DevilSquareStatus>> StartGameAsync(params MiniGameSpawnWave[] waves)
    {
        var player = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        player.SelectedCharacter!.Name = "Fighter";
        var gameContext = player.GameContext;

        var received = new ConcurrentQueue<DevilSquareStatus>();
        Mock.Get(player.ViewPlugIns.GetPlugIn<IDevilSquareStateViewPlugIn>()!)
            .Setup(v => v.UpdateStateAsync(It.IsAny<DevilSquareStatus>()))
            .Callback<DevilSquareStatus>(received.Enqueue)
            .Returns(ValueTask.CompletedTask);

        var mapDefinition = gameContext.Configuration.Maps.First(m => m.Number == 0);
        mapDefinition.MonsterSpawns.Add(new MonsterSpawnArea { SpawnTrigger = SpawnTrigger.AutomaticDuringWave, WaveNumber = 1, Quantity = 35, MonsterDefinition = new MonsterDefinition { IsActive = true } });
        mapDefinition.MonsterSpawns.Add(new MonsterSpawnArea { SpawnTrigger = SpawnTrigger.OnceAtWaveStart, WaveNumber = BossWaveNumber, Quantity = 5, MonsterDefinition = new MonsterDefinition { IsActive = true } });

        var definitionMock = new Mock<MiniGameDefinition>();
        definitionMock.SetupGet(d => d.Rewards).Returns(new List<MiniGameReward>());
        definitionMock.SetupGet(d => d.SpawnWaves).Returns(waves.ToList());
        definitionMock.SetupGet(d => d.ChangeEvents).Returns(new List<MiniGameChangeEvent>());
        definitionMock.SetupGet(d => d.Entrance).Returns(new ExitGate { Map = mapDefinition });
        var definition = definitionMock.Object;
        definition.Type = MiniGameType.DevilSquare;
        definition.GameLevel = 3;
        definition.EnterDuration = TimeSpan.Zero;
        definition.GameDuration = TimeSpan.FromMinutes(5);
        definition.ExitDuration = TimeSpan.FromMinutes(1);
        definition.MaximumPlayerCount = 10;

        var mapInitializer = new Mock<IMapInitializer>();
        mapInitializer.Setup(m => m.CreateGameMap(It.IsAny<GameMapDefinition>()))
            .Returns<GameMapDefinition>(map => new GameMap(map, TimeSpan.FromMinutes(1), 16));

        this._game = new DevilSquareContext(new MiniGameMapKey(0, 0, string.Empty), definition, gameContext, mapInitializer.Object);
        this._game.EnsureGameLoopRunning();
        Assert.That(await this._game.TryEnterAsync(player).ConfigureAwait(false), Is.EqualTo(EnterResult.Success));

        // Skips the entering phase and the countdown, like a game master would do it.
        await WaitUntilAsync(() =>
        {
            this._game.SkipCurrentWait();
            return this._game.State == MiniGameState.Playing;
        }).ConfigureAwait(false);
        return received;
    }
}
