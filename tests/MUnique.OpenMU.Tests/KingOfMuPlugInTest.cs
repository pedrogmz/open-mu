// <copyright file="KingOfMuPlugInTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.KingOfMu;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.GameLogic.PlugIns.ChatCommands;
using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;
using MUnique.OpenMU.GameServer;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.Persistence.InMemory;
using MUnique.OpenMU.PlugIns;
using BasicModel = MUnique.OpenMU.Persistence.BasicModel;

/// <summary>
/// Tests for the <see cref="KingOfMuPlugIn"/>.
/// </summary>
[TestFixture]
public class KingOfMuPlugInTest
{
    private static readonly Point Throne = new(226, 237);

    private static readonly Point Hall = new(226, 228);

    private GameServerContext _gameContext = null!;

    private KingOfMuPlugIn _plugIn = null!;

    private GameMap _devias = null!;

    private KingOfMuGameServerState State => this._plugIn.GetState(this._gameContext);

    /// <summary>
    /// Creates a game server with a running battle.
    /// </summary>
    [SetUp]
    public async Task SetUpAsync()
    {
        this._gameContext = CreateGameServerContext();
        this._devias = new GameMap(this._gameContext.Configuration.Maps.First(map => map.Number == 2), TimeSpan.FromMinutes(1), 8);
        var configuration = KingOfMuConfiguration.Default;
        configuration.PreStartMessageDelay = TimeSpan.Zero;
        configuration.Timetable = [];
        configuration.MinimumGuildMembers = 1;

        // The context discovers and activates the plugins itself.
        this._plugIn = this._gameContext.PlugInManager.GetActivePlugInsOf<IPeriodicTaskPlugIn>().OfType<KingOfMuPlugIn>().Single();
        this._plugIn.Configuration = configuration;

        this._plugIn.ForceStart();
        await this._plugIn.ExecuteTaskAsync(this._gameContext).ConfigureAwait(false);
        await this._plugIn.ExecuteTaskAsync(this._gameContext).ConfigureAwait(false);
        Assert.That(this.State.State, Is.EqualTo(PeriodicTaskState.Started));
    }

    /// <summary>
    /// Disposes the game server.
    /// </summary>
    [TearDown]
    public async Task TearDownAsync()
    {
        await this._gameContext.DisposeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that the chat command takes the throne for the guild master and the assistant, but not for other members.
    /// </summary>
    /// <param name="position">The position in the guild.</param>
    /// <param name="isAllowed">If set to <c>true</c>, the player can take the throne.</param>
    [TestCase(GuildPosition.GuildMaster, true)]
    [TestCase(GuildPosition.AssistantMaster, true)]
    [TestCase(GuildPosition.BattleMaster, false)]
    [TestCase(GuildPosition.NormalMember, false)]
    public async Task OnlyGuildLeadersTakeTheThroneAsync(GuildPosition position, bool isAllowed)
    {
        var player = await this.CreatePlayerAsync(1, position, Throne).ConfigureAwait(false);

        await new KingOfMuChatCommandPlugIn().HandleCommandAsync(player, "/rey").ConfigureAwait(false);

        Assert.That(this.State.Battle!.CurrentReign?.King, Is.EqualTo(isAllowed ? player : null));
    }

    /// <summary>
    /// Tests that the throne can't be taken from a distance, dead or with too few guild members.
    /// </summary>
    [Test]
    public async Task ThroneIsNotTakenWithoutTheConditionsAsync()
    {
        var player = await this.CreatePlayerAsync(1, GuildPosition.GuildMaster, Hall).ConfigureAwait(false);
        await this._plugIn.TakeThroneAsync(player).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign, Is.Null, "Too far away.");

        player.Position = Throne;
        player.IsAlive = false;
        await this._plugIn.TakeThroneAsync(player).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign, Is.Null, "Dead.");

