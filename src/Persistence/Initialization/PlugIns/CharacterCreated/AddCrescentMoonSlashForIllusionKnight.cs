// <copyright file="AddCrescentMoonSlashForIllusionKnight.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.PlugIns.CharacterCreated;

using System.Runtime.InteropServices;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Adds the crescent moon slash skill (active in castle siege) to a created illusion knight character.
/// </summary>
[Guid("ACF0899B-2F74-4F89-91EA-11B750BE37C3")]
[PlugIn]
[Display(Name = nameof(PlugInResources.AddCrescentMoonSlashForIllusionKnight_Name), Description = nameof(PlugInResources.AddCrescentMoonSlashForIllusionKnight_Description), ResourceType = typeof(PlugInResources))]
public class AddCrescentMoonSlashForIllusionKnight : AddInitialSkillPlugInBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddCrescentMoonSlashForIllusionKnight" /> class.
    /// </summary>
    public AddCrescentMoonSlashForIllusionKnight()
        : base((byte)CharacterClassNumber.IllusionKnight, (ushort)SkillNumber.CrescentMoonSlash)
    {
    }
}
