// <copyright file="PlayerKillPenaltyExemptionArgs.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns;

/// <summary>
/// The event args of the <see cref="IPlayerKillPenaltyExemptionPlugIn"/>.
/// </summary>
public class PlayerKillPenaltyExemptionArgs
{
    /// <summary>
    /// Gets or sets a value indicating whether the attacks and kills are exempted from the player killer penalty.
    /// </summary>
    public bool IsExempted { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the defender can be hit by the area skills of the attacker,
    /// like the enemy in a guild war.
    /// </summary>
    public bool IsAreaSkillTarget { get; set; }
}
