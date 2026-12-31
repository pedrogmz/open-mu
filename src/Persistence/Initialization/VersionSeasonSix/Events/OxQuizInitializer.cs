// <copyright file="OxQuizInitializer.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Events;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;

/// <summary>
/// The initializer for the OX event. It only adds what doesn't exist yet, so it can also be used by an update.
/// </summary>
internal class OxQuizInitializer : InitializerBase
{
    /// <summary>
    /// The number of the Arena Guard, who registers the players in Lorencia and presents the event in the arena.
    /// </summary>
    internal const short GuardNumber = 239;

    /// <summary>
    /// The number of the guard in Lorencia, which is unique within the spawns of the map.
    /// </summary>
    private const short LorenciaSpawnNumber = 28;

    /// <summary>
    /// The number of the guard in the arena, which is unique within the spawns of the map.
    /// </summary>
    private const short ArenaSpawnNumber = 4;

    /// <summary>
    /// Initializes a new instance of the <see cref="OxQuizInitializer" /> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public OxQuizInitializer(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc />
    public override void Initialize()
    {
        if (this.GameConfiguration.Maps.FirstOrDefault(map => map is { Number: Arena.Number, Discriminator: 0 }) is not { } arena
            || this.GameConfiguration.Maps.FirstOrDefault(map => map is { Number: Lorencia.Number, Discriminator: 0 }) is not { } lorencia
            || this.GameConfiguration.Monsters.FirstOrDefault(monster => monster.Number == GuardNumber) is not { } guard)
        {
            return;
        }

        this.AddGuard(lorencia, LorenciaSpawnNumber, guard, 130, 130, Direction.SouthEast);
        this.AddGuard(arena, ArenaSpawnNumber, guard, 180, 209, Direction.SouthWest);
        this.AddDefinition(this.AddEntrance(arena));
    }

    private void AddGuard(GameMapDefinition map, short number, MonsterDefinition guard, byte x, byte y, Direction direction)
    {
        var id = GuidHelper.CreateGuid<MonsterSpawnArea>(map.Number, number);
        if (map.MonsterSpawns.Any(spawn => spawn.GetId() == id))
        {
            return;
        }

        var spawn = this.Context.CreateNew<MonsterSpawnArea>();
        spawn.SetGuid(map.Number, number);
        spawn.GameMap = map;
        spawn.MonsterDefinition = guard;
        spawn.Quantity = 1;
        spawn.Direction = direction;
        spawn.SpawnTrigger = SpawnTrigger.Automatic;
        spawn.X1 = x;
        spawn.X2 = x;
        spawn.Y1 = y;
        spawn.Y2 = y;
        map.MonsterSpawns.Add(spawn);
    }

    /// <summary>
    /// Adds the entrance, which is located in front of the gate of the board.
    /// </summary>
    private ExitGate AddEntrance(GameMapDefinition arena)
    {
        const byte left = 172;
        const byte bottom = 168;
        if (arena.ExitGates.FirstOrDefault(gate => gate is { X1: left, Y1: bottom }) is { } existingGate)
        {
            return existingGate;
        }

        var entrance = this.Context.CreateNew<ExitGate>();
        entrance.Map = arena;
        entrance.X1 = left;
        entrance.Y1 = bottom;
        entrance.X2 = 187;
        entrance.Y2 = 173;
        arena.ExitGates.Add(entrance);
        return entrance;
    }

    private void AddDefinition(ExitGate entrance)
    {
        if (this.GameConfiguration.MiniGameDefinitions.Any(existing => existing.Type == MiniGameType.OxQuiz))
        {
            return;
        }

        var definition = this.Context.CreateNew<MiniGameDefinition>();
        definition.SetGuid((short)MiniGameType.OxQuiz, 1);
        this.GameConfiguration.MiniGameDefinitions.Add(definition);
        definition.Name = LocalizedString.FromResource(() => MiniGameNames.OxQuiz);
        definition.Description = LocalizedString.FromResource(() => MiniGameDescriptions.EventDefinitionForTheOxEvent);
        definition.Type = MiniGameType.OxQuiz;
        definition.GameLevel = 1;
        definition.IntroducedIn = GameVersion.Season6Episode3;
        definition.EnterDuration = TimeSpan.FromMinutes(5);

        // It's just an upper limit; the event ends after the last question.
        definition.GameDuration = TimeSpan.FromHours(1);
        definition.ExitDuration = TimeSpan.FromMinutes(1);
        definition.MinimumPlayerCount = 5;
        definition.MaximumPlayerCount = 100;
        definition.MinimumCharacterLevel = 300;
        definition.MaximumCharacterLevel = 400;
        definition.MinimumSpecialCharacterLevel = 300;
        definition.MaximumSpecialCharacterLevel = 400;
        definition.Entrance = entrance;
        definition.MapCreationPolicy = MiniGameMapCreationPolicy.Shared;
        definition.SaveRankingStatistics = false;
        definition.ArePlayerKillersAllowedToEnter = true;
        definition.AllowParty = true;
    }
}
