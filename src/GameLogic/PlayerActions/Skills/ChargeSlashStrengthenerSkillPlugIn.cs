// <copyright file="ChargeSlashStrengthenerSkillPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles the charge slash strengthener skill of the illusion knight class.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.ChargeSlashStrengthenerSkillPlugIn_Name), Description = nameof(PlugInResources.ChargeSlashStrengthenerSkillPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("A47FA55B-1624-403D-9676-A0CC0757737E")]
public class ChargeSlashStrengthenerSkillPlugIn : ChargeSlashSkillPlugIn
{
    /// <inheritdoc />
    public override short Key => 574;
}
