// <copyright file="UnlockIllusionKnightAtLevel1.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.UnlockCharacterClass;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Unlocks the Illusion Knight character class as soon as the first character of an account reaches level 1.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.UnlockIllusionKnightAtLevel1_Name), Description = nameof(PlugInResources.UnlockIllusionKnightAtLevel1_Description), ResourceType = typeof(PlugInResources))]
[Guid("E7F19B32-6C4A-4D0B-A3E5-2B8D7C1F9064")]
public class UnlockIllusionKnightAtLevel1 : UnlockCharacterAtLevelBase
{
    private const byte ClassNumber = 36;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnlockIllusionKnightAtLevel1"/> class.
    /// </summary>
    public UnlockIllusionKnightAtLevel1()
        : base(ClassNumber, 1, "Illusion Knight")
    {
    }
}
