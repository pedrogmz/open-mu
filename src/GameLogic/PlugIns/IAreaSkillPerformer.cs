// <copyright file="IAreaSkillPerformer.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns;

using System.Runtime.InteropServices;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// A plugin interface for area skills which determine and hit their targets on their own, for example over a longer time,
/// instead of hitting the targets which are in the area when the skill is cast.
/// The key is the skill number.
/// </summary>
[Guid("5D7C1F0E-3B7D-4C39-9E0B-6A1C5B2E8F47")]
[PlugInPoint("Area skill performers", "Is called to perform the hits of an area skill which hits its targets on its own.")]
public interface IAreaSkillPerformer : IStrategyPlugIn<short>
{
    /// <summary>
    /// Determines whether the player can perform the skill now. It's asked before the player pays for the skill.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <returns><c>true</c>, if the player can perform the skill; otherwise, <c>false</c>.</returns>
    bool CanPerform(Player player);

    /// <summary>
    /// Performs the skill. It returns after the skill started; later hits happen in the background.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="skillEntry">The skill entry.</param>
    /// <param name="targetAreaCenter">The point which the player aimed at.</param>
    /// <param name="rotation">The rotation in which the player is looking.</param>
    ValueTask PerformAsync(Player player, SkillEntry skillEntry, Point targetAreaCenter, byte rotation);
}
