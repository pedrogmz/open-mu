// <copyright file="AddLanceForRuneWizard.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.PlugIns.CharacterCreated;

using System.Runtime.InteropServices;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Adds the Lance skill to a created rune wizard character.
/// </summary>
[Guid("7438751B-C43B-4AFE-ABC2-CD5F75CC3F70")]
[PlugIn]
[Display(Name = nameof(PlugInResources.AddLanceForRuneWizard_Name), Description = nameof(PlugInResources.AddLanceForRuneWizard_Description), ResourceType = typeof(PlugInResources))]
public class AddLanceForRuneWizard : AddInitialSkillPlugInBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddLanceForRuneWizard" /> class.
    /// </summary>
    public AddLanceForRuneWizard()
        : base((byte)CharacterClassNumber.RuneWizard, (ushort)SkillNumber.Lance)
    {
    }
}
