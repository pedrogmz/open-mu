// <copyright file="OxQuizDataTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;
using MUnique.OpenMU.GameLogic.PlayerActions;
using MUnique.OpenMU.GameLogic.PlayerActions.MiniGames;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.Persistence.InMemory;

/// <summary>
/// Tests the data of the OX event.
/// </summary>
[TestFixture]
internal class OxQuizDataTest
{
    private const short GuardNumber = 239;

    /// <summary>
    /// Tests that a new database has the data, and that the update adds the same to an existing one, but only once.
    /// </summary>
    [Test]
    public async Task UpdateAddsTheSameAsANewDatabaseAsync()
    {
        var contextProvider = new InMemoryPersistenceContextProvider();
        await new VersionSeasonSix.DataInitialization(contextProvider, new NullLoggerFactory()).CreateInitialDataAsync(1, false).ConfigureAwait(false);
        using var context = contextProvider.CreateNewConfigurationContext();
        var configuration = (await context.GetAsync<GameConfiguration>().ConfigureAwait(false)).Single();
        AssertData(configuration);

        var definition = configuration.MiniGameDefinitions.Single(IsOxQuiz);
        var arena = GetMap(configuration, 6);
        var lorencia = GetMap(configuration, 0);
        configuration.MiniGameDefinitions.Remove(definition);
        arena.ExitGates.Remove(definition.Entrance!);
        arena.MonsterSpawns.Remove(arena.MonsterSpawns.Single(spawn => spawn is { X1: 180, Y1: 209 }));
        lorencia.MonsterSpawns.Remove(lorencia.MonsterSpawns.Single(IsGuard));
        arena.TerrainData = new byte[arena.TerrainData!.Length];

        var update = new AddOxQuizUpdatePlugIn();
        await update.ApplyUpdateAsync(context, configuration).ConfigureAwait(false);
        AssertData(configuration);
        await update.ApplyUpdateAsync(context, configuration).ConfigureAwait(false);
        AssertData(configuration);
    }

    /// <summary>
    /// Tests that the arena stays a regular map, so that its visitors aren't moved away at the login, except when they
    /// were left in the coliseum. All other maps of mini games are only used by them.
    /// </summary>
    [Test]
    public async Task ArenaStaysRegularMapAsync()
    {
        var contextProvider = new InMemoryPersistenceContextProvider();
        await new VersionSeasonSix.DataInitialization(contextProvider, new NullLoggerFactory()).CreateInitialDataAsync(1, false).ConfigureAwait(false);
        using var context = contextProvider.CreateNewConfigurationContext();
        var configuration = (await context.GetAsync<GameConfiguration>().ConfigureAwait(false)).Single();
        var arena = GetMap(configuration, 6);

        var eventMaps = configuration.MiniGameDefinitions.Select(definition => definition.Entrance!.Map!).Distinct().ToList();
        Assert.That(eventMaps.Where(map => !configuration.IsMiniGameOnlyMap(map)), Is.EqualTo(new[] { arena }));
        Assert.That(OxQuizArena.GetRegistrationMap(configuration), Is.EqualTo(GetMap(configuration, 0)));
        Assert.That(OxQuizArena.IsLeftInColiseum(configuration, new Character { CurrentMap = arena, PositionX = 63, PositionY = 163 }), Is.False);
        Assert.That(OxQuizArena.IsLeftInColiseum(configuration, new Character { CurrentMap = arena, PositionX = 184, PositionY = 197 }), Is.True);
        Assert.That(OxQuizArena.IsLeftInColiseum(configuration, new Character { CurrentMap = GetMap(configuration, 0), PositionX = 184, PositionY = 197 }), Is.False);
    }

    private static GameMapDefinition GetMap(GameConfiguration configuration, short number)
        => configuration.Maps.Single(map => map.Number == number && map.Discriminator == 0);

    private static bool IsOxQuiz(MiniGameDefinition definition) => definition.Type == MiniGameType.OxQuiz;

    private static bool IsGuard(MonsterSpawnArea spawn) => spawn.MonsterDefinition?.Number == GuardNumber;

