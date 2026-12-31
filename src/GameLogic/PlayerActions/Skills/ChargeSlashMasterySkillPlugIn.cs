// <copyright file="ChargeSlashMasterySkillPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles the charge slash mastery skill of the illusion knight class.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.ChargeSlashMasterySkillPlugIn_Name), Description = nameof(PlugInResources.ChargeSlashMasterySkillPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("4B58526D-68F0-437E-9096-969EFDA16162")]
public class ChargeSlashMasterySkillPlugIn : ChargeSlashSkillPlugIn
{
    /// <inheritdoc />
    public override short Key => 575;
}
