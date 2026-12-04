// <copyright file="Armors.NewSeasonClasses.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;

using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Items;
using MUnique.OpenMU.Persistence.Initialization.Properties;

/// <summary>
/// The shields and armor sets of the classes of later seasons: grow lancer, rune wizard and illusion knight.
/// </summary>
public partial class Armors
{
    private const short LapidShieldNumber = 29;

    /// <summary>
    /// Adds the shields and armor sets of the classes of later seasons to an existing configuration, which was created
    /// before they were part of it, including the set bonuses of the armor sets.
    /// </summary>
    /// <remarks>
    /// The items use the existing item level bonus tables and set bonus options of the other armors.
    /// Only when they can't be found, new ones are created.
    /// </remarks>
    /// <returns>The created items. When they already exist, none are created.</returns>
    internal IReadOnlyList<ItemDefinition> AddNewSeasonClassArmors()
    {
        if (this.GameConfiguration.Items.Any(item => item.Group == (byte)ItemGroups.Shields && item.Number == LapidShieldNumber))
        {
            return [];
        }

        this.UseExistingBonusTables();
        var existingItems = this.GameConfiguration.Items.ToHashSet();
        this.CreateNewSeasonClassArmors();
        var addedItems = this.GameConfiguration.Items.Where(item => !existingItems.Contains(item)).ToList();
        this.BuildSets(addedItems);
        return addedItems;
    }

