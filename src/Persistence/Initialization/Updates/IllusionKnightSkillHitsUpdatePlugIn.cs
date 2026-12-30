// <copyright file="IllusionKnightSkillHitsUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update changes the skills of the illusion knight to hit in the area and as often as in season 22.
/// </summary>
[PlugIn]
[Display(Name = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.IllusionKnightSkillHitsUpdatePlugIn_Name), Description = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.IllusionKnightSkillHitsUpdatePlugIn_Description), ResourceType = typeof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources))]
[Guid("9862CD9B-BECC-44A6-B7D8-DF7FB5352ABB")]
public class IllusionKnightSkillHitsUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug-in name.
    /// </summary>
    internal const string PlugInName = "Hits of the illusion knight skills";

    /// <summary>
    /// The plug-in description.
    /// </summary>
    internal const string PlugInDescription = "This update changes Charge Slash, Wind Glaive, their master skills and Blade Storm to hit in the area and as often as in season 22. Skills whose settings were changed are left as they are.";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 30, 20, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    /// <remarks>
    /// The master skills are added by <see cref="AddNewSeasonClassMasterTreesUpdatePlugIn"/>.
    /// </remarks>
    public override IEnumerable<UpdateDependency> DependsOn =>
    [
        typeof(AddNewSeasonClassSkillsUpdatePlugIn).GUID,
        typeof(AddNewSeasonClassMasterTreesUpdatePlugIn).GUID,
    ];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        foreach (var skillNumber in IllusionKnightSkillHits.ChargeSlashSkills)
        {
            if (FindSkill(skillNumber) is { NumberOfHitsPerAttack: <= 1 } skill)
            {
                skill.NumberOfHitsPerAttack = IllusionKnightSkillHits.ChargeSlashHits;
            }
        }

        foreach (var skillNumber in IllusionKnightSkillHits.AreaSkills)
        {
            if (FindSkill(skillNumber)?.AreaSkillSettings is { } settings
                && IllusionKnightSkillHits.AreFormerSettings(skillNumber, settings))
            {
                IllusionKnightSkillHits.Apply(skillNumber, settings);
            }
        }

        return ValueTask.CompletedTask;

        Skill? FindSkill(SkillNumber number) => gameConfiguration.Skills.FirstOrDefault(skill => skill.Number == (short)number);
    }
}
