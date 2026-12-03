// <copyright file="AddNewSeasonClassesUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update adds the character classes of later seasons: grow lancer (28, 30, 31), rune wizard (32, 34, 35)
/// and illusion knight (36, 38, 39), with their start stats and their stat formulas.
/// </summary>
[PlugIn]
[Display(Name = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddNewSeasonClassesUpdatePlugIn_Name), Description = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddNewSeasonClassesUpdatePlugIn_Description), ResourceType = typeof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources))]
[Guid("6C0B7E52-1A9D-4F3E-8B26-D49E5A07C3F1")]
public class AddNewSeasonClassesUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add grow lancer, rune wizard and illusion knight";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "This update adds the character classes grow lancer, rune wizard and illusion knight with their evolutions, start stats and stat formulas. Their skills, items, master skill trees and quests are not added yet. Existing classes with the same numbers are left unchanged.";

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    /// <remarks>
    /// The classes use the attributes which these updates added to the configuration.
    /// </remarks>
    public override IEnumerable<UpdateDependency> DependsOn =>
    [
        typeof(RegenerationsRefactorPlugInSeason6).GUID,
        typeof(FinishDarkKnightMasterTreePlugInSeason6).GUID,
        typeof(FinishRageFighterMasterTreePlugIn).GUID,
        typeof(FixDamageCalcsPlugInSeason6).GUID,
        typeof(FixDefenseCalcsPlugInSeason6).GUID,
        typeof(FixWeaponRisePercentagePlugInSeason6).GUID,
        typeof(UpdateWingAndPetHitTollsPlugInSeasonSix).GUID,
        typeof(ItemDurabilityRefactorPlugInSeason6).GUID,
        typeof(AddSummonerBuffSkillsPlugIn).GUID,
        typeof(AddMovementSpeedAttributesPlugInSeason6).GUID,
    ];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        var addedClasses = new CharacterClassInitialization(context, gameConfiguration).AddNewSeasonClasses();

        // A new database gets the versions from IntroducedGameVersions.Apply; an existing one only for the classes
        // added here, so that the versions an administrator changed elsewhere are kept.
        foreach (var characterClass in addedClasses.Where(c => c.IntroducedIn == GameVersion.Unknown))
        {
            characterClass.IntroducedIn = IntroducedGameVersions.CharacterClasses.GetValueOrDefault(characterClass.Number);
        }

        return ValueTask.CompletedTask;
    }
}
