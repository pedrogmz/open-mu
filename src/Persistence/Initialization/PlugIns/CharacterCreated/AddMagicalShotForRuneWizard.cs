// <copyright file="AddMagicalShotForRuneWizard.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.PlugIns.CharacterCreated;

using System.Runtime.InteropServices;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Adds the magical shot skill to a created rune wizard character.
/// </summary>
[Guid("0AB27A63-6BAB-41DF-A967-30033BE63A13")]
[PlugIn]
[Display(Name = nameof(PlugInResources.AddMagicalShotForRuneWizard_Name), Description = nameof(PlugInResources.AddMagicalShotForRuneWizard_Description), ResourceType = typeof(PlugInResources))]
public class AddMagicalShotForRuneWizard : AddInitialSkillPlugInBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddMagicalShotForRuneWizard" /> class.
    /// </summary>
    public AddMagicalShotForRuneWizard()
        : base((byte)CharacterClassNumber.RuneWizard, (ushort)SkillNumber.MagicalShot)
    {
    }
}
