// <copyright file="IShowChainLightningPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Views.World;

/// <summary>
/// Interface of a view whose implementation informs about the targets of a skill whose effect is shown at each of them,
/// such as chain lightning.
/// </summary>
public interface IShowChainLightningPlugIn : IViewPlugIn
{
    /// <summary>
    /// Shows the effect of the skill at its targets.
    /// </summary>
    /// <param name="attacker">The attacker.</param>
    /// <param name="skill">The skill.</param>
    /// <param name="targets">The targets, in the order in which the effect reaches them.</param>
    ValueTask ShowLightningChainAnimationAsync(IAttacker attacker, Skill skill, IReadOnlyCollection<IAttackable> targets);
}