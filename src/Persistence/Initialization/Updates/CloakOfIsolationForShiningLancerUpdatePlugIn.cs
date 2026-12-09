// <copyright file="CloakOfIsolationForShiningLancerUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Gives the Cloak of Isolation (12,421) to the Shining Lancer instead of the Fist Master.
/// </summary>
/// <remarks>
/// The Cloak of Isolation is the fourth cloak of the Grow Lancer. When the fourth wings were added, the Grow Lancer
/// didn't exist yet, so it became a second cloak of the Fist Master. Equipped cloaks stay where they are.
/// </remarks>
[PlugIn]
[Display(Name = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.CloakOfIsolationForShiningLancerUpdatePlugIn_Name), Description = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.CloakOfIsolationForShiningLancerUpdatePlugIn_Description), ResourceType = typeof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources))]
[Guid("AE416D1C-82B0-4C13-ACAD-B356DD4E97D9")]
public class CloakOfIsolationForShiningLancerUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug-in name.
    /// </summary>
    internal const string PlugInName = "Cloak of Isolation for the Shining Lancer";

    /// <summary>
    /// The plug-in description.
    /// </summary>
    internal const string PlugInDescription = "This update gives the Cloak of Isolation to the Shining Lancer instead of the Fist Master.";

    private const byte WingsGroup = 12;

    private const short CloakOfIsolationNumber = 421;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    /// <remarks>
    /// The cloak is added by <see cref="AddFourthWingsUpdatePlugIn"/>, and the Shining Lancer by
    /// <see cref="AddNewSeasonClassesUpdatePlugIn"/>.
    /// </remarks>
    public override IEnumerable<UpdateDependency> DependsOn =>
    [
        typeof(AddFourthWingsUpdatePlugIn).GUID,
        typeof(AddNewSeasonClassesUpdatePlugIn).GUID,
    ];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        if (gameConfiguration.Items.FirstOrDefault(item => item.Group == WingsGroup && item.Number == CloakOfIsolationNumber) is not { } cloak)
        {
            return ValueTask.CompletedTask;
        }

        if (cloak.QualifiedCharacters.FirstOrDefault(characterClass => characterClass.Number == (byte)CharacterClassNumber.FistMaster) is { } fistMaster)
        {
            cloak.QualifiedCharacters.Remove(fistMaster);
        }

        foreach (var shiningLancer in gameConfiguration.DetermineCharacterClasses(CharacterClasses.ShiningLancer, ignoreMissing: true))
        {
            if (!cloak.QualifiedCharacters.Contains(shiningLancer))
            {
                cloak.QualifiedCharacters.Add(shiningLancer);
            }
        }

        return ValueTask.CompletedTask;
    }
}