    /// <summary>
    /// Creates the shields and armor sets of the classes of later seasons, up to their third class.
    /// </summary>
    /// <remarks>
    /// The values are the ones of the item data of season 22.
    /// </remarks>
    private void CreateNewSeasonClassArmors()
    {
        // Shields:
        this.CreateShield(29, 1, 18, 2, 2, LocalizedString.FromResource(() => ItemNames.LapidShield), 13, 11, 33, 31, 0, 66, 72, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateShield(30, 1, 18, 2, 2, LocalizedString.FromResource(() => ItemNames.PlumaShield), 70, 25, 75, 52, 0, 280, 316, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateShield(31, 1, 18, 2, 2, LocalizedString.FromResource(() => ItemNames.AlacranShield), 40, 5, 83, 31, 0, 196, 167, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateShield(32, 1, 18, 2, 2, LocalizedString.FromResource(() => ItemNames.VisShield), 75, 30, 80, 52, 0, 445, 302, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateShield(40, 1, 18, 2, 2, LocalizedString.FromResource(() => ItemNames.GraceShield), 70, 14, 75, 85, 380, 159, 133, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateShield(41, 1, 18, 2, 2, LocalizedString.FromResource(() => ItemNames.ConstantShield), 131, 23, 78, 90, 400, 309, 223, 0, 0, 0, CharacterClasses.ShiningLancer);
        this.CreateShield(42, 1, 0, 2, 2, LocalizedString.FromResource(() => ItemNames.ElHazardShield), 70, 15, 62, 65, 0, 91, 43, 0, 0, 0, CharacterClasses.AllRuneWizards);

        // Helmets, armors, pants, gloves and boots:
        this.CreateArmor(91, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.RobustHelmet), 20, 13, 28, 0, 96, 72, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(92, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.GruHillHelmet), 50, 17, 44, 0, 388, 267, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(93, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.PrincieHelmet), 70, 21, 64, 0, 387, 328, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(94, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.HiratHelmet), 91, 27, 74, 0, 1046, 308, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(95, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.SateHelmet), 91, 25, 74, 0, 308, 1046, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(116, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.RunePadHelm), 4, 4, 28, 0, 27, 0, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(117, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneSpinkMask), 31, 13, 36, 0, 56, 0, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(118, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneLegendaryHelmet), 49, 21, 42, 0, 72, 28, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(119, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.KanazHood), 80, 37, 67, 0, 116, 57, 105, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(120, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneDivineHelmet), 108, 53, 86, 380, 182, 72, 646, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(121, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneLightHelmet), 142, 65, 90, 400, 217, 80, 810, 0, 0, CharacterClasses.GrandRuneMaster);
        this.CreateArmor(148, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.GraceHelm), 111, 37, 86, 380, 284, 210, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(149, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.ConstantHelm), 143, 48, 90, 400, 377, 280, 0, 0, 0, CharacterClasses.ShiningLancer);
        this.CreateArmor(300, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.IllusionKnightScaleHelmet), 20, 15, 32, 0, 37, 74, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateArmor(301, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.IllusionKnightIronPlateHelmet), 35, 20, 42, 0, 72, 125, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateArmor(302, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.SteelPlateHelmet), 60, 39, 45, 0, 129, 334, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateArmor(303, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.BlackOriginHelmet), 85, 55, 69, 0, 197, 527, 0, 0, 0, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateArmor(304, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.PrimalHelmet), 110, 58, 84, 380, 336, 533, 0, 0, 0, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateArmor(305, 2, 2, 2, LocalizedString.FromResource(() => ItemNames.ApexHelmet), 140, 64, 91, 400, 430, 721, 0, 0, 0, CharacterClasses.IllusionMaster);
        this.CreateArmor(91, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.RobustArmor), 30, 20, 36, 0, 137, 101, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(92, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.GruHillArmor), 60, 24, 52, 0, 371, 309, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(93, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.PrincieArmor), 80, 28, 72, 0, 420, 367, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(94, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.HiratArmor), 101, 37, 82, 0, 1066, 323, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(95, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.SateArmor), 101, 35, 82, 0, 323, 1066, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(116, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.RunePadArmor), 9, 7, 28, 0, 36, 0, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(117, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneSpinkArmor), 37, 17, 36, 0, 75, 0, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(118, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneLegendaryArmor), 55, 25, 42, 0, 96, 29, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(119, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.KanazArmor), 90, 43, 67, 0, 132, 67, 122, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(120, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneDivineArmor), 128, 62, 86, 380, 206, 80, 764, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(121, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneLightArmor), 147, 74, 90, 400, 223, 82, 862, 0, 0, CharacterClasses.GrandRuneMaster);
        this.CreateArmor(148, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.GraceArmor), 111, 43, 86, 380, 297, 218, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(149, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.ConstantArmor), 143, 52, 90, 400, 387, 290, 0, 0, 0, CharacterClasses.ShiningLancer);
        this.CreateArmor(300, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.IllusionKnightScaleArmor), 26, 20, 32, 0, 47, 98, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateArmor(301, 3, 2, 2, LocalizedString.FromResource(() => ItemNames.IllusionKnightIronPlateArmor), 41, 27, 42, 0, 89, 155, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateArmor(302, 3, 2, 3, LocalizedString.FromResource(() => ItemNames.SteelPlateArmor), 66, 46, 45, 0, 155, 386, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateArmor(303, 3, 2, 3, LocalizedString.FromResource(() => ItemNames.BlackOriginArmor), 91, 62, 69, 0, 227, 593, 0, 0, 0, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateArmor(304, 3, 2, 3, LocalizedString.FromResource(() => ItemNames.PrimalArmor), 116, 66, 84, 380, 384, 581, 0, 0, 0, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateArmor(305, 3, 2, 3, LocalizedString.FromResource(() => ItemNames.ApexArmor), 146, 71, 91, 400, 487, 767, 0, 0, 0, CharacterClasses.IllusionMaster);
        this.CreateArmor(91, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.RobustPants), 24, 16, 30, 0, 119, 88, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(92, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.GruHillPants), 54, 20, 46, 0, 360, 284, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(93, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.PrinciePants), 74, 24, 66, 0, 405, 356, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(94, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.HiratPants), 95, 30, 76, 0, 1062, 313, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(95, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.SatePants), 95, 28, 76, 0, 313, 1062, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(116, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.RunePadPants), 7, 5, 28, 0, 34, 0, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(117, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneSpinkPants), 33, 15, 36, 0, 70, 0, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(118, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneLegendaryPants), 52, 23, 42, 0, 93, 29, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(119, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.KanazPants), 85, 40, 67, 0, 124, 62, 114, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(120, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneDivinePants), 113, 56, 86, 380, 188, 74, 680, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateArmor(121, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.RuneLightPants), 144, 68, 90, 400, 220, 81, 833, 0, 0, CharacterClasses.GrandRuneMaster);
        this.CreateArmor(148, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.GracePants), 111, 41, 86, 380, 276, 202, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateArmor(149, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.ConstantPants), 143, 46, 90, 400, 371, 264, 0, 0, 0, CharacterClasses.ShiningLancer);
        this.CreateArmor(300, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.IllusionKnightScalePants), 26, 19, 32, 0, 45, 96, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateArmor(301, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.IllusionKnightIronPlatePants), 41, 25, 42, 0, 83, 149, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateArmor(302, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.SteelPlatePants), 66, 44, 45, 0, 152, 384, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateArmor(303, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.BlackOriginPants), 91, 60, 69, 0, 218, 584, 0, 0, 0, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateArmor(304, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.PrimalPants), 116, 64, 84, 380, 371, 573, 0, 0, 0, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateArmor(305, 4, 2, 2, LocalizedString.FromResource(() => ItemNames.ApexPants), 146, 69, 91, 400, 471, 756, 0, 0, 0, CharacterClasses.IllusionMaster);
        this.CreateGloves(91, LocalizedString.FromResource(() => ItemNames.RobustGloves), 10, 10, 5, 24, 0, 71, 57, CharacterClasses.AllGrowLancers);
        this.CreateGloves(92, LocalizedString.FromResource(() => ItemNames.GruHillGloves), 40, 12, 5, 40, 0, 314, 240, CharacterClasses.AllGrowLancers);
        this.CreateGloves(93, LocalizedString.FromResource(() => ItemNames.PrincieGloves), 60, 15, 6, 60, 0, 351, 309, CharacterClasses.AllGrowLancers);
        this.CreateGloves(94, LocalizedString.FromResource(() => ItemNames.HiratGloves), 81, 20, 6, 70, 0, 1029, 271, CharacterClasses.AllGrowLancers);
        this.CreateGloves(95, LocalizedString.FromResource(() => ItemNames.SateGloves), 81, 18, 6, 70, 0, 271, 1029, CharacterClasses.AllGrowLancers);
        this.CreateGloves(116, LocalizedString.FromResource(() => ItemNames.RunePadGloves), 2, 2, 5, 28, 0, 26, 0, CharacterClasses.AllRuneWizards);
        this.CreateGloves(117, LocalizedString.FromResource(() => ItemNames.RuneSpinkGloves), 27, 8, 5, 36, 0, 41, 0, CharacterClasses.AllRuneWizards);
        this.CreateGloves(118, LocalizedString.FromResource(() => ItemNames.RuneLegendaryGloves), 43, 14, 6, 42, 0, 51, 27, CharacterClasses.AllRuneWizards);
        this.CreateGloves(119, LocalizedString.FromResource(() => ItemNames.KanazGloves), 69, 30, 7, 67, 0, 99, 48, CharacterClasses.AllRuneWizards);
        this.CreateGloves(120, LocalizedString.FromResource(() => ItemNames.RuneDivineGloves), 99, 43, 7, 86, 380, 171, 69, CharacterClasses.AllRuneWizards);
        this.CreateGloves(121, LocalizedString.FromResource(() => ItemNames.RuneLightGloves), 141, 55, 8, 90, 400, 216, 80, CharacterClasses.GrandRuneMaster);
        this.CreateGloves(148, LocalizedString.FromResource(() => ItemNames.GraceGloves), 111, 32, 0, 86, 380, 268, 189, CharacterClasses.AllGrowLancers);
        this.CreateGloves(149, LocalizedString.FromResource(() => ItemNames.ConstantGloves), 143, 42, 0, 90, 400, 361, 259, CharacterClasses.ShiningLancer);
        this.CreateGloves(300, LocalizedString.FromResource(() => ItemNames.IllusionKnightScaleGloves), 22, 10, 5, 40, 0, 33, 71, CharacterClasses.AllIllusionKnights);
        this.CreateGloves(301, LocalizedString.FromResource(() => ItemNames.IllusionKnightIronPlateGloves), 42, 15, 5, 50, 0, 72, 133, CharacterClasses.AllIllusionKnights);
        this.CreateGloves(302, LocalizedString.FromResource(() => ItemNames.SteelPlateGloves), 61, 35, 6, 54, 0, 120, 326, CharacterClasses.AllIllusionKnights);
        this.CreateGloves(303, LocalizedString.FromResource(() => ItemNames.BlackOriginGloves), 70, 50, 6, 67, 0, 159, 434, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateGloves(304, LocalizedString.FromResource(() => ItemNames.PrimalGloves), 100, 53, 7, 86, 380, 294, 481, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateGloves(305, LocalizedString.FromResource(() => ItemNames.ApexGloves), 142, 59, 7, 90, 400, 400, 709, CharacterClasses.IllusionMaster);
        this.CreateBoots(91, LocalizedString.FromResource(() => ItemNames.RobustBoots), 14, 11, 0, 26, 0, 80, 64, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateBoots(92, LocalizedString.FromResource(() => ItemNames.GruHillBoots), 44, 14, 0, 42, 0, 330, 258, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateBoots(93, LocalizedString.FromResource(() => ItemNames.PrincieBoots), 64, 18, 0, 62, 0, 370, 326, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateBoots(94, LocalizedString.FromResource(() => ItemNames.HiratBoots), 85, 25, 0, 72, 0, 1038, 287, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateBoots(95, LocalizedString.FromResource(() => ItemNames.SateBoots), 85, 23, 0, 72, 0, 287, 1038, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateBoots(116, LocalizedString.FromResource(() => ItemNames.RunePadBoots), 3, 3, 0, 28, 0, 27, 0, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateBoots(117, LocalizedString.FromResource(() => ItemNames.RuneSpinkBoots), 29, 9, 0, 36, 0, 54, 0, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateBoots(118, LocalizedString.FromResource(() => ItemNames.RuneLegendaryBoots), 45, 15, 0, 42, 0, 68, 28, 0, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateBoots(119, LocalizedString.FromResource(() => ItemNames.KanazBoots), 75, 32, 0, 67, 0, 108, 52, 97, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateBoots(120, LocalizedString.FromResource(() => ItemNames.RuneDivineBoots), 93, 46, 0, 86, 380, 164, 66, 567, 0, 0, CharacterClasses.AllRuneWizards);
        this.CreateBoots(121, LocalizedString.FromResource(() => ItemNames.RuneLightBoots), 139, 58, 0, 90, 400, 214, 79, 783, 0, 0, CharacterClasses.GrandRuneMaster);
        this.CreateBoots(148, LocalizedString.FromResource(() => ItemNames.GraceBoots), 111, 35, 0, 86, 380, 260, 198, 0, 0, 0, CharacterClasses.AllGrowLancers);
        this.CreateBoots(149, LocalizedString.FromResource(() => ItemNames.ConstantBoots), 143, 43, 0, 90, 400, 346, 244, 0, 0, 0, CharacterClasses.ShiningLancer);
        this.CreateBoots(300, LocalizedString.FromResource(() => ItemNames.IllusionKnightScaleBoots), 22, 12, 0, 40, 0, 34, 73, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateBoots(301, LocalizedString.FromResource(() => ItemNames.IllusionKnightIronPlateBoots), 42, 17, 0, 50, 0, 75, 139, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateBoots(302, LocalizedString.FromResource(() => ItemNames.SteelPlateBoots), 68, 37, 0, 54, 0, 135, 366, 0, 0, 0, CharacterClasses.AllIllusionKnights);
        this.CreateBoots(303, LocalizedString.FromResource(() => ItemNames.BlackOriginBoots), 76, 52, 0, 67, 0, 173, 473, 0, 0, 0, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateBoots(304, LocalizedString.FromResource(() => ItemNames.PrimalBoots), 94, 55, 0, 86, 380, 299, 466, 0, 0, 0, CharacterClasses.MirageKnightAndIllusionMaster);
        this.CreateBoots(305, LocalizedString.FromResource(() => ItemNames.ApexBoots), 140, 61, 0, 90, 400, 420, 771, 0, 0, 0, CharacterClasses.IllusionMaster);
    }
}