    private static void AssertData(GameConfiguration configuration)
    {
        var definition = configuration.MiniGameDefinitions.Single(IsOxQuiz);
        var arena = GetMap(configuration, 6);
        var lorencia = GetMap(configuration, 0);
        Assert.That(definition.IsAvailable(), Is.True);
        Assert.That(definition.MinimumCharacterLevel, Is.EqualTo(300));
        Assert.That(definition.MinimumPlayerCount, Is.EqualTo(5));
        Assert.That(arena.MonsterSpawns.Count(IsGuard), Is.EqualTo(2));
        Assert.That(arena.ExitGates.Count(gate => gate == definition.Entrance), Is.EqualTo(1));
        Assert.That(definition.Entrance!.IsSpawnGate, Is.False);

        var guard = lorencia.MonsterSpawns.Single(IsGuard);
        Assert.That(new GameMapTerrain(lorencia).WalkMap[guard.X1, guard.Y1], Is.True);

        AssertColiseum(new GameMapTerrain(arena), definition.Entrance);
    }

    /// <summary>
    /// The places which the event uses must fit to the terrain of the map.
    /// </summary>
    private static void AssertColiseum(GameMapTerrain terrain, ExitGate entrance)
    {
        var allPoints = Enumerable.Range(0, 256).SelectMany(x => Enumerable.Range(0, 256).Select(y => new Point((byte)x, (byte)y))).ToList();
        bool IsWalkableSafezone(Point point) => terrain.WalkMap[point.X, point.Y] && terrain.SafezoneMap[point.X, point.Y];

        Assert.That(allPoints.Where(point => OxQuizArena.GetAnswer(point) is not null), Has.All.Matches<Point>(IsWalkableSafezone));
        Assert.That(allPoints.Where(point => point.X is >= 178 and <= 181 && point.Y is >= 179 and <= 200), Has.All.Matches<Point>(IsWalkableSafezone));
        Assert.That(entrance.GetPossibleLandingPoints(), Has.All.Matches<Point>(IsWalkableSafezone));

        var spectatorPoints = OxQuizArena.GetSpectatorPoints(terrain);
        Assert.That(spectatorPoints, Has.Count.GreaterThan(300));
        Assert.That(spectatorPoints, Has.All.Matches<Point>(IsWalkableSafezone));
        Assert.That(spectatorPoints, Has.None.Matches<Point>(OxQuizArena.IsOnBoard));

        // With a closed gate, there is no way between the board and the spectators.
        var gate = OxQuizArena.Gate;
        Assert.That(allPoints.Where(point => point.Y == gate.StartY && point.X is >= 154 and <= 206 && terrain.WalkMap[point.X, point.Y]).Select(point => point.X), Is.EqualTo(new[] { gate.StartX, gate.EndX }));
        for (var x = gate.StartX; x <= gate.EndX; x++)
        {
            terrain.ApplyTerrainAttribute(x, gate.StartY, TerrainAttributeType.Blocked, true);
        }

        var reachable = GetReachablePoints(terrain, new Point(180, 190));
        Assert.That(reachable, Has.All.Matches<Point>(OxQuizArena.IsOnBoard));
        Assert.That(reachable, Is.SupersetOf(allPoints.Where(point => OxQuizArena.GetAnswer(point) is not null)));
        Assert.That(GetReachablePoints(terrain, spectatorPoints[0]), Is.SupersetOf(spectatorPoints));
    }

    private static HashSet<Point> GetReachablePoints(GameMapTerrain terrain, Point start)
    {
        var result = new HashSet<Point> { start };
        var queue = new Queue<Point>(result);
        while (queue.TryDequeue(out var current))
        {
            for (var x = current.X - 1; x <= current.X + 1; x++)
            {
                for (var y = current.Y - 1; y <= current.Y + 1; y++)
                {
                    var next = new Point((byte)x, (byte)y);
                    if (x is >= 0 and < 256 && y is >= 0 and < 256 && terrain.WalkMap[x, y] && result.Add(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }
        }

        return result;
    }
}
