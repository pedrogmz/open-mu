// <copyright file="MagicArrowStrengthenerSkillPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles the magic arrow strengthener skill of the rune wizard class.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MagicArrowStrengthenerSkillPlugIn_Name), Description = nameof(PlugInResources.MagicArrowStrengthenerSkillPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("2E9A6B1C-8D34-4A7F-B1C5-3F6D0E7B9A52")]
public class MagicArrowStrengthenerSkillPlugIn : MagicArrowSkillPlugIn
{
    /// <inheritdoc />
    public override short Key => 562;
}
