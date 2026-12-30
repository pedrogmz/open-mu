// <copyright file="MagicArrowMasterySkillPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Skills;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles the magic arrow mastery skill of the rune wizard class.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.MagicArrowMasterySkillPlugIn_Name), Description = nameof(PlugInResources.MagicArrowMasterySkillPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("91F4C7D8-0A6B-4E25-A3D9-5C8B2F1E6073")]
public class MagicArrowMasterySkillPlugIn : MagicArrowSkillPlugIn
{
    /// <inheritdoc />
    public override short Key => 563;

    /// <inheritdoc />
    public override object CreateDefaultConfig() => new MagicArrowSkillConfiguration { ArrowCount = 4, HitsPerArrow = 2 };
}
