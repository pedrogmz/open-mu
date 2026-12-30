// <copyright file="IllusionAvatarUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.Skills;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update changes the Illusion Avatar skill to summon a copy of the player, as in season 22.
/// </summary>
[PlugIn]
[Display(Name = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.IllusionAvatarUpdatePlugIn_Name), Description = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.IllusionAvatarUpdatePlugIn_Description), ResourceType = typeof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources))]
[Guid("3E1B7F52-6A0C-4C5D-9D21-0F8C6A9E4B18")]
public class IllusionAvatarUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug-in name.
    /// </summary>
    internal const string PlugInName = "Copy of the illusion avatar skill";

    /// <summary>
    /// The plug-in description.
    /// </summary>
    internal const string PlugInDescription = "This update adds the monster of the Illusion Avatar skill and changes the skill to summon it, as in season 22. Skills whose settings were changed are left as they are.";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 31, 1, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    /// <remarks>
    /// The skills are added by these updates.
    /// </remarks>
    public override IEnumerable<UpdateDependency> DependsOn =>
    [
        typeof(AddNewSeasonClassSkillsUpdatePlugIn).GUID,
        typeof(AddNewSeasonClassMasterTreesUpdatePlugIn).GUID,
    ];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        if (gameConfiguration.Monsters.All(monster => monster.Number != IllusionAvatar.MonsterNumber))
        {
            IllusionAvatar.CreateMonster(context, gameConfiguration);
        }

        foreach (var skillNumber in new[] { SkillNumber.IllusionAvatar, SkillNumber.IllusionAvatarStrengthener })
        {
            if (FindSkill(skillNumber) is { SkillType: SkillType.DirectHit } skill)
            {
                skill.SkillType = SkillType.SummonMonster;
            }
        }

        if (FindSkill(SkillNumber.IllusionAvatarStrengthener)?.MasterDefinition is { ValueFormula: SkillsInitializer.Formula883 } masterDefinition)
        {
            masterDefinition.ValueFormula = IllusionAvatar.AttackRangeFormula;
            masterDefinition.DisplayValueFormula = IllusionAvatar.AttackRangeFormula;
        }

        return ValueTask.CompletedTask;

        Skill? FindSkill(SkillNumber number) => gameConfiguration.Skills.FirstOrDefault(skill => skill.Number == (short)number);
    }
}
