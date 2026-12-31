// <copyright file="IllusionAvatarTargetPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Makes the illusion avatar attack the target which its owner hit.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.IllusionAvatarTargetPlugIn_Name), Description = nameof(PlugInResources.IllusionAvatarTargetPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("E2B9D0C6-1D0D-4A8E-9C55-7C0A4F6B1D37")]
public class IllusionAvatarTargetPlugIn : IAttackerHitTargetPlugIn
{
    /// <inheritdoc />
    public ValueTask AttackerHitTargetAsync(IAttacker attacker, IAttackable target, HitInfo hitInfo, SkillEntry? skill)
    {
        if (attacker is Player { Summon: ({ IsAlive: true }, IllusionAvatarIntelligence intelligence) })
        {
            intelligence.AttackTargetOfOwner(target);
        }

        return ValueTask.CompletedTask;
    }
}
