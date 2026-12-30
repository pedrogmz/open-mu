// <copyright file="SkillsInitializer.NewSeasonClassMasterTrees.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;

/// <summary>
/// The buff skills and the master skill trees of the classes of later seasons: shining lancer, grand rune master and illusion master.
/// </summary>
/// <remarks>
/// <para>
/// In season 22 the master trees of these classes have nine ranks. Like the trees of the other classes of season 6,
/// they have five ranks here: the common skills of season 6, the master skills of season 6 which they share with the
/// blade master and grand master, and their own strengtheners and masteries. Their own master skills have numbers of
/// the master skill range of season 6 (300 to 608), which are not used there.
/// </para>
/// <para>
/// The values are based on the master tree and skill data of season 22. Mechanics which OpenMU doesn't have are left out:
/// the strengthener and mastery of the 'Circle Shield' of the grow lancer, the rune mace nodes of the rune wizard and
/// the elemental defense of the common tree.
/// The masteries of attack skills, which add a chance of a class mechanic in season 22, keep the damage bonus of their strengthener.
/// </para>
/// </remarks>
internal partial class SkillsInitializer
{
    private const string FormulaWeaponMastery = "((level ^ 3) - (105 * (level ^ 2)) + (3675 * level) + 1615) / 900";
    private const string FormulaIllusionKnightStrengthener = "(-0.00113063 * (level ^ 3)) + (0.0764305 * (level ^ 2)) + (1.35375 * level) + 1.91853";
    private const string FormulaBladeStrengthener = "(-0.00542911 * (level ^ 3)) + (0.367006 * (level ^ 2)) + (6.50046 * level) + 11.2539";
    private const string FormulaBladeMastery = "(1.23367 + (((((level - 30) ^ 3) + 25000) / 499) / 6)) * 0.75";
    private const string FormulaOneAndAHalfPerLevel = "1.5 * level";
    private const string FormulaFivePerLevel = "5 * level";

    /// <summary>
    /// Gets the master skills of season 6 which the third classes of later seasons can learn as well, with these classes.
    /// </summary>
    internal static IReadOnlyList<(SkillNumber Skill, CharacterClasses Classes)> SharedNewSeasonClassMasterSkills { get; } =
    [
        (SkillNumber.DurabilityReduction1, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.PvPDefenceRateInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.MaximumSDincrease, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.AutomaticManaRecInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.PoisonResistanceInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.DurabilityReduction2, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.SdRecoverySpeedInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.AutomaticHpRecInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.LightningResistanceInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.DefenseIncrease, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.AutomaticAgRecInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.IceResistanceIncrease, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.DurabilityReduction3, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.DefenseSuccessRateInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.AttackSuccRateInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.MaximumLifeIncrease, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.MaximumManaIncrease, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.PvPAttackRate, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.ManaReduction, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.MonsterAttackSdInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.MonsterAttackLifeInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.MonsterAttackManaInc, CharacterClasses.ShiningLancer | CharacterClasses.GrandRuneMaster | CharacterClasses.IllusionMaster),
        (SkillNumber.LungeStrengthener, CharacterClasses.ShiningLancer),
        (SkillNumber.MinimumAttackPowerInc, CharacterClasses.ShiningLancer | CharacterClasses.IllusionMaster),
        (SkillNumber.FlameStrengthener, CharacterClasses.GrandRuneMaster),
        (SkillNumber.ExpansionofWizStreng, CharacterClasses.GrandRuneMaster),
        (SkillNumber.InfernoStrengthener, CharacterClasses.GrandRuneMaster),
        (SkillNumber.ExpansionofWizMas, CharacterClasses.GrandRuneMaster),
        (SkillNumber.ShieldStrengthenerGrandMaster, CharacterClasses.GrandRuneMaster),
        (SkillNumber.ShieldMasteryGrandMaster, CharacterClasses.GrandRuneMaster),
        (SkillNumber.MinimumWizardryInc, CharacterClasses.GrandRuneMaster),
        (SkillNumber.WeaponMasteryBladeMaster, CharacterClasses.IllusionMaster),
    ];

