// <copyright file="NewSeasonClassSkillBooks.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.Skills;

/// <summary>
/// Initializer for the skill books of the classes of later seasons (grow lancer, rune wizard and illusion knight):
/// scrolls and beads in group 12 and books in group 15.
/// </summary>
/// <remarks>
/// The values are based on the item data of season 22. Unlike the orbs and scrolls of season 6, the requirements
/// are the final values of that data, so they are not calculated from the drop level.
/// </remarks>
internal class NewSeasonClassSkillBooks : InitializerBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NewSeasonClassSkillBooks"/> class.
    /// </summary>
    /// <param name="context">The persistence context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public NewSeasonClassSkillBooks(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc/>
    public override void Initialize()
    {
        this.CreateAttackSkillBooks();
        this.CreateBuffSkillBooks();
    }

    /// <summary>
    /// Adds the skill books to an existing configuration, if they don't exist yet.
    /// </summary>
    /// <returns>The added skill books.</returns>
    internal IReadOnlyList<ItemDefinition> AddNewSeasonClassSkillBooks()
    {
        if (this.GameConfiguration.Items.Any(item => item.Group == 12 && item.Number == 271))
        {
            return [];
        }

        var existingItems = this.GameConfiguration.Items.ToHashSet();
        this.CreateAttackSkillBooks();
        return this.GameConfiguration.Items.Where(item => !existingItems.Contains(item)).ToList();
    }

    /// <summary>
    /// Adds the books of the buff skills, which come with the master skill trees, to an existing configuration, if they don't exist yet.
    /// </summary>
    /// <returns>The added skill books.</returns>
    internal IReadOnlyList<ItemDefinition> AddNewSeasonClassBuffSkillBooks()
    {
        if (this.GameConfiguration.Items.Any(item => item.Group == 12 && item.Number == 272))
        {
            return [];
        }

        var existingItems = this.GameConfiguration.Items.ToHashSet();
        this.CreateBuffSkillBooks();
        return this.GameConfiguration.Items.Where(item => !existingItems.Contains(item)).ToList();
    }

    private void CreateAttackSkillBooks()
    {
        // Grow Lancer
        this.CreateBook(12, 271, SkillNumber.SpinStep, 2, LocalizedString.FromResource(() => ItemNames.SpinStepScroll), 53, 0, 0, 150, 0, 100000, CharacterClasses.AllGrowLancers);
        this.CreateBook(12, 273, SkillNumber.MagicPin, 2, LocalizedString.FromResource(() => ItemNames.MagicPinScroll), 80, 0, 200, 200, 0, 200000, CharacterClasses.AllGrowLancers);
        this.CreateBook(12, 274, SkillNumber.HarshStrike, 2, LocalizedString.FromResource(() => ItemNames.HarshStrikeScroll), 58, 0, 150, 0, 0, 100000, CharacterClasses.AllGrowLancers);
        this.CreateBook(12, 275, SkillNumber.ShiningPeak, 2, LocalizedString.FromResource(() => ItemNames.ShiningPeakScroll), 92, 0, 600, 0, 0, 300000, CharacterClasses.AllGrowLancers);
        this.CreateBook(12, 277, SkillNumber.Breche, 2, LocalizedString.FromResource(() => ItemNames.BrecheScroll), 92, 0, 300, 300, 0, 200000, CharacterClasses.AllGrowLancers);
        this.CreateBook(12, 95, SkillNumber.Oversting, 2, LocalizedString.FromResource(() => ItemNames.OverstingScroll), 100, 0, 0, 1470, 0, 500000, CharacterClasses.ShiningLancer);
        this.CreateBook(12, 98, SkillNumber.WildBreath, 2, LocalizedString.FromResource(() => ItemNames.WildBreathScroll), 100, 0, 1020, 0, 0, 500000, CharacterClasses.ShiningLancer);

        // Rune Wizard
        this.CreateBook(15, 37, SkillNumber.MagicArrow, 2, LocalizedString.FromResource(() => ItemNames.MagicArrowAct), 50, 0, 0, 0, 60, 17000, CharacterClasses.AllRuneWizards);
        this.CreateBook(15, 38, SkillNumber.PlasmaBall, 2, LocalizedString.FromResource(() => ItemNames.PlasmaBallAct), 80, 0, 0, 0, 300, 120000, CharacterClasses.AllRuneWizards);
        this.CreateBook(15, 39, SkillNumber.LightningStorm, 2, LocalizedString.FromResource(() => ItemNames.LightningStormAct), 100, 0, 0, 0, 1080, 900000, CharacterClasses.GrandRuneMaster);
        this.CreateBook(15, 70, SkillNumber.RunicSpear, 2, LocalizedString.FromResource(() => ItemNames.RunicSpearLawBook), 80, 0, 0, 0, 600, 50000, CharacterClasses.RuneSpellMasterAndGrandRuneMaster);
        this.CreateBook(15, 71, SkillNumber.RunePhrase, 2, LocalizedString.FromResource(() => ItemNames.RunePhraseBook), 100, 400, 0, 0, 1180, 900000, CharacterClasses.GrandRuneMaster);

        // Illusion Knight
        this.CreateBook(12, 89, SkillNumber.ChargeSlash, 1, LocalizedString.FromResource(() => ItemNames.ChargeSlashBead), 50, 0, 0, 80, 0, 17000, CharacterClasses.AllIllusionKnights);
        this.CreateBook(12, 90, SkillNumber.WindGlaive, 1, LocalizedString.FromResource(() => ItemNames.WindGlaiveBeads), 80, 0, 0, 650, 0, 45000, CharacterClasses.AllIllusionKnights);
        this.CreateBook(12, 91, SkillNumber.BladeStorm, 1, LocalizedString.FromResource(() => ItemNames.BladeStormOrb), 100, 400, 0, 1150, 0, 900000, CharacterClasses.IllusionMaster);
    }

    private void CreateBuffSkillBooks()
    {
        // Grow Lancer
        this.CreateBook(12, 272, SkillNumber.Obsidian, 2, LocalizedString.FromResource(() => ItemNames.ObsidianScroll), 74, 0, 0, 0, 200, 120000, CharacterClasses.AllGrowLancers);
        this.CreateBook(12, 276, SkillNumber.Wrath, 2, LocalizedString.FromResource(() => ItemNames.WrathScroll), 66, 0, 200, 200, 0, 120000, CharacterClasses.AllGrowLancers);

        // Illusion Knight
        this.CreateBook(12, 87, SkillNumber.IllusionBlade, 1, LocalizedString.FromResource(() => ItemNames.IllusionBladeBead), 15, 25, 0, 0, 0, 10000, CharacterClasses.AllIllusionKnights);
        this.CreateBook(12, 88, SkillNumber.IllusionAvatar, 1, LocalizedString.FromResource(() => ItemNames.IllusionAvatarBead), 90, 0, 0, 900, 0, 15000, CharacterClasses.MirageKnightAndIllusionMaster);
    }

    private void CreateBook(byte group, short number, SkillNumber skillNumber, byte height, LocalizedString name, byte dropLevel, int levelRequirement, int strengthRequirement, int agilityRequirement, int energyRequirement, int money, CharacterClasses characterClasses)
    {
        var book = this.Context.CreateNew<ItemDefinition>();
        this.GameConfiguration.Items.Add(book);
        book.Group = group;
        book.Number = number;
        book.Skill = this.GameConfiguration.Skills.First(skill => skill.Number == (short)skillNumber);
        book.Width = 1;
        book.Height = height;
        book.Name = name;
        book.DropLevel = dropLevel;
        book.DropsFromMonsters = true;
        book.Durability = 1;
        book.Value = money;

        this.CreateItemRequirementIfNeeded(book, Stats.Level, levelRequirement);
        this.CreateItemRequirementIfNeeded(book, Stats.TotalStrength, strengthRequirement);
        this.CreateItemRequirementIfNeeded(book, Stats.TotalAgility, agilityRequirement);
        this.CreateItemRequirementIfNeeded(book, Stats.TotalEnergy, energyRequirement);

        foreach (var characterClass in this.GameConfiguration.DetermineCharacterClasses(characterClasses))
        {
            book.QualifiedCharacters.Add(characterClass);
        }

        book.SetGuid(book.Group, book.Number);
    }
}
