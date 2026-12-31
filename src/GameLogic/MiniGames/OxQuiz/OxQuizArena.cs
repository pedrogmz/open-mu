// <copyright file="OxQuizArena.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using MUnique.OpenMU.Pathfinding;

/// <summary>
/// The places of the OX coliseum, which is located in the right half of the arena map.
/// </summary>
internal static class OxQuizArena
{
    private const byte BoardLeft = 154;
    private const byte BoardRight = 206;
    private const byte BoardBottom = 177;
    private const byte BoardTop = 203;

    private const byte SurroundingLeft = 146;
    private const byte SurroundingRight = 213;
    private const byte SurroundingBottom = 167;

    private const byte FieldBottom = 179;
    private const byte FieldTop = 200;

    /// <summary>
    /// Gets the area of the gate in the fence of the board. These are exactly the tiles which are walkable while it's open.
    /// </summary>
    internal static (byte StartX, byte StartY, byte EndX, byte EndY) Gate => (179, 176, 180, 176);

    /// <summary>
    /// Determines whether the point is on the board, inside of the fence.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <returns><c>true</c>, if it's on the board.</returns>
    internal static bool IsOnBoard(Point point)
        => point.X is >= BoardLeft and <= BoardRight && point.Y is >= BoardBottom and <= BoardTop;

    /// <summary>
    /// Gets the map on which the players register for the event, and to which they return.
    /// </summary>
    /// <param name="configuration">The game configuration.</param>
    /// <returns>The map; or <c>null</c>, if there is no guard outside of the event map.</returns>
    internal static GameMapDefinition? GetRegistrationMap(GameConfiguration configuration)
    {
        var eventMap = GetEventMap(configuration);
        return configuration.Maps
            .Where(map => map.IsActive && !Equals(map, eventMap))
            .OrderBy(map => map.Number)
            .FirstOrDefault(map => map.MonsterSpawns.Any(spawn => spawn.MonsterDefinition?.Number == OxQuizRegistrationPlugIn.ArenaGuardNumber));
    }

    /// <summary>
    /// Determines whether the character was saved in the coliseum, e.g. because it lost the connection during the event.
    /// Outside of the event, nobody is supposed to be there.
    /// </summary>
    /// <param name="configuration">The game configuration.</param>
    /// <param name="character">The character.</param>
    /// <returns><c>true</c>, if it's in the coliseum.</returns>
    internal static bool IsLeftInColiseum(GameConfiguration configuration, Character character)
        => character.CurrentMap is { } map
           && Equals(map, GetEventMap(configuration))
           && character.PositionX is >= SurroundingLeft and <= SurroundingRight
           && character.PositionY >= SurroundingBottom;

    /// <summary>
    /// Gets the answer which a player gives by standing at the point.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <returns><c>true</c> for the O field, <c>false</c> for the X field, and <c>null</c> for everywhere else, e.g. the strip between the fields.</returns>
    internal static bool? GetAnswer(Point point)
    {
        if (point.Y is < FieldBottom or > FieldTop)
        {
            return null;
        }

        return point.X switch
        {
            >= 156 and <= 177 => true,
            >= 182 and <= 203 => false,
            _ => null,
        };
    }

    /// <summary>
    /// Gets a random point on the strip between the fields, where the contestants start.
    /// </summary>
    /// <returns>The point.</returns>
    internal static Point GetRandomStartPoint()
        => new((byte)Rand.NextInt(178, 182), (byte)Rand.NextInt(FieldBottom, FieldTop + 1));

    /// <summary>
    /// Gets the walkable points around the fence, where the eliminated players watch the rest of the event.
    /// </summary>
    /// <param name="terrain">The terrain of the map.</param>
    /// <returns>The points.</returns>
    internal static IReadOnlyList<Point> GetSpectatorPoints(GameMapTerrain terrain)
    {
        var result = new List<Point>();
        for (var x = SurroundingLeft; x <= SurroundingRight; x++)
        {
            for (var y = SurroundingBottom; y <= BoardTop; y++)
            {
                var isNextToFence = x is >= BoardLeft - 2 and <= BoardRight + 2 && y >= BoardBottom - 2;
                if (!isNextToFence && terrain.WalkMap[x, y])
                {
                    result.Add(new Point(x, y));
                }
            }
        }

        return result;
    }

    private static GameMapDefinition? GetEventMap(GameConfiguration configuration)
        => configuration.MiniGameDefinitions?.FirstOrDefault(definition => definition.Type == MiniGameType.OxQuiz)?.Entrance?.Map;
}
