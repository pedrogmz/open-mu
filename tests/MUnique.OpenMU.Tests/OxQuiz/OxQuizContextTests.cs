// <copyright file="OxQuizContextTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests.OxQuiz;

using Moq;
using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.MiniGames;
using MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.PlayerActions.MiniGames;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;
using MUnique.OpenMU.GameLogic.Views.NPC;
using MUnique.OpenMU.GameServer.RemoteView.MiniGames;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Pathfinding;
using CharacterStatus = MUnique.OpenMU.DataModel.Entities.CharacterStatus;

/// <summary>
/// Tests the rounds of the OX event.
/// </summary>
/// <remarks>The questions of these tests are always true, so the O field is the right one.</remarks>
[TestFixture]
internal class OxQuizContextTests
{
    private const int Reward = 50;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
    private static readonly Point RightField = new(160, 190);
    private static readonly Point WrongField = new(190, 190);
    private static readonly Point BetweenFields = new(180, 190);

    private readonly List<Player> _players = [];
    private OxQuizStartConfiguration _configuration = null!;
    private MiniGameDefinition _definition = null!;
    private OxQuizContext _game = null!;
    private volatile OxQuizStatus? _shownStatus;

    /// <summary>
    /// Disposes the game, so that its background loops don't leak into other tests.
    /// </summary>
    [TearDown]
    public async Task TearDownAsync()
    {
        await this._game.DisposeAsync().ConfigureAwait(false);
        this._players.Clear();
    }

    /// <summary>
    /// Tests that the contestants are put onto the closed board at the start.
    /// </summary>
    [Test]
    public async Task StartsOnClosedBoardAsync()
    {
        await this.StartAsync(2).ConfigureAwait(false);

        Assert.That(this._players, Has.All.Matches<Player>(player => OxQuizArena.IsOnBoard(player.Position)));
        Assert.That(GateTiles().Select(tile => this._game.Map.Terrain.WalkMap[tile.X, tile.Y]), Has.All.False);
    }

    /// <summary>
    /// Tests that everyone who isn't on the right field is moved out of the board, and that the last one wins the rewards.
    /// </summary>
    [Test]
    public async Task LastOneWinsAsync()
    {
        await this.StartAsync(3).ConfigureAwait(false);
        await this.AnswerAsync(1, RightField, WrongField, BetweenFields).ConfigureAwait(false);
        await this.WaitForEndAsync().ConfigureAwait(false);

        Assert.That(this._game.Winners, Is.EqualTo(new[] { this._players[0] }));
        Assert.That(this._players.Select(GetPoints), Is.EqualTo(new[] { Reward, 0, 0 }));
        Assert.That(this._players.Skip(1), Has.None.Matches<Player>(player => OxQuizArena.IsOnBoard(player.Position)));
        Assert.That(GateTiles().Select(tile => this._game.Map.Terrain.WalkMap[tile.X, tile.Y]), Has.All.True);
    }

    /// <summary>
    /// Tests that nobody wins if all remaining players fail together.
    /// </summary>
    [Test]
    public async Task NobodyWinsWhenAllFailAsync()
    {
        await this.StartAsync(2).ConfigureAwait(false);
        await this.AnswerAsync(1, WrongField, WrongField).ConfigureAwait(false);
        await this.WaitForEndAsync().ConfigureAwait(false);

        Assert.That(this._game.Winners, Is.Empty);
        Assert.That(this._players.Select(GetPoints), Has.All.Zero);
    }

    /// <summary>
    /// Tests that all who are left after the last question get the full reward, and that an eliminated player doesn't come back.
    /// </summary>
    [Test]
    public async Task AllRemainingWinAfterLastQuestionAsync()
    {
        await this.StartAsync(3).ConfigureAwait(false);
        await this.AnswerAsync(1, RightField, RightField, WrongField).ConfigureAwait(false);
        await this.SkipAsync().ConfigureAwait(false);

        // The third player would be right this time, but is already out.
        await this.AnswerAsync(2, RightField, RightField, RightField).ConfigureAwait(false);
        await this.WaitForEndAsync().ConfigureAwait(false);

        Assert.That(this._game.Winners, Is.EquivalentTo(this._players.Take(2)));
        Assert.That(this._players.Select(GetPoints), Is.EqualTo(new[] { Reward, Reward, 0 }));
    }

    /// <summary>
    /// Tests that the last one wins when the others leave the event during a question.
    /// </summary>
    [Test]
    public async Task LastOneWinsWhenOthersLeaveAsync()
    {
        await this.StartAsync(2).ConfigureAwait(false);
        await this.WaitForQuestionAsync(1).ConfigureAwait(false);
        await this._game.Map.RemoveAsync(this._players[1]).ConfigureAwait(false);
        this._players[0].Position = BetweenFields;

        // The question would run for a minute.
        await this.WaitForEndAsync().ConfigureAwait(false);

        Assert.That(this._game.Winners, Is.EqualTo(new[] { this._players[0] }));
    }