    /// <summary>
    /// Adds the buff skills and master skill trees of the classes of later seasons to an existing configuration, if they don't exist yet.
    /// </summary>
    /// <returns>The added skills.</returns>
    internal IReadOnlyList<Skill> AddNewSeasonClassMasterTrees()
    {
        if (this.GameConfiguration.Skills.Any(skill => skill.Number == (short)SkillNumber.Obsidian))
        {
            return [];
        }

        this.LoadMasterSkillRoots();
        var existingSkills = this.GameConfiguration.Skills.ToHashSet();
        this.CreateNewSeasonClassMasterTrees();
        MasterSkillPassivePowerUps.AddMissing(this.Context, this.GameConfiguration);
        return this.GameConfiguration.Skills.Where(skill => !existingSkills.Contains(skill)).ToList();
    }

    /// <summary>
    /// Adds the 'Circle Shield' buff skill of the grow lancer and its effect to an existing configuration, if they don't exist yet.
    /// </summary>
    /// <returns>The added skill, or <see langword="null"/> if it existed already.</returns>
    internal Skill? AddCircleShield()
    {
        if (this.GameConfiguration.Skills.Any(skill => skill.Number == (short)SkillNumber.CircleShield))
        {
            return null;
        }

        this.CreateCircleShield();
        return this.GameConfiguration.Skills.First(skill => skill.Number == (short)SkillNumber.CircleShield);
    }

    private void CreateNewSeasonClassMasterTrees()
    {
        this.CreateNewSeasonClassBuffSkills();
        this.CreateNewSeasonClassEffects();
        this.AddCircleShield();
        this.CreateNewSeasonClassMasterSkills();
        this.AddNewSeasonClassMasterSkillDefinitions();

        foreach (var (skillNumber, classes) in SharedNewSeasonClassMasterSkills)
        {
            var skill = this.GameConfiguration.Skills.First(s => s.Number == (short)skillNumber);
            var missingClasses = this.GameConfiguration.DetermineCharacterClasses(classes, ignoreMissing: true)
                .Where(characterClass => !skill.QualifiedCharacters.Contains(characterClass))
                .ToList();
            missingClasses.ForEach(skill.QualifiedCharacters.Add);
        }
    }

    private void LoadMasterSkillRoots()
    {
        if (this._masterSkillRoots.Count > 0)
        {
            return;
        }

        // The first skills of the three roots of season 6.
        this._masterSkillRoots.Add(1, this.GameConfiguration.Skills.First(s => s.Number == (short)SkillNumber.DurabilityReduction1).MasterDefinition!.Root!);
        this._masterSkillRoots.Add(2, this.GameConfiguration.Skills.First(s => s.Number == (short)SkillNumber.AttackSuccRateInc).MasterDefinition!.Root!);
        this._masterSkillRoots.Add(3, this.GameConfiguration.Skills.First(s => s.Number == (short)SkillNumber.PvPAttackRate).MasterDefinition!.Root!);
    }

