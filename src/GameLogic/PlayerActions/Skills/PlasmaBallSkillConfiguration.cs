// <copyright file="PlasmaBallSkillConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

/// <summary>
/// The configuration of the <see cref="PlasmaBallSkillPlugIn"/>. The default values are the ones of season 22.
/// </summary>
/// <remarks>
/// The game client shows the ball with the default speed and distance; other values here don't move the shown ball.
/// </remarks>
public class PlasmaBallSkillConfiguration
{
    /// <summary>
    /// Gets or sets the distance to the caster at which the ball appears, in tiles.
    /// </summary>
    public float StartDistance { get; set; } = 1;

    /// <summary>
    /// Gets or sets the way of the ball, in tiles. It vanishes at the end of it.
    /// </summary>
    public float TravelDistance { get; set; } = 4;

    /// <summary>
    /// Gets or sets how many tiles the ball moves per second.
    /// </summary>
    public float TilesPerSecond { get; set; } = 0.5f;

    /// <summary>
    /// Gets or sets the time between two strikes of the ball.
    /// </summary>
    public TimeSpan StrikeInterval { get; set; } = TimeSpan.FromMilliseconds(500);

    /// <summary>
    /// Gets or sets the distance to the ball in which targets are struck, in tiles.
    /// </summary>
    public float StrikeRange { get; set; } = 4;

    /// <summary>
    /// Gets or sets the maximum number of targets per strike. The nearest ones are struck.
    /// </summary>
    public int MaximumTargetsPerStrike { get; set; } = 5;

    /// <summary>
    /// Gets or sets the time after which a player can cast the next ball.
    /// </summary>
    public TimeSpan Cooldown { get; set; } = TimeSpan.FromSeconds(4);
}