    /// <summary>
    /// Tests that a player who enters the running event, e.g. after losing the connection, only watches.
    /// </summary>
    [Test]
    public async Task ComesBackAsSpectatorAsync()
    {
        await this.StartAsync(3).ConfigureAwait(false);
        await this.WaitForQuestionAsync(1).ConfigureAwait(false);
        var lost = this._players[1];
        lost.Position = RightField;
        this._game.RememberDisconnectedPlayer(lost);
        await this._game.Map.RemoveAsync(lost).ConfigureAwait(false);
        var returning = await PlayerTestHelper.CreatePlayerAsync(this._game.GameContext).ConfigureAwait(false);
        returning.SelectedCharacter!.Id = lost.SelectedCharacter!.Id;

        Assert.That(await this._game.TryRejoinAsync(returning).ConfigureAwait(false), Is.True);

        // The client gets this position together with the character.
        Assert.That(OxQuizArena.IsOnBoard(new Point(returning.SelectedCharacter.PositionX, returning.SelectedCharacter.PositionY)), Is.False);
        Assert.That(this._game.Contestants, Has.No.Member(returning));
    }

    /// <summary>
    /// Tests that game masters neither count for the start, nor take part.
    /// </summary>
    [Test]
    public async Task GameMasterOnlyWatchesAsync()
    {
        await this.StartAsync(3, player => player == 0).ConfigureAwait(false);

        Assert.That(this._game.Contestants, Is.EquivalentTo(this._players.Skip(1)));
    }

    /// <summary>
    /// Tests that the event is cancelled if there are too few players, even with a watching game master.
    /// </summary>
    [Test]
    public async Task IsCancelledWithTooFewPlayersAsync()
    {
        await this.CreateGameAsync(2, player => player == 0).ConfigureAwait(false);
        this._definition.MinimumPlayerCount = 2;
        this._game.EnsureGameLoopRunning();
        await WaitUntilAsync(() =>
        {
            this._game.SkipCurrentWait();
            return this._game.IsDisposed;
        }).ConfigureAwait(false);

        Assert.That(this._game.Contestants, Is.Empty);
    }

    /// <summary>
    /// Tests that a rewarded item gets into the inventory, and that a level is kept.
    /// </summary>
    [Test]
    public async Task GivesItemsAsync()
    {
        await this.CreateGameAsync(2).ConfigureAwait(false);
        this._configuration.Rewards.Add(new OxQuizReward { Item = new ItemDefinition { Group = 14, Number = 170, Width = 1, Height = 1, Durability = 1 }, Amount = 2 });
        await this.StartGameAsync().ConfigureAwait(false);
        await this.AnswerAsync(1, RightField, WrongField).ConfigureAwait(false);
        await this.WaitForEndAsync().ConfigureAwait(false);

        Assert.That(GetPoints(this._players[0]), Is.EqualTo(Reward));
        Assert.That(this._players[0].Inventory!.Items.Count(item => item.Definition?.Number == 170), Is.EqualTo(2));
        Assert.That(this._players[1].Inventory!.Items, Is.Empty);
    }

    /// <summary>
    /// Tests that an amount of a stackable item is split into full stacks.
    /// </summary>
    [Test]
    public void SplitsItemsIntoStacks()
    {
        var potion = new ItemDefinition { Group = 14, Number = 3, Durability = 3 };
        var items = OxQuizRewardDelivery.CreateItems(new OxQuizReward { Item = potion, Amount = 7 }).ToList();
        Assert.That(items.Sum(item => item.IsStackable() ? item.Durability : 1), Is.EqualTo(7));
        Assert.That(items, Has.All.Matches<Item>(item => item.Durability <= 3));
    }

    /// <summary>
    /// Tests that the guard opens the window only while the registration is open, and tells the next start otherwise.
    /// </summary>
    [Test]
    public async Task GuardRegistersPlayersAsync()
    {
        await this.CreateGameAsync(1).ConfigureAwait(false);
        var player = await PlayerTestHelper.CreatePlayerAsync(this._game.GameContext).ConfigureAwait(false);
        var guard = new MonsterDefinition { Number = OxQuizRegistrationPlugIn.ArenaGuardNumber };
        var plugIn = new OxQuizRegistrationPlugIn { Configuration = new NpcTalkPlugInConfiguration { Npc = guard } };
        var town = new GameMap(new GameMapDefinition { Number = 99 }, TimeSpan.FromMinutes(1), 16);

        var closed = new NpcTalkEventArgs();
        await plugIn.PlayerTalksToNpcAsync(player, new NonPlayerCharacter(new MonsterSpawnArea(), guard, town), closed).ConfigureAwait(false);
        Assert.That(closed.HasBeenHandled, Is.True);
        Assert.That(closed.LeavesDialogOpen, Is.False);
        Mock.Get(player.ViewPlugIns.GetPlugIn<IShowMessageOfObjectPlugIn>()!)
            .Verify(p => p.ShowMessageOfObjectAsync(It.IsAny<string>(), It.IsAny<IIdentifiable>()), Times.Once);

        var inArena = new NpcTalkEventArgs();
        await plugIn.PlayerTalksToNpcAsync(player, new NonPlayerCharacter(new MonsterSpawnArea(), guard, this._game.Map), inArena).ConfigureAwait(false);
        Assert.That(inArena.HasBeenHandled, Is.False);
    }

