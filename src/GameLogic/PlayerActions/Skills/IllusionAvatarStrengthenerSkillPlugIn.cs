// <copyright file="IllusionAvatarStrengthenerSkillPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles the illusion avatar strengthener master skill of the illusion knight class. The avatar attacks from farther away.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.IllusionAvatarStrengthenerSkillPlugIn_Name), Description = nameof(PlugInResources.IllusionAvatarStrengthenerSkillPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("6C0E5C0D-9B0F-4C0B-A7B7-5B1E94D7C595")]
public class IllusionAvatarStrengthenerSkillPlugIn : IllusionAvatarSkillPlugIn
{
    /// <inheritdoc />
    public override short Key => 595;
}
