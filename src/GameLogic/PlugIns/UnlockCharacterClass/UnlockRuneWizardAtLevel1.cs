// <copyright file="UnlockRuneWizardAtLevel1.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.UnlockCharacterClass;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Unlocks the Rune Wizard character class as soon as the first character of an account reaches level 1.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.UnlockRuneWizardAtLevel1_Name), Description = nameof(PlugInResources.UnlockRuneWizardAtLevel1_Description), ResourceType = typeof(PlugInResources))]
[Guid("D2A4F7C9-3B1E-4A85-B6D0-8E5C9F27A146")]
public class UnlockRuneWizardAtLevel1 : UnlockCharacterAtLevelBase
{
    private const byte ClassNumber = 32;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnlockRuneWizardAtLevel1"/> class.
    /// </summary>
    public UnlockRuneWizardAtLevel1()
        : base(ClassNumber, 1, "Rune Wizard")
    {
    }
}
