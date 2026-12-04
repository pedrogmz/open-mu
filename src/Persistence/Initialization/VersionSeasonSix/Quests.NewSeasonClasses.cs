// <copyright file="Quests.NewSeasonClasses.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;

using MUnique.OpenMU.DataModel.Configuration.Quests;
using MUnique.OpenMU.Persistence.Initialization.CharacterClasses;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;

/// <summary>
/// The class evolution quests of the classes of later seasons: grow lancer, rune wizard and illusion knight.
/// </summary>
/// <remarks>
/// Like the dark knight, dark wizard, fairy elf and summoner, they get their second class with the quests of
/// Priestess Sebina at level 150, and the hero status with the quest of Marlon at level 220. As in season 22,
/// the rune wizard brings the 'Soul Shard of Wizard' and the illusion knight the 'Broken Sword'. In season 22,
/// the grow lancer skips these quests and gets its next class at level 400; here it has three steps like the
/// others, and brings the 'Broken Sword' as well.
/// The quests of Apostle Devin for the third class at level 380 and 400 apply to all classes already.
/// </remarks>
internal partial class Quests
{
    /// <summary>
    /// Adds the class evolution quests of the classes of later seasons to an existing configuration, if they don't exist yet.
    /// </summary>
    /// <returns>The added quests.</returns>
    internal IReadOnlyList<QuestDefinition> AddNewSeasonClassQuests()
    {
        var sebinaThePriestess = this.GameConfiguration.Monsters.First(m => m.Number == 235);
        if (sebinaThePriestess.Quests.Any(quest => quest.QualifiedCharacter?.Number == (int)CharacterClassNumber.GrowLancer))
        {
            return [];
        }

        var marlon = this.GameConfiguration.Monsters.First(m => m.Number == 229);
        var existingQuests = sebinaThePriestess.Quests.Concat(marlon.Quests).ToHashSet();
        this.CreateNewSeasonClassQuests();
        return sebinaThePriestess.Quests.Concat(marlon.Quests).Where(quest => !existingQuests.Contains(quest)).ToList();
    }

    private void CreateNewSeasonClassQuests()
    {
        // Level 150 Quests:
        this.FindScrollOfEmperor(CharacterClassNumber.GrowLancer);
        this.FindScrollOfEmperor(CharacterClassNumber.RuneWizard);
        this.FindScrollOfEmperor(CharacterClassNumber.IllusionKnight);
        this.TreasuresOfMu(CharacterClassNumber.GrowLancer, Quest.BrokenSwordNumber);
        this.TreasuresOfMu(CharacterClassNumber.RuneWizard, Quest.SoulShardOfWizardNumber);
        this.TreasuresOfMu(CharacterClassNumber.IllusionKnight, Quest.BrokenSwordNumber);

        // Level 220 Quests:
        this.GainHeroStatus(CharacterClassNumber.MirageLancer);
        this.GainHeroStatus(CharacterClassNumber.RuneSpellMaster);
        this.GainHeroStatus(CharacterClassNumber.MirageKnight);
    }
}
