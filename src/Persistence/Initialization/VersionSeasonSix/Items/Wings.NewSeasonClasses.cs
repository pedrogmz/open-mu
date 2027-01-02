// <copyright file="Wings.NewSeasonClasses.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;

using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Properties;

/// <summary>
/// The wings and cloaks of the classes of later seasons: grow lancer, rune wizard and illusion knight.
/// </summary>
public partial class Wings
{
    private const short CloakOfLimitNumber = 269;

    /// <summary>
    /// Adds the wings and cloaks of the classes of later seasons to an existing configuration, which was created before
    /// they were part of it.
    /// </summary>
    /// <remarks>
    /// The wings use the item level bonus tables and excellent options of the existing wings: the ones of the
    /// Wings of Spirits for the second wings, and the ones of the Wing of Storm for the first and third wings.
    /// Only when they can't be found, new ones are created.
    /// </remarks>
    /// <returns>The created wings. When they already exist, none are created.</returns>
    internal IReadOnlyList<ItemDefinition> AddNewSeasonClassWings()
    {
        if (this.GameConfiguration.Items.Any(item => item is { Group: 12, Number: CloakOfLimitNumber }))
        {
            return [];
        }

        var wingsOfSpirits = this.GameConfiguration.Items.FirstOrDefault(item => item is { Group: 12, Number: 3 });
        var wingOfStorm = this.GameConfiguration.Items.FirstOrDefault(item => item is { Group: 12, Number: 36 });
        this._absorbByLevelTable = GetBonusTable(wingOfStorm, Stats.DamageReceiveDecrement) ?? this.CreateAbsorbBonusPerLevel();
        this._damageIncreaseByLevelTable = GetBonusTable(wingOfStorm, Stats.AttackDamageIncrease) ?? this.CreateDamageIncreaseBonusPerLevelFirstAndThirdWings();
        this._damageIncreaseByLevelTableSecond = GetBonusTable(wingsOfSpirits, Stats.AttackDamageIncrease) ?? this.CreateDamageIncreaseBonusPerLevelSecondWings();
        this._defenseBonusByLevelTable = GetBonusTable(wingsOfSpirits, Stats.DefenseBase) ?? this.CreateBonusDefensePerLevel();
        this._defenseBonusByLevelTableThird = GetBonusTable(wingOfStorm, Stats.DefenseBase) ?? this.CreateBonusDefensePerLevelThirdWings();

        var secondWingOptionsId = GuidHelper.CreateGuid<ItemOptionDefinition>(ItemOptionDefinitionNumbers.Wing2nd);
        var secondWingOptions = this.GameConfiguration.ItemOptions.FirstOrDefault(option => option.GetId() == secondWingOptionsId)
                                ?? this.CreateSecondClassWingOptions();
        var thirdWingOptionsId = GuidHelper.CreateGuid<ItemOptionDefinition>(ItemOptionDefinitionNumbers.Wing3rd);
        var thirdWingOptions = this.GameConfiguration.ItemOptions.FirstOrDefault(option => option.GetId() == thirdWingOptionsId)
                               ?? this.CreateThirdClassWingOptions();
        return this.CreateNewSeasonClassWings(secondWingOptions, thirdWingOptions);
    }

    /// <summary>
    /// Creates the wings and cloaks of the classes of later seasons, up to their third class.
    /// </summary>
    /// <remarks>
    /// Size, defense, drop level and durability are the ones of the item data of season 22. Level requirement, damage
    /// increase, absorption and options are the ones of the season 6 wings of the same tier: the Wings of Curse for the
    /// first cloak of the illusion knight, the capes of the rage fighter for the cloaks of the grow lancer, the second wings
    /// for the second cloak of the illusion knight, and the third wings for the third ones.
    /// </remarks>
    /// <param name="secondWingOptions">The excellent options of the second wings.</param>
    /// <param name="thirdWingOptions">The excellent options of the third wings.</param>
    /// <returns>The created wings.</returns>
    private IReadOnlyList<ItemDefinition> CreateNewSeasonClassWings(ItemOptionDefinition secondWingOptions, ItemOptionDefinition thirdWingOptions)
    {
        return
        [
            this.CreateWing(173, 2, 3, LocalizedString.FromResource(() => ItemNames.IronCloak), 100, 20, 200, 180, CharacterClasses.AllIllusionKnights, this.BuildOptions((0, OptionType.PhysDamage)), 12, 12, this._damageIncreaseByLevelTable!, null),
            this.CreateWing(174, 2, 3, LocalizedString.FromResource(() => ItemNames.BlackCloak), 150, 45, 200, 215, CharacterClasses.MirageKnightAndIllusionMaster, this.BuildOptions((0b00, OptionType.HealthRecover), (0b10, OptionType.PhysDamage)), 32, 25, this._damageIncreaseByLevelTableSecond!, secondWingOptions),
            this.CreateWing(269, 2, 3, LocalizedString.FromResource(() => ItemNames.CloakOfLimit), 150, 15, 200, 180, CharacterClasses.AllGrowLancers, this.BuildOptions((0b00, OptionType.HealthRecover), (0b10, OptionType.PhysDamage)), 20, 10, this._damageIncreaseByLevelTable!, secondWingOptions),
            this.CreateWing(176, 2, 3, LocalizedString.FromResource(() => ItemNames.CloakOfSacrifice), 150, 60, 220, 400, CharacterClasses.IllusionMaster, this.BuildOptions((0b00, OptionType.HealthRecover), (0b11, OptionType.PhysDamage), (0b10, OptionType.Defense)), 39, 39, this._damageIncreaseByLevelTable!, thirdWingOptions),
            this.CreateWing(270, 2, 3, LocalizedString.FromResource(() => ItemNames.CloakOfTranscendence), 150, 45, 220, 400, CharacterClasses.ShiningLancer, this.BuildOptions((0b00, OptionType.HealthRecover), (0b11, OptionType.PhysDamage), (0b10, OptionType.Defense)), 39, 39, this._damageIncreaseByLevelTable!, thirdWingOptions),
            this.CreateWing(467, 4, 3, LocalizedString.FromResource(() => ItemNames.WingsOfDisillusion), 150, 45, 220, 400, CharacterClasses.GrandRuneMaster, this.BuildOptions((0b00, OptionType.HealthRecover), (0b11, OptionType.WizDamage), (0b10, OptionType.Defense)), 39, 39, this._damageIncreaseByLevelTable!, thirdWingOptions),
        ];
    }
}