    private void CreateNewSeasonClassBuffSkills()
    {
        // Grow Lancer
        this.CreateSkill(SkillNumber.Obsidian, LocalizedString.FromResource(() => SkillNames.Obsidian), CharacterClasses.AllGrowLancers, abilityConsumption: 50, manaConsumption: 50, levelRequirement: 74, energyRequirement: 200, skillType: SkillType.Buff, skillTarget: SkillTarget.ImplicitParty);
        this.CreateSkill(SkillNumber.Wrath, LocalizedString.FromResource(() => SkillNames.Wrath), CharacterClasses.AllGrowLancers, abilityConsumption: 30, manaConsumption: 40, levelRequirement: 66, skillType: SkillType.Buff, targetRestriction: SkillTargetRestriction.Self);

        // Rune Wizard
        this.CreateSkill(SkillNumber.Burst, LocalizedString.FromResource(() => SkillNames.Burst), CharacterClasses.RuneSpellMasterAndGrandRuneMaster, manaConsumption: 50, levelRequirement: 200, skillType: SkillType.Buff, targetRestriction: SkillTargetRestriction.Self, cooldownMinutes: 2);
        this.CreateSkill(SkillNumber.Haste, LocalizedString.FromResource(() => SkillNames.Haste), CharacterClasses.RuneSpellMasterAndGrandRuneMaster, abilityConsumption: 50, levelRequirement: 400, skillType: SkillType.Buff, skillTarget: SkillTarget.ImplicitParty, cooldownMinutes: 2);

        // Illusion Knight
        this.CreateSkill(SkillNumber.IllusionAvatar, LocalizedString.FromResource(() => SkillNames.IllusionAvatar), CharacterClasses.MirageKnightAndIllusionMaster, DamageType.Physical, 200, 6, manaConsumption: 40, levelRequirement: 100, skillType: SkillType.SummonMonster);
        this.CreateSkill(SkillNumber.IllusionBlade, LocalizedString.FromResource(() => SkillNames.IllusionBlade), CharacterClasses.AllIllusionKnights, manaConsumption: 40, levelRequirement: 25, skillType: SkillType.Buff, targetRestriction: SkillTargetRestriction.Self);
    }

    private void CreateNewSeasonClassEffects()
    {
        new ObsidianEffectInitializer(this.Context, this.GameConfiguration).Initialize();
        new WrathEffectInitializer(this.Context, this.GameConfiguration).Initialize();
        new BurstEffectInitializer(this.Context, this.GameConfiguration).Initialize();
        new HasteEffectInitializer(this.Context, this.GameConfiguration).Initialize();
        new IllusionBladeEffectInitializer(this.Context, this.GameConfiguration).Initialize();

        this.MapSkillToEffect(SkillNumber.Obsidian, MagicEffectNumber.Obsidian);
        this.MapSkillToEffect(SkillNumber.Wrath, MagicEffectNumber.Wrath);
        this.MapSkillToEffect(SkillNumber.Burst, MagicEffectNumber.Burst);
        this.MapSkillToEffect(SkillNumber.Haste, MagicEffectNumber.Haste);
        this.MapSkillToEffect(SkillNumber.IllusionBlade, MagicEffectNumber.IllusionBlade);
    }

    /// <summary>
    /// Creates the 'Circle Shield' of the grow lancer, which the grow lancer gets as reward of the quest for the hero status.
    /// </summary>
    /// <remarks>
    /// The buff doesn't power up the grow lancer. While it's active, a player who hits the grow lancer may lose ability points (AG),
    /// as the <c>CircleShieldPlugIn</c> of the game logic configures it. The level requirement and consumption are those of season 22.
    /// </remarks>
    private void CreateCircleShield()
    {
        this.CreateSkill(SkillNumber.CircleShield, LocalizedString.FromResource(() => SkillNames.CircleShield), CharacterClasses.AllGrowLancers, abilityConsumption: 50, manaConsumption: 100, levelRequirement: 220, skillType: SkillType.Buff, targetRestriction: SkillTargetRestriction.Self);
        new CircleShieldEffectInitializer(this.Context, this.GameConfiguration).Initialize();
        this.MapSkillToEffect(SkillNumber.CircleShield, MagicEffectNumber.CircleShield);
    }

    private void MapSkillToEffect(SkillNumber skillNumber, MagicEffectNumber effectNumber)
    {
        var skill = this.GameConfiguration.Skills.First(s => s.Number == (short)skillNumber);
        skill.MagicEffectDef = this.GameConfiguration.MagicEffects.First(e => e.Number == (short)effectNumber);
    }

