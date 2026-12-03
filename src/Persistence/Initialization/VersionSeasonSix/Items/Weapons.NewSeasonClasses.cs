// <copyright file="Weapons.NewSeasonClasses.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;

using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Items;
using MUnique.OpenMU.Persistence.Initialization.Properties;

/// <summary>
/// The weapons of the classes of later seasons: the blades of the illusion knight, the rune maces of the rune wizard
/// and the lances of the grow lancer.
/// </summary>
internal partial class Weapons
{
    private const short LapidLanceNumber = 13;

    /// <summary>
    /// Adds the weapons of the classes of later seasons to an existing configuration, which was created before they were part of it.
    /// </summary>
    /// <remarks>
    /// The weapons use the existing item level bonus tables of the other weapons. Only when they can't be found, new ones are created.
    /// </remarks>
    /// <returns>The created weapons. When they already exist, none are created.</returns>
    internal IReadOnlyList<ItemDefinition> AddNewSeasonClassWeapons()
    {
        if (this.GameConfiguration.Items.Any(item => item.Group == (byte)ItemGroups.Spears && item.Number == LapidLanceNumber))
        {
            return [];
        }

        this._weaponDamageIncreaseTable = this.FindOrCreateBonusTable(DamageIncreaseByLevel, LocalizedString.FromResource(() => LevelBonusNames.DamageIncreaseWeapons), LocalizedString.FromResource(() => LevelBonusDescriptions.WeaponDamageIncrease));
        this._staffRiseTableEven = this.FindOrCreateBonusTable(StaffRiseIncreaseByLevelEven, LocalizedString.FromResource(() => LevelBonusNames.StaffRiseEven), LocalizedString.FromResource(() => LevelBonusDescriptions.StaffRiseEven));
        this._staffRiseTableOdd = this.FindOrCreateBonusTable(StaffRiseIncreaseByLevelOdd, LocalizedString.FromResource(() => LevelBonusNames.StaffRiseOdd), LocalizedString.FromResource(() => LevelBonusDescriptions.StaffRiseOdd));

        var existingItems = this.GameConfiguration.Items.ToHashSet();
        this.CreateNewSeasonClassWeapons();
        return this.GameConfiguration.Items.Where(item => !existingItems.Contains(item)).ToList();
    }

    /// <summary>
    /// Creates the weapons of the classes of later seasons, up to their third class.
    /// </summary>
    /// <remarks>
    /// The values are the ones of the item data of season 22.
    /// </remarks>
    private void CreateNewSeasonClassWeapons()
    {
        this.CreateWeapon(0, 101, 0, 0, 1, 4, true, LocalizedString.FromResource(() => ItemNames.SilverBlade), 45, 55, 65, 35, 45, 0, 0, 84, 149, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateWeapon(0, 102, 0, 0, 1, 4, true, LocalizedString.FromResource(() => ItemNames.XenoBlade), 85, 85, 95, 35, 80, 0, 0, 161, 414, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateWeapon(0, 103, 0, 0, 1, 4, false, LocalizedString.FromResource(() => ItemNames.DragonBlade), 133, 125, 155, 40, 100, 0, 380, 236, 860, 0, 0, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateWeapon(0, 104, 0, 0, 1, 4, false, LocalizedString.FromResource(() => ItemNames.BloodBlade), 149, 150, 180, 40, 100, 0, 400, 284, 970, 0, 0, CharacterClasses.IllusionMaster);
        this.CreateWeapon(2, 28, 0, 0, 1, 3, true, LocalizedString.FromResource(() => ItemNames.ElementalRuneMace), 52, 22, 23, 50, 50, 58, 0, 38, 30, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateWeapon(2, 29, 0, 0, 1, 3, true, LocalizedString.FromResource(() => ItemNames.ElHazardMace), 90, 55, 59, 50, 85, 103, 0, 115, 70, 126, 0, CharacterClasses.AllRuneWizards);
        this.CreateWeapon(2, 30, 0, 0, 1, 3, true, LocalizedString.FromResource(() => ItemNames.FrostRuneMace), 122, 62, 66, 50, 80, 135, 380, 163, 73, 556, 0, CharacterClasses.AllRuneWizards);
        this.CreateWeapon(2, 31, 0, 0, 1, 3, false, LocalizedString.FromResource(() => ItemNames.LightRoadRunicMace), 148, 72, 74, 50, 95, 155, 400, 203, 93, 790, 0, CharacterClasses.GrandRuneMaster);
        this.CreateWeapon(3, 13, 0, 20, 1, 4, true, LocalizedString.FromResource(() => ItemNames.LapidLance), 15, 32, 41, 40, 34, 0, 0, 66, 75, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateWeapon(3, 14, 0, 20, 1, 4, true, LocalizedString.FromResource(() => ItemNames.ConmocionLance), 65, 65, 72, 40, 58, 0, 0, 242, 286, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateWeapon(3, 15, 0, 20, 1, 4, true, LocalizedString.FromResource(() => ItemNames.PlumaLance), 85, 86, 93, 40, 74, 0, 0, 330, 386, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateWeapon(3, 16, 0, 20, 1, 4, true, LocalizedString.FromResource(() => ItemNames.VisLance), 87, 94, 101, 35, 75, 0, 0, 682, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateWeapon(3, 17, 0, 20, 1, 4, true, LocalizedString.FromResource(() => ItemNames.PrickleLance), 22, 27, 35, 35, 31, 0, 0, 122, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateWeapon(3, 18, 0, 20, 1, 4, true, LocalizedString.FromResource(() => ItemNames.AlacranLance), 67, 73, 80, 35, 61, 0, 0, 430, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateWeapon(3, 22, 0, 20, 1, 4, true, LocalizedString.FromResource(() => ItemNames.RectuusLance), 139, 78, 89, 40, 95, 0, 380, 368, 273, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateWeapon(3, 23, 0, 20, 1, 4, false, LocalizedString.FromResource(() => ItemNames.RussellLightLance), 149, 99, 110, 40, 95, 0, 400, 410, 310, 0, 0, CharacterClasses.ShiningLancer);
    }

    private ItemLevelBonusTable FindOrCreateBonusTable(float[] values, LocalizedString name, LocalizedString description)
    {
        return this.GameConfiguration.ItemLevelBonusTables.FirstOrDefault(table => table.Name.ValueInNeutralLanguage == name.ValueInNeutralLanguage)
               ?? this.CreateItemBonusTable(values, name, description);
    }
}
