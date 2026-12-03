// <copyright file="NewSeasonClassSkills.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;

/// <summary>
/// Lets the classes of later seasons (grow lancer, rune wizard and illusion knight) use the skills of season 6
/// which they can use in season 22, and the scrolls which teach them.
/// </summary>
/// <remarks>
/// Their own skills are created by <see cref="SkillsInitializer"/>, their own skill books by
/// <see cref="Items.NewSeasonClassSkillBooks"/>.
/// </remarks>
internal static class NewSeasonClassSkills
{
    /// <summary>
    /// Gets the skills of season 6 which the classes of later seasons can use as well, with these classes.
    /// </summary>
    /// <remarks>
    /// The rune wizard learns most spells of the dark wizard. Defense and Lunge come with the shields and lances
    /// of the grow lancer, crescent moon slash and lance are the starting skills of the illusion knight and the rune wizard.
    /// </remarks>
    internal static IReadOnlyList<(SkillNumber Skill, CharacterClasses Classes)> SharedSkills { get; } =
    [
        (SkillNumber.Poison, CharacterClasses.AllRuneWizards),
        (SkillNumber.Meteorite, CharacterClasses.AllRuneWizards),
        (SkillNumber.FireBall, CharacterClasses.AllRuneWizards),
        (SkillNumber.Flame, CharacterClasses.AllRuneWizards),
        (SkillNumber.Twister, CharacterClasses.AllRuneWizards),
        (SkillNumber.EvilSpirit, CharacterClasses.AllRuneWizards),
        (SkillNumber.Hellfire, CharacterClasses.AllRuneWizards),
        (SkillNumber.Cometfall, CharacterClasses.AllRuneWizards),
        (SkillNumber.Inferno, CharacterClasses.AllRuneWizards),
        (SkillNumber.IceStorm, CharacterClasses.RuneSpellMasterAndGrandRuneMaster),
        (SkillNumber.ExpansionofWizardry, CharacterClasses.RuneSpellMasterAndGrandRuneMaster),
        (SkillNumber.Defense, CharacterClasses.AllGrowLancers),
        (SkillNumber.Lunge, CharacterClasses.AllGrowLancers),
        (SkillNumber.Cyclone, CharacterClasses.AllIllusionKnights),
        (SkillNumber.CrescentMoonSlash, CharacterClasses.AllIllusionKnights),
        (SkillNumber.Lance, CharacterClasses.AllRuneWizards),
        (SkillNumber.Stun, CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights),
        (SkillNumber.CancelStun, CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights),
        (SkillNumber.SwellMana, CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights),
        (SkillNumber.Invisibility, CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights),
        (SkillNumber.CancelInvisibility, CharacterClasses.AllRuneWizards | CharacterClasses.AllIllusionKnights),
        (SkillNumber.PlasmaStorm, CharacterClasses.AllGrowLancers | CharacterClasses.RuneSpellMasterAndGrandRuneMaster | CharacterClasses.MirageKnightAndIllusionMaster),
    ];

    /// <summary>
    /// Gets the scrolls of season 6 (group 15) which the rune wizard can use as well, with its classes.
    /// </summary>
    internal static IReadOnlyList<(short Number, CharacterClasses Classes)> SharedScrolls { get; } =
    [
        (0, CharacterClasses.AllRuneWizards), // Scroll of Poison
        (1, CharacterClasses.AllRuneWizards), // Scroll of Meteorite
        (3, CharacterClasses.AllRuneWizards), // Scroll of Fire Ball
        (4, CharacterClasses.AllRuneWizards), // Scroll of Flame
        (7, CharacterClasses.AllRuneWizards), // Scroll of Twister
        (8, CharacterClasses.AllRuneWizards), // Scroll of Evil Spirit
        (9, CharacterClasses.AllRuneWizards), // Scroll of Hellfire
        (12, CharacterClasses.AllRuneWizards), // Scroll of Cometfall
        (13, CharacterClasses.AllRuneWizards), // Scroll of Inferno
        (17, CharacterClasses.RuneSpellMasterAndGrandRuneMaster), // Scroll of Ice Storm
        (28, CharacterClasses.RuneSpellMasterAndGrandRuneMaster), // Scroll of Wizardry Enhance
    ];

    /// <summary>
    /// Adds the classes of later seasons to the shared skills and scrolls of the given configuration.
    /// </summary>
    /// <param name="gameConfiguration">The game configuration.</param>
    internal static void Apply(GameConfiguration gameConfiguration)
    {
        foreach (var (skillNumber, classes) in SharedSkills)
        {
            var skill = gameConfiguration.Skills.FirstOrDefault(s => s.Number == (short)skillNumber);
            if (skill is not null)
            {
                AddMissingClasses(gameConfiguration, skill.QualifiedCharacters, classes);
            }
        }

        foreach (var (number, classes) in SharedScrolls)
        {
            var scroll = gameConfiguration.Items.FirstOrDefault(i => i.Group == 15 && i.Number == number);
            if (scroll is not null && scroll.QualifiedCharacters.Count > 0)
            {
                AddMissingClasses(gameConfiguration, scroll.QualifiedCharacters, classes);
            }
        }
    }

    private static void AddMissingClasses(GameConfiguration gameConfiguration, ICollection<CharacterClass> qualifiedClasses, CharacterClasses classes)
    {
        var missingClasses = gameConfiguration.DetermineCharacterClasses(classes, ignoreMissing: true)
            .Where(characterClass => !qualifiedClasses.Contains(characterClass))
            .ToList();
        missingClasses.ForEach(qualifiedClasses.Add);
    }
}