    private void CreateNewSeasonClassMasterSkills()
    {
        // Shining Lancer
        this.CreateSkill(SkillNumber.SpinStepStrengthener, LocalizedString.FromResource(() => SkillNames.SpinStepStrengthener), CharacterClasses.ShiningLancer, DamageType.Physical, distance: 2, manaConsumption: 12, levelRequirement: 83);
        this.CreateSkill(SkillNumber.HarshStrikeStrengthener, LocalizedString.FromResource(() => SkillNames.HarshStrikeStrengthener), CharacterClasses.ShiningLancer, DamageType.Physical, distance: 3, manaConsumption: 12, levelRequirement: 74);
        this.CreateSkill(SkillNumber.WeaponMasteryShiningLancer, LocalizedString.FromResource(() => SkillNames.WeaponMastery), CharacterClasses.ShiningLancer, skillType: SkillType.PassiveBoost);
        this.CreateSkill(SkillNumber.SpinStepMastery, LocalizedString.FromResource(() => SkillNames.SpinStepMastery), CharacterClasses.ShiningLancer, DamageType.Physical, distance: 2, manaConsumption: 12, levelRequirement: 83);
        this.CreateSkill(SkillNumber.HarshStrikeMastery, LocalizedString.FromResource(() => SkillNames.HarshStrikeMastery), CharacterClasses.ShiningLancer, DamageType.Physical, distance: 3, manaConsumption: 12, levelRequirement: 74);
        this.CreateSkill(SkillNumber.ObsidianStrengthener, LocalizedString.FromResource(() => SkillNames.ObsidianStrengthener), CharacterClasses.ShiningLancer, abilityConsumption: 50, manaConsumption: 50, levelRequirement: 74, energyRequirement: 200);
        this.CreateSkill(SkillNumber.MagicPinStrengthener, LocalizedString.FromResource(() => SkillNames.MagicPinStrengthener), CharacterClasses.ShiningLancer, DamageType.Physical, distance: 2, abilityConsumption: 3, manaConsumption: 5, levelRequirement: 30);
        this.CreateSkill(SkillNumber.BrecheStrengthener, LocalizedString.FromResource(() => SkillNames.BrecheStrengthener), CharacterClasses.ShiningLancer, DamageType.Physical, distance: 5, abilityConsumption: 6, manaConsumption: 15, levelRequirement: 300);
        this.CreateSkill(SkillNumber.SpearStrengthenerShiningLancer, LocalizedString.FromResource(() => SkillNames.SpearStrengthener), CharacterClasses.ShiningLancer, skillType: SkillType.PassiveBoost);
        this.CreateSkill(SkillNumber.ShieldStrengthenerShiningLancer, LocalizedString.FromResource(() => SkillNames.ShieldStrengthener), CharacterClasses.ShiningLancer, skillType: SkillType.PassiveBoost);
        this.CreateSkill(SkillNumber.SpearMasteryShiningLancer, LocalizedString.FromResource(() => SkillNames.SpearMastery), CharacterClasses.ShiningLancer, skillType: SkillType.PassiveBoost);
        this.CreateSkill(SkillNumber.ShieldMasteryShiningLancer, LocalizedString.FromResource(() => SkillNames.ShieldMastery), CharacterClasses.ShiningLancer, skillType: SkillType.PassiveBoost);
        this.CreateSkill(SkillNumber.WrathStrengthener, LocalizedString.FromResource(() => SkillNames.WrathStrengthener), CharacterClasses.ShiningLancer, abilityConsumption: 30, manaConsumption: 40, levelRequirement: 66);

        // Grand Rune Master
        this.CreateSkill(SkillNumber.RunicSpearStrengthener, LocalizedString.FromResource(() => SkillNames.RunicSpearStrengthener), CharacterClasses.GrandRuneMaster, DamageType.Wizardry, distance: 7, manaConsumption: 15, levelRequirement: 140, energyRequirement: 600);
        this.CreateSkill(SkillNumber.MagicArrowStrengthener, LocalizedString.FromResource(() => SkillNames.MagicArrowStrengthener), CharacterClasses.GrandRuneMaster, DamageType.Wizardry, distance: 8, manaConsumption: 5, levelRequirement: 50, energyRequirement: 60);
        this.CreateSkill(SkillNumber.MagicArrowMastery, LocalizedString.FromResource(() => SkillNames.MagicArrowMastery), CharacterClasses.GrandRuneMaster, DamageType.Wizardry, distance: 8, manaConsumption: 5, levelRequirement: 50, energyRequirement: 60);
        this.CreateSkill(SkillNumber.BurstStrengthener, LocalizedString.FromResource(() => SkillNames.BurstStrengthener), CharacterClasses.GrandRuneMaster, manaConsumption: 50, levelRequirement: 200, cooldownMinutes: 2);
        this.CreateSkill(SkillNumber.HasteStrengthener, LocalizedString.FromResource(() => SkillNames.HasteStrengthener), CharacterClasses.GrandRuneMaster, abilityConsumption: 50, levelRequirement: 400, cooldownMinutes: 2);
        this.CreateSkill(SkillNumber.MagicMasteryGrandRuneMaster, LocalizedString.FromResource(() => SkillNames.MagicMastery), CharacterClasses.GrandRuneMaster, skillType: SkillType.PassiveBoost);
        this.CreateSkill(SkillNumber.BurstMastery, LocalizedString.FromResource(() => SkillNames.BurstMastery), CharacterClasses.GrandRuneMaster, manaConsumption: 50, levelRequirement: 200, cooldownMinutes: 2);
        this.CreateSkill(SkillNumber.HasteMastery, LocalizedString.FromResource(() => SkillNames.HasteMastery), CharacterClasses.GrandRuneMaster, abilityConsumption: 50, levelRequirement: 400, cooldownMinutes: 2);

        // Illusion Master
        this.CreateSkill(SkillNumber.ChargeSlashStrengthener, LocalizedString.FromResource(() => SkillNames.ChargeSlashStrengthener), CharacterClasses.IllusionMaster, DamageType.Physical, distance: 6, manaConsumption: 3, levelRequirement: 25, hitsPerAttack: IllusionKnightSkillHits.ChargeSlashHits);
        this.CreateSkill(SkillNumber.ChargeSlashMastery, LocalizedString.FromResource(() => SkillNames.ChargeSlashMastery), CharacterClasses.IllusionMaster, DamageType.Physical, distance: 6, manaConsumption: 3, levelRequirement: 25, hitsPerAttack: IllusionKnightSkillHits.ChargeSlashHits);
        this.CreateSkill(SkillNumber.WindGlaiveStrengthener, LocalizedString.FromResource(() => SkillNames.WindGlaiveStrengthener), CharacterClasses.IllusionMaster, DamageType.Physical, distance: 5, manaConsumption: 6, levelRequirement: 45);
        this.CreateSkill(SkillNumber.WindGlaiveMastery, LocalizedString.FromResource(() => SkillNames.WindGlaiveMastery), CharacterClasses.IllusionMaster, DamageType.Physical, distance: 5, manaConsumption: 6, levelRequirement: 45);
        this.CreateSkill(SkillNumber.IllusionBladeStrengthener, LocalizedString.FromResource(() => SkillNames.IllusionBladeStrengthener), CharacterClasses.IllusionMaster, manaConsumption: 40, levelRequirement: 25);
        this.CreateSkill(SkillNumber.IllusionBladeMastery, LocalizedString.FromResource(() => SkillNames.IllusionBladeMastery), CharacterClasses.IllusionMaster, manaConsumption: 40, levelRequirement: 25);
        this.CreateSkill(SkillNumber.IllusionAvatarStrengthener, LocalizedString.FromResource(() => SkillNames.IllusionAvatarStrengthener), CharacterClasses.IllusionMaster, DamageType.Physical, distance: 6, manaConsumption: 40, levelRequirement: 100);
        this.CreateSkill(SkillNumber.BladeStrengthener, LocalizedString.FromResource(() => SkillNames.BladeStrengthener), CharacterClasses.IllusionMaster, skillType: SkillType.PassiveBoost);
        this.CreateSkill(SkillNumber.BladeMastery, LocalizedString.FromResource(() => SkillNames.BladeMastery), CharacterClasses.IllusionMaster, skillType: SkillType.PassiveBoost);
    }

