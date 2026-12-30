// <copyright file="SkillsInitializer.NewSeasonClasses.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;

/// <summary>
/// The skills of the classes of later seasons: grow lancer, rune wizard and illusion knight.
/// </summary>
/// <remarks>
/// The values (damage, range, consumption and requirements) are based on the skill data of season 22.
/// The skills use the existing skill types of OpenMU; class specific mechanics of later seasons,
/// like the "rage" and "retaliation" attack power of the grow lancer, are not part of this.
/// Their numbers above 299 in season 22 don't fit into the skill table of the season 6 client,
/// so they got free numbers below the master skills.
/// </remarks>
internal partial class SkillsInitializer
{
    /// <summary>
    /// Adds the skills of the classes of later seasons to an existing configuration, if they don't exist yet.
    /// </summary>
    /// <returns>The added skills.</returns>
    internal IReadOnlyList<Skill> AddNewSeasonClassSkills()
    {
        if (this.GameConfiguration.Skills.Any(skill => skill.Number == (short)SkillNumber.SpinStep))
        {
            return [];
        }

        var existingSkills = this.GameConfiguration.Skills.ToHashSet();
        this.CreateNewSeasonClassSkills();
        return this.GameConfiguration.Skills.Where(skill => !existingSkills.Contains(skill)).ToList();
    }

