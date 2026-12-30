// <copyright file="RuneWizardAreaSkillHitsUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update changes the area skills of the rune wizard to hit in the area and as often as in season 22.
/// </summary>
[PlugIn]
[Display(Name = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.RuneWizardAreaSkillHitsUpdatePlugIn_Name), Description = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.RuneWizardAreaSkillHitsUpdatePlugIn_Description), ResourceType = typeof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources))]
[Guid("D3A5B8E1-47C2-4F96-8E0D-9B1C6A7F2E35")]
public class RuneWizardAreaSkillHitsUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug-in name.
    /// </summary>
    internal const string PlugInName = "Hits of the rune wizard skills";

    /// <summary>
    /// The plug-in description.
    /// </summary>
    internal const string PlugInDescription = "This update changes Lightning Storm, Runic Spear with its strengthener and Rune Phrase to hit in the area and as often as in season 22. Skills whose area settings were changed are left as they are.";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    /// <remarks>
    /// The strengthener of Runic Spear is added by <see cref="AddNewSeasonClassMasterTreesUpdatePlugIn"/>.
    /// </remarks>
    public override IEnumerable<UpdateDependency> DependsOn =>
    [
        typeof(AddNewSeasonClassSkillsUpdatePlugIn).GUID,
        typeof(AddNewSeasonClassMasterTreesUpdatePlugIn).GUID,
    ];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        foreach (var skillNumber in RuneWizardAreaSkills.SkillNumbers)
        {
            if (gameConfiguration.Skills.FirstOrDefault(skill => skill.Number == (short)skillNumber)?.AreaSkillSettings is { } settings
                && RuneWizardAreaSkills.AreFormerSettings(settings))
            {
                RuneWizardAreaSkills.Apply(skillNumber, settings);
            }
        }

        return ValueTask.CompletedTask;
    }
}