    private void AddNewSeasonClassMasterSkillDefinitions()
    {
        // Shining Lancer
        this.AddMasterSkillDefinition(SkillNumber.SpinStepStrengthener, SkillNumber.SpinStep, SkillNumber.Undefined, 2, 2, SkillNumber.SpinStep, 20, Formula632);
        this.AddMasterSkillDefinition(SkillNumber.HarshStrikeStrengthener, SkillNumber.HarshStrike, SkillNumber.Undefined, 2, 2, SkillNumber.HarshStrike, 20, Formula883);
        this.AddPassiveMasterSkillDefinition(SkillNumber.WeaponMasteryShiningLancer, Stats.MasterSkillPhysBonusDmg, AggregateType.AddRaw, FormulaWeaponMastery, 3, 2);
        this.AddMasterSkillDefinition(SkillNumber.SpinStepMastery, SkillNumber.SpinStepStrengthener, SkillNumber.Undefined, 2, 4, SkillNumber.SpinStepStrengthener, 20, Formula883);
        this.AddMasterSkillDefinition(SkillNumber.HarshStrikeMastery, SkillNumber.HarshStrikeStrengthener, SkillNumber.Undefined, 2, 4, SkillNumber.HarshStrikeStrengthener, 10, Formula883);
        this.AddMasterSkillDefinition(SkillNumber.ObsidianStrengthener, SkillNumber.Obsidian, SkillNumber.Undefined, 2, 4, SkillNumber.Obsidian, 20, Formula722, Formula722, Stats.SkillDamageBonus, AggregateType.AddRaw);
        this.AddMasterSkillDefinition(SkillNumber.MagicPinStrengthener, SkillNumber.MagicPin, SkillNumber.Undefined, 2, 5, SkillNumber.MagicPin, 20, Formula883);
        this.AddMasterSkillDefinition(SkillNumber.BrecheStrengthener, SkillNumber.Breche, SkillNumber.Undefined, 2, 5, SkillNumber.Breche, 20, Formula883);
        this.AddPassiveMasterSkillDefinition(SkillNumber.SpearStrengthenerShiningLancer, Stats.SpearBonusDamage, AggregateType.AddRaw, FormulaWeaponMastery, 2, 3);
        this.AddPassiveMasterSkillDefinition(SkillNumber.ShieldStrengthenerShiningLancer, Stats.BonusDefenseWithShield, AggregateType.AddRaw, Formula803, 2, 3);
        this.AddPassiveMasterSkillDefinition(SkillNumber.SpearMasteryShiningLancer, Stats.SpearMasteryDoubleDamageChance, AggregateType.AddRaw, $"{Formula120} / 100", Formula120, 3, 3, SkillNumber.SpearStrengthenerShiningLancer, SkillNumber.Undefined);
        this.AddPassiveMasterSkillDefinition(SkillNumber.ShieldMasteryShiningLancer, Stats.BonusDefenseRateWithShield, AggregateType.AddRaw, Formula1204, 3, 3, SkillNumber.ShieldStrengthenerShiningLancer, SkillNumber.Undefined);
        this.AddMasterSkillDefinition(SkillNumber.WrathStrengthener, SkillNumber.Wrath, SkillNumber.Undefined, 3, 4, SkillNumber.Wrath, 10, FormulaOneAndAHalfPerLevel, FormulaOneAndAHalfPerLevel, Stats.BaseDamageBonus, AggregateType.AddRaw);

        // Grand Rune Master
        this.AddMasterSkillDefinition(SkillNumber.RunicSpearStrengthener, SkillNumber.RunicSpear, SkillNumber.Undefined, 2, 2, SkillNumber.RunicSpear, 20, FormulaWeaponMastery);
        this.AddMasterSkillDefinition(SkillNumber.MagicArrowStrengthener, SkillNumber.MagicArrow, SkillNumber.Undefined, 2, 2, SkillNumber.MagicArrow, 20, FormulaWeaponMastery);
        this.AddMasterSkillDefinition(SkillNumber.MagicArrowMastery, SkillNumber.MagicArrowStrengthener, SkillNumber.Undefined, 2, 3, SkillNumber.MagicArrowStrengthener, 20, FormulaWeaponMastery);
        this.AddMasterSkillDefinition(SkillNumber.BurstStrengthener, SkillNumber.Burst, SkillNumber.Undefined, 2, 4, SkillNumber.Burst, 20, Formula1, true);
        this.AddMasterSkillDefinition(SkillNumber.HasteStrengthener, SkillNumber.Haste, SkillNumber.Undefined, 2, 4, SkillNumber.Haste, 20, Formula1, true);
        this.AddPassiveMasterSkillDefinition(SkillNumber.MagicMasteryGrandRuneMaster, Stats.WizardryBaseDmg, AggregateType.AddRaw, FormulaWeaponMastery, 4, 2);
        this.AddMasterSkillDefinition(SkillNumber.BurstMastery, SkillNumber.BurstStrengthener, SkillNumber.Undefined, 2, 5, SkillNumber.BurstStrengthener, 20, FormulaOneAndAHalfPerLevel, FormulaOneAndAHalfPerLevel, Stats.SkillDamageBonus, AggregateType.AddRaw);
        this.AddMasterSkillDefinition(SkillNumber.HasteMastery, SkillNumber.HasteStrengthener, SkillNumber.Undefined, 2, 5, SkillNumber.HasteStrengthener, 20, FormulaOneAndAHalfPerLevel, FormulaOneAndAHalfPerLevel, Stats.AttackSpeedAny, AggregateType.AddRaw);

        // Illusion Master
        this.AddMasterSkillDefinition(SkillNumber.ChargeSlashStrengthener, SkillNumber.ChargeSlash, SkillNumber.Undefined, 2, 2, SkillNumber.ChargeSlash, 20, FormulaIllusionKnightStrengthener);
        this.AddMasterSkillDefinition(SkillNumber.ChargeSlashMastery, SkillNumber.ChargeSlashStrengthener, SkillNumber.Undefined, 2, 3, SkillNumber.ChargeSlashStrengthener, 10, FormulaIllusionKnightStrengthener);
        this.AddMasterSkillDefinition(SkillNumber.WindGlaiveStrengthener, SkillNumber.WindGlaive, SkillNumber.Undefined, 2, 3, SkillNumber.WindGlaive, 20, FormulaIllusionKnightStrengthener);
        this.AddMasterSkillDefinition(SkillNumber.WindGlaiveMastery, SkillNumber.WindGlaiveStrengthener, SkillNumber.Undefined, 2, 4, SkillNumber.WindGlaiveStrengthener, 10, FormulaIllusionKnightStrengthener);
        this.AddMasterSkillDefinition(SkillNumber.IllusionBladeStrengthener, SkillNumber.IllusionBlade, SkillNumber.Undefined, 2, 4, SkillNumber.IllusionBlade, 20, FormulaFivePerLevel, FormulaFivePerLevel, Stats.AttackSpeedAny, AggregateType.AddRaw);
        this.AddMasterSkillDefinition(SkillNumber.IllusionBladeMastery, SkillNumber.IllusionBladeStrengthener, SkillNumber.Undefined, 2, 5, SkillNumber.IllusionBladeStrengthener, 10, Formula1, Formula1, Stats.AttackSpeedAny, AggregateType.AddRaw);
        this.AddMasterSkillDefinition(SkillNumber.IllusionAvatarStrengthener, SkillNumber.IllusionAvatar, SkillNumber.Undefined, 2, 5, SkillNumber.IllusionAvatar, 10, IllusionAvatar.AttackRangeFormula);
        this.AddPassiveMasterSkillDefinition(SkillNumber.BladeStrengthener, Stats.OneHandedSwordBonusDamage, AggregateType.AddRaw, FormulaBladeStrengthener, 2, 3);
        this.AddPassiveMasterSkillDefinition(SkillNumber.BladeMastery, Stats.WeaponMasteryAttackSpeed, AggregateType.AddRaw, FormulaBladeMastery, 3, 3, SkillNumber.BladeStrengthener, SkillNumber.Undefined, 10);
    }
}