    /// <summary>
    /// Tests the messages for the client.
    /// </summary>
    [Test]
    public async Task SendsMessagesAsync()
    {
        await this.CreateGameAsync(1).ConfigureAwait(false);
        var (player, output) = PlayerTestHelper.CreateRemotePlayer();
        var view = new OxQuizViewPlugIn(player);

        await view.ShowRegistrationAsync(new OxQuizRegistration(TimeSpan.FromSeconds(299.5), 7, 5, 100, 300, 10, TimeSpan.FromSeconds(30))).ConfigureAwait(false);
        Assert.That(output.ToArray(), Is.EqualTo(new byte[] { 0xC1, 16, 0xF5, 0x1F, 0x2C, 1, 7, 0, 5, 0, 100, 0, 0x2C, 1, 10, 30 }));

        output.SetLength(0);
        await view.UpdateStatusAsync(new OxQuizStatus(OxQuizPhase.Answer, 2, 10, 300, TimeSpan.FromSeconds(8), "Is it?", true), true).ConfigureAwait(false);
        var state = new OxQuizStateExtended(output.ToArray());
        Assert.Multiple(() =>
        {
            Assert.That(state.Phase, Is.EqualTo(OxQuizStateExtended.OxQuizPhase.Answer));
            Assert.That(state.Round, Is.EqualTo(2));
            Assert.That(state.RoundCount, Is.EqualTo(10));
            Assert.That(state.IsContestant, Is.True);
            Assert.That(state.IsAnswerTrue, Is.True);
            Assert.That(state.RemainingPlayers, Is.EqualTo(300));
            Assert.That(state.RemainingSeconds, Is.EqualTo(8));
            Assert.That(state.Question, Is.EqualTo("Is it?"));
        });
    }

    private static int GetPoints(Player player) => player.Account!.GoblinPoints;

    private static IEnumerable<Point> GateTiles()
    {
        var gate = OxQuizArena.Gate;
        return Enumerable.Range(gate.StartX, gate.EndX - gate.StartX + 1).Select(x => new Point((byte)x, gate.StartY));
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.Add(Timeout);
        while (!condition() && DateTime.UtcNow < deadline)
        {
            await Task.Delay(10).ConfigureAwait(false);
        }

        Assert.That(condition(), Is.True, "The condition wasn't met in time.");
    }

    private async Task StartAsync(int playerCount, Func<int, bool>? isGameMaster = null)
    {
        await this.CreateGameAsync(playerCount, isGameMaster).ConfigureAwait(false);
        await this.StartGameAsync().ConfigureAwait(false);
    }

    private async Task StartGameAsync()
    {
        this._game.EnsureGameLoopRunning();
        await WaitUntilAsync(() =>
        {
            if (this._game.State != MiniGameState.Playing)
            {
                this._game.SkipCurrentWait();
            }

            return this._game.State == MiniGameState.Playing && this._game.Contestants.Count > 0;
        }).ConfigureAwait(false);

        // The introduction.
        await this.SkipAsync().ConfigureAwait(false);
    }

    private Task SkipAsync() => WaitUntilOnceAsync(this._game.SkipCurrentWait);

    private static async Task WaitUntilOnceAsync(Func<bool> action)
    {
        var deadline = DateTime.UtcNow.Add(Timeout);
        while (!action())
        {
            Assert.That(DateTime.UtcNow, Is.LessThan(deadline), "The action wasn't possible in time.");
            await Task.Delay(10).ConfigureAwait(false);
        }
    }

    private Task WaitForQuestionAsync(int round)
        => WaitUntilAsync(() => this._shownStatus is { Phase: OxQuizPhase.Question } status && status.Round == round);

    private async Task AnswerAsync(int round, params Point[] positions)
    {
        await this.WaitForQuestionAsync(round).ConfigureAwait(false);
        for (var i = 0; i < positions.Length; i++)
        {
            this._players[i].Position = positions[i];
        }

        await this.SkipAsync().ConfigureAwait(false);
        await WaitUntilAsync(() => this._shownStatus is { Phase: OxQuizPhase.Answer or OxQuizPhase.Ended }).ConfigureAwait(false);
    }

