// <copyright file="MagicArrowSkillConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

/// <summary>
/// The configuration of the <see cref="MagicArrowSkillPlugIn"/>. The default values are the ones of the magic arrow of season 22.
/// </summary>
/// <remarks>
/// The game client shows the default number of arrows of each skill; another number here doesn't change the shown ones.
/// </remarks>
public class MagicArrowSkillConfiguration
{
    /// <summary>
    /// Gets or sets the number of arrows which are shot one after another.
    /// </summary>
    public int ArrowCount { get; set; } = 3;

    /// <summary>
    /// Gets or sets how often an arrow hits each of its targets.
    /// </summary>
    public int HitsPerArrow { get; set; } = 1;

    /// <summary>
    /// Gets or sets the maximum number of targets of an arrow: the aimed one and others at the same place.
    /// </summary>
    public int MaximumTargetsPerArrow { get; set; } = 4;
}