    private void CreateNewSeasonClassSkills()
    {
        // Grow Lancer
        this.CreateSkill(SkillNumber.Clash, LocalizedString.FromResource(() => SkillNames.Clash), CharacterClasses.AllGrowLancers, DamageType.Physical, 50, 6, 50, 50);
        this.CreateSkill(SkillNumber.SpinStep, LocalizedString.FromResource(() => SkillNames.SpinStep), CharacterClasses.AllGrowLancers, DamageType.Physical, 100, 2, manaConsumption: 12, levelRequirement: 83, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddAreaSkillSettings(SkillNumber.SpinStep, false, 0, 0, 0, effectRange: 2);
        this.CreateSkill(SkillNumber.MagicPin, LocalizedString.FromResource(() => SkillNames.MagicPin), CharacterClasses.AllGrowLancers, DamageType.Physical, 80, 2, 3, 5, levelRequirement: 30, hitsPerAttack: 3);
        this.CreateSkill(SkillNumber.HarshStrike, LocalizedString.FromResource(() => SkillNames.HarshStrike), CharacterClasses.AllGrowLancers, DamageType.Physical, 100, 3, manaConsumption: 12, levelRequirement: 74, hitsPerAttack: 2);
        this.CreateSkill(SkillNumber.ShiningPeak, LocalizedString.FromResource(() => SkillNames.ShiningPeak), CharacterClasses.AllGrowLancers, DamageType.Physical, 50, 4, 5, 8, levelRequirement: 92, skillType: SkillType.AreaSkillExplicitTarget, hitsPerAttack: 3);
        this.CreateSkill(SkillNumber.Breche, LocalizedString.FromResource(() => SkillNames.Breche), CharacterClasses.AllGrowLancers, DamageType.Physical, 230, 5, 6, 15, levelRequirement: 300, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddAreaSkillSettings(SkillNumber.Breche, true, 1.5f, 2f, 5f);
        this.CreateSkill(SkillNumber.Oversting, LocalizedString.FromResource(() => SkillNames.Oversting), CharacterClasses.ShiningLancer, DamageType.Physical, 320, 6, 12, 25, levelRequirement: 300, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddAreaSkillSettings(SkillNumber.Oversting, true, 1.5f, 2f, 6f);
        this.CreateSkill(SkillNumber.WildBreath, LocalizedString.FromResource(() => SkillNames.WildBreath), CharacterClasses.ShiningLancer, DamageType.Physical, 320, 6, 18, 35, levelRequirement: 300, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddAreaSkillSettings(SkillNumber.WildBreath, true, 2f, 3f, 6f);

        // Rune Wizard
        this.CreateSkill(SkillNumber.MagicalShot, LocalizedString.FromResource(() => SkillNames.MagicalShot), CharacterClasses.AllRuneWizards, DamageType.Wizardry, 30, 6, manaConsumption: 1, levelRequirement: 2);
        this.CreateSkill(SkillNumber.MagicArrow, LocalizedString.FromResource(() => SkillNames.MagicArrow), CharacterClasses.AllRuneWizards, DamageType.Wizardry, 10, 8, manaConsumption: 5, levelRequirement: 50, energyRequirement: 60);
        this.CreateSkill(SkillNumber.PlasmaBall, LocalizedString.FromResource(() => SkillNames.PlasmaBall), CharacterClasses.AllRuneWizards, DamageType.Wizardry, 40, 8, 35, 120, levelRequirement: 130, energyRequirement: 300, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddAreaSkillSettings(SkillNumber.PlasmaBall, true, 1.5f, 1.5f, 8f, useDeferredHits: true, delayPerOneDistance: TimeSpan.FromMilliseconds(10));
        this.CreateSkill(SkillNumber.RunicSpear, LocalizedString.FromResource(() => SkillNames.RunicSpear), CharacterClasses.RuneSpellMasterAndGrandRuneMaster, DamageType.Wizardry, 20, 7, manaConsumption: 15, levelRequirement: 140, energyRequirement: 600, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddRuneWizardAreaSkillSettings(SkillNumber.RunicSpear);
        this.CreateSkill(SkillNumber.LightningStorm, LocalizedString.FromResource(() => SkillNames.LightningStorm), CharacterClasses.GrandRuneMaster, DamageType.Wizardry, 300, 8, 7, 80, levelRequirement: 160, energyRequirement: 1080, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddRuneWizardAreaSkillSettings(SkillNumber.LightningStorm);
        this.CreateSkill(SkillNumber.RunePhrase, LocalizedString.FromResource(() => SkillNames.RunePhrase), CharacterClasses.GrandRuneMaster, DamageType.Wizardry, 160, 7, 5, 70, levelRequirement: 160, energyRequirement: 1180, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddRuneWizardAreaSkillSettings(SkillNumber.RunePhrase);

        // Illusion Knight
        this.CreateSkill(SkillNumber.ChargeSlash, LocalizedString.FromResource(() => SkillNames.ChargeSlash), CharacterClasses.AllIllusionKnights, DamageType.Physical, 80, 6, manaConsumption: 3, levelRequirement: 25, movesToTarget: true, hitsPerAttack: IllusionKnightSkillHits.ChargeSlashHits);
        this.CreateSkill(SkillNumber.WindGlaive, LocalizedString.FromResource(() => SkillNames.WindGlaive), CharacterClasses.AllIllusionKnights, DamageType.Physical, 150, 5, manaConsumption: 6, levelRequirement: 45, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddIllusionKnightAreaSkillSettings(SkillNumber.WindGlaive);
        this.CreateSkill(SkillNumber.BladeStorm, LocalizedString.FromResource(() => SkillNames.BladeStorm), CharacterClasses.IllusionMaster, DamageType.Physical, 220, 6, 10, 10, levelRequirement: 160, skillType: SkillType.AreaSkillAutomaticHits);
        this.AddIllusionKnightAreaSkillSettings(SkillNumber.BladeStorm);
    }

    private void AddRuneWizardAreaSkillSettings(SkillNumber skillNumber)
    {
        this.AddAreaSkillSettings(skillNumber, false, default, default, default);
        RuneWizardAreaSkills.Apply(skillNumber, this.GameConfiguration.Skills.First(s => s.Number == (short)skillNumber).AreaSkillSettings!);
    }

    private void AddIllusionKnightAreaSkillSettings(SkillNumber skillNumber)
    {
        this.AddAreaSkillSettings(skillNumber, false, default, default, default);
        IllusionKnightSkillHits.Apply(skillNumber, this.GameConfiguration.Skills.First(s => s.Number == (short)skillNumber).AreaSkillSettings!);
    }
}