    private async Task WaitForEndAsync()
    {
        await WaitUntilAsync(() => this._shownStatus is { Phase: OxQuizPhase.Ended }).ConfigureAwait(false);

        // The rewards are given after the end is shown.
        await WaitUntilAsync(() => this._game.Winners.All(winner => GetPoints(winner) > 0)).ConfigureAwait(false);
        await Task.Delay(100).ConfigureAwait(false);
    }

    private async Task CreateGameAsync(int playerCount, Func<int, bool>? isGameMaster = null)
    {
        this._shownStatus = null;
        var first = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        var gameContext = first.GameContext;
        gameContext.PlugInManager.RegisterPlugIn<IPeriodicMiniGameStartPlugIn, OxQuizStartPlugIn>();
        this._configuration = new OxQuizStartConfiguration
        {
            AnswerTime = TimeSpan.FromMinutes(1),
            ResultTime = TimeSpan.FromMinutes(1),
            MaximumQuestions = 2,
            Timetable = [new TimeOnly(12, 0)],
            Questions = [new OxQuizQuestion { Text = "First", IsTrue = true }, new OxQuizQuestion { Text = "Second", IsTrue = true }],
            Rewards = [new OxQuizReward { Amount = Reward }],
        };
        OxQuizStartPlugIn.GetActive(gameContext)!.Configuration = this._configuration;

        var mapDefinition = gameContext.Configuration.Maps.First(map => map.Number == 0);

        // The default terrain is too small for the coliseum. Here, everything is walkable.
        mapDefinition.TerrainData = new byte[3 + (256 * 256)];
        var entrance = new ExitGate { Map = mapDefinition, X1 = 172, Y1 = 168, X2 = 187, Y2 = 173 };
        var definitionMock = new Mock<MiniGameDefinition>();
        definitionMock.SetupGet(d => d.Rewards).Returns(new List<MiniGameReward>());
        definitionMock.SetupGet(d => d.SpawnWaves).Returns(new List<MiniGameSpawnWave>());
        definitionMock.SetupGet(d => d.ChangeEvents).Returns(new List<MiniGameChangeEvent>());
        definitionMock.SetupGet(d => d.Entrance).Returns(entrance);
        this._definition = definitionMock.Object;
        this._definition.Type = MiniGameType.OxQuiz;
        this._definition.GameLevel = 1;
        this._definition.EnterDuration = TimeSpan.Zero;
        this._definition.GameDuration = TimeSpan.FromMinutes(5);
        this._definition.ExitDuration = TimeSpan.FromMinutes(1);
        this._definition.MaximumPlayerCount = 10;
        this._definition.MaximumCharacterLevel = 400;
        this._definition.MaximumSpecialCharacterLevel = 400;
        this._definition.MinimumPlayerCount = 1;
        Mock.Get(gameContext.Configuration).Setup(c => c.MiniGameDefinitions).Returns(new List<MiniGameDefinition> { this._definition });

        var mapInitializer = new Mock<IMapInitializer>();
        mapInitializer.Setup(m => m.CreateGameMap(It.IsAny<GameMapDefinition>()))
            .Returns<GameMapDefinition>(map => new GameMap(map, TimeSpan.FromMinutes(1), 16));
        this._game = new OxQuizContext(new MiniGameMapKey(0, 0, string.Empty), this._definition, gameContext, mapInitializer.Object);

        for (var i = 0; i < playerCount; i++)
        {
            var player = i == 0 ? first : await PlayerTestHelper.CreatePlayerAsync(gameContext).ConfigureAwait(false);
            player.SelectedCharacter!.Name = $"Player{i}";
            player.SelectedCharacter.CharacterStatus = isGameMaster?.Invoke(i) is true ? CharacterStatus.GameMaster : CharacterStatus.Normal;
            this._players.Add(player);
            if (i == 0)
            {
                Mock.Get(player.ViewPlugIns.GetPlugIn<IOxQuizViewPlugIn>()!)
                    .Setup(v => v.UpdateStatusAsync(It.IsAny<OxQuizStatus>(), It.IsAny<bool>()))
                    .Callback<OxQuizStatus, bool>((status, _) => this._shownStatus = status)
                    .Returns(ValueTask.CompletedTask);
            }

            Assert.That(await this._game.TryEnterAsync(player).ConfigureAwait(false), Is.EqualTo(EnterResult.Success));
            await player.WarpToAsync(entrance).ConfigureAwait(false);
            await player.ClientReadyAfterMapChangeAsync().ConfigureAwait(false);
            Assert.That(player.CurrentMap, Is.SameAs(this._game.Map));
        }
    }
}