        player.IsAlive = true;
        this._plugIn.Configuration!.MinimumGuildMembers = 2;
        await this._plugIn.TakeThroneAsync(player).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign, Is.Null, "Too few members.");

        await this.CreatePlayerAsync(1, GuildPosition.NormalMember, Hall).ConfigureAwait(false);
        await this._plugIn.TakeThroneAsync(player).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign?.King, Is.SameAs(player));
    }

    /// <summary>
    /// Tests that the throne is free after the king was killed, and that another guild can take it then.
    /// </summary>
    [Test]
    public async Task KilledKingLosesTheThroneAsync()
    {
        var king = await this.CreatePlayerAsync(1, GuildPosition.GuildMaster, Throne).ConfigureAwait(false);
        var rival = await this.CreatePlayerAsync(2, GuildPosition.GuildMaster, Throne).ConfigureAwait(false);
        await this._plugIn.TakeThroneAsync(king).ConfigureAwait(false);
        await this._plugIn.TakeThroneAsync(rival).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign?.King, Is.SameAs(king), "The throne is occupied.");

        await this._plugIn.AttackableGotKilledAsync(rival, king).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign?.King, Is.SameAs(king), "The rival was killed, not the king.");

        await this._plugIn.AttackableGotKilledAsync(king, rival).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign, Is.Null);

        await this._plugIn.TakeThroneAsync(rival).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign?.King, Is.SameAs(rival));
    }

    /// <summary>
    /// Tests that a king who leaves the throne or the guild loses it with the next update.
    /// </summary>
    /// <param name="leavesGuild">If set to <c>true</c>, the king leaves the guild; otherwise, the throne.</param>
    [TestCase(true)]
    [TestCase(false)]
    public async Task LeavingKingLosesTheThroneAsync(bool leavesGuild)
    {
        var king = await this.CreatePlayerAsync(1, GuildPosition.GuildMaster, Throne).ConfigureAwait(false);
        await this._plugIn.TakeThroneAsync(king).ConfigureAwait(false);
        await this._plugIn.ExecuteTaskAsync(this._gameContext).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign?.King, Is.SameAs(king));

        if (leavesGuild)
        {
            king.GuildStatus = null;
        }
        else
        {
            king.Position = Hall;
        }

        await this._plugIn.ExecuteTaskAsync(this._gameContext).ConfigureAwait(false);
        Assert.That(this.State.Battle!.CurrentReign, Is.Null);
    }

    /// <summary>
    /// Tests that only rivals around the throne fight without penalty and hit each other with area skills.
    /// </summary>
    [Test]
    public async Task OnlyRivalsAroundTheThroneAreExemptedAsync()
    {
        var attacker = await this.CreatePlayerAsync(1, GuildPosition.GuildMaster, Hall).ConfigureAwait(false);
        var member = await this.CreatePlayerAsync(1, GuildPosition.NormalMember, Hall).ConfigureAwait(false);
        var rival = await this.CreatePlayerAsync(2, GuildPosition.NormalMember, Hall).ConfigureAwait(false);
        var guildless = await this.CreatePlayerAsync(3, GuildPosition.NormalMember, Hall).ConfigureAwait(false);
        guildless.GuildStatus = null;

        Assert.That(attacker.IsExemptedFromPlayerKillPenalty(rival), Is.True);
        Assert.That(rival.CanBeHitByAreaSkill(attacker), Is.True);
        Assert.That(attacker.IsExemptedFromPlayerKillPenalty(member), Is.False);
        Assert.That(member.CanBeHitByAreaSkill(attacker), Is.False);
        Assert.That(attacker.IsExemptedFromPlayerKillPenalty(guildless), Is.False);
        Assert.That(guildless.CanBeHitByAreaSkill(attacker), Is.False);

        rival.Position = new Point(200, 30);
        Assert.That(attacker.IsExemptedFromPlayerKillPenalty(rival), Is.False, "Elsewhere on the map.");

        rival.Position = Hall;
        await this._plugIn.FinishAsync(this.State, DateTime.UtcNow).ConfigureAwait(false);
        Assert.That(attacker.IsExemptedFromPlayerKillPenalty(rival), Is.False, "After the battle.");
        Assert.That(rival.CanBeHitByAreaSkill(attacker), Is.False, "After the battle.");
    }

    /// <summary>
    /// Tests that the participating members of the winning guild and the kings are rewarded, once.
    /// </summary>
    [Test]
    public async Task WinnersAreRewardedOnceAsync()
    {
        var king = await this.CreatePlayerAsync(1, GuildPosition.GuildMaster, Throne).ConfigureAwait(false);
        var member = await this.CreatePlayerAsync(1, GuildPosition.NormalMember, Hall).ConfigureAwait(false);
        var absentMember = await this.CreatePlayerAsync(1, GuildPosition.NormalMember, new Point(200, 30)).ConfigureAwait(false);
        var rival = await this.CreatePlayerAsync(2, GuildPosition.GuildMaster, Hall).ConfigureAwait(false);
        await this._plugIn.TakeThroneAsync(king).ConfigureAwait(false);
        var state = this.State;
        await this._plugIn.UpdateAsync(state, DateTime.UtcNow.AddMinutes(5)).ConfigureAwait(false);

        await this._plugIn.FinishAsync(state, DateTime.UtcNow.AddMinutes(10)).ConfigureAwait(false);
        await this._plugIn.FinishAsync(state, DateTime.UtcNow.AddMinutes(10)).ConfigureAwait(false);

        Assert.That(king.Account!.WCoinC, Is.EqualTo(15), "Guild and king reward.");
        Assert.That(member.Account!.WCoinC, Is.EqualTo(10));
        Assert.That(absentMember.Account!.WCoinC, Is.Zero);
        Assert.That(rival.Account!.WCoinC, Is.Zero);
    }

    /// <summary>
    /// Tests that the command doesn't fail without a running battle, and that nobody is rewarded if the throne stayed free.
    /// </summary>
    [Test]
    public async Task NoWinnerWithoutKingAsync()
    {
        var player = await this.CreatePlayerAsync(1, GuildPosition.GuildMaster, Throne).ConfigureAwait(false);
        await this._plugIn.FinishAsync(this.State, DateTime.UtcNow.AddMinutes(10)).ConfigureAwait(false);

        await this._plugIn.TakeThroneAsync(player).ConfigureAwait(false);

        Assert.That(this.State.Battle, Is.Null);
        Assert.That(player.Account!.WCoinC, Is.Zero);
    }

    private static GameServerContext CreateGameServerContext()
    {
        var persistence = new InMemoryPersistenceContextProvider();
        using var context = persistence.CreateNewContext();
        var configuration = context.CreateNew<BasicModel.GameConfiguration>();
        configuration.MaximumPartySize = 5;
        configuration.RecoveryInterval = int.MaxValue;
        foreach (var number in new short[] { 0, 2 })
        {
            var map = context.CreateNew<BasicModel.GameMapDefinition>();
            map.Number = number;
            map.TerrainData = new byte[ushort.MaxValue + 3];
            configuration.Maps.Add(map);
        }

        var guildServer = new Mock<IGuildServer>();
        guildServer.Setup(server => server.GetGuildAsync(It.IsAny<uint>())).Returns((uint id) => ValueTask.FromResult<Guild?>(new Guild { Name = $"Guild{id}" }));
        var mapInitializer = new MapInitializer(configuration, new NullLogger<MapInitializer>(), NullDropGenerator.Instance, null);
        var gameContext = new GameServerContext(
            new GameServerDefinition { GameConfiguration = configuration, ServerConfiguration = new GameServerConfiguration() },
            guildServer.Object,
            new Mock<IEventPublisher>().Object,
            new Mock<ILoginServer>().Object,
            new Mock<IFriendServer>().Object,
            persistence,
            mapInitializer,
            new NullLoggerFactory(),
            new PlugInManager(new List<PlugInConfiguration>(), new NullLoggerFactory(), null, null),
            NullDropGenerator.Instance,
            new ConfigurationChangeMediator());
        mapInitializer.PlugInManager = gameContext.PlugInManager;
        mapInitializer.PathFinderPool = gameContext.PathFinderPool;
        return gameContext;
    }

    private async ValueTask<Player> CreatePlayerAsync(uint guildId, GuildPosition position, Point coordinates)
    {
        var name = $"P{Guid.NewGuid():N}"[..10];
        var player = await PlayerTestHelper.CreatePlayerAsync(this._gameContext, character => character.Name = name).ConfigureAwait(false);
        player.SelectedCharacter!.Id = Guid.NewGuid();
        await this._gameContext.AddPlayerAsync(player).ConfigureAwait(false);
        this._gameContext.PlayersByCharacterName[name] = player;
        player.GuildStatus = new GuildMemberStatus(guildId, position);
        await this._gameContext.RegisterGuildMemberAsync(player).ConfigureAwait(false);
        player.SetCurrentMapSilently(this._devias);
        player.Position = coordinates;
        player.IsAlive = true;
        return player;
    }
}
