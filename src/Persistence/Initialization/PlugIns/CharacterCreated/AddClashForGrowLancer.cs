// <copyright file="AddClashForGrowLancer.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.PlugIns.CharacterCreated;

using System.Runtime.InteropServices;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Adds the clash skill to a created grow lancer character.
/// </summary>
[Guid("A98D8D4E-405E-45F6-9855-4F13E657569A")]
[PlugIn]
[Display(Name = nameof(PlugInResources.AddClashForGrowLancer_Name), Description = nameof(PlugInResources.AddClashForGrowLancer_Description), ResourceType = typeof(PlugInResources))]
public class AddClashForGrowLancer : AddInitialSkillPlugInBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddClashForGrowLancer" /> class.
    /// </summary>
    public AddClashForGrowLancer()
        : base((byte)CharacterClassNumber.GrowLancer, (ushort)SkillNumber.Clash)
    {
    }
}
