// <copyright file="UnlockGrowLancerAtLevel200.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.UnlockCharacterClass;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Unlocks the Grow Lancer character class as soon as the first character of an account reaches level 200.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.UnlockGrowLancerAtLevel200_Name), Description = nameof(PlugInResources.UnlockGrowLancerAtLevel200_Description), ResourceType = typeof(PlugInResources))]
[Guid("B5E0C3A1-7D2F-4E96-9C48-1F6A2B8D0E73")]
public class UnlockGrowLancerAtLevel200 : UnlockCharacterAtLevelBase
{
    private const byte ClassNumber = 28;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnlockGrowLancerAtLevel200"/> class.
    /// </summary>
    public UnlockGrowLancerAtLevel200()
        : base(ClassNumber, 200, "Grow Lancer")
    {
    }
}
