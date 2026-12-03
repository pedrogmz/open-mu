// <copyright file="CharacterClassInitialization.NewSeasons.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.CharacterClasses;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.Properties;

/// <content>
/// Initialization of the classes of later seasons: grow lancer, rune wizard and illusion knight.
/// </content>
/// <remarks>
/// Their numbers continue the scheme of the season 6 classes (base class * 4 + evolution step):
/// grow lancer 28/30/31, rune wizard 32/34/35 and illusion knight 36/38/39.
/// Their skills, items, master skill trees and quests are not part of these classes yet.
/// </remarks>
internal partial class CharacterClassInitialization
{
    /// <summary>
    /// Adds the classes of later seasons which are not in the configuration yet.
    /// </summary>
    /// <returns>The added classes.</returns>
    internal IReadOnlyList<CharacterClass> AddNewSeasonClasses()
    {
        var added = new List<CharacterClass>();
        bool IsMissing(CharacterClassNumber number) => this.GameConfiguration.CharacterClasses.All(c => c.Number != (byte)number);

        if (IsMissing(CharacterClassNumber.GrowLancer))
        {
            var shiningLancer = this.CreateShiningLancer();
            var mirageLancer = this.CreateMirageLancer(shiningLancer);
            var growLancer = this.CreateGrowLancer(CharacterClassNumber.GrowLancer, LocalizedString.FromResource(() => CharacterClassNames.GrowLancer), false, mirageLancer, true);
            added.AddRange([growLancer, mirageLancer, shiningLancer]);
        }

        if (IsMissing(CharacterClassNumber.RuneWizard))
        {
            var grandRuneMaster = this.CreateGrandRuneMaster();
            var runeSpellMaster = this.CreateRuneSpellMaster(grandRuneMaster);
            var runeWizard = this.CreateRuneWizard(CharacterClassNumber.RuneWizard, LocalizedString.FromResource(() => CharacterClassNames.RuneWizard), false, runeSpellMaster, true);
            added.AddRange([runeWizard, runeSpellMaster, grandRuneMaster]);
        }

        if (IsMissing(CharacterClassNumber.IllusionKnight))
        {
            var illusionMaster = this.CreateIllusionMaster();
            var mirageKnight = this.CreateMirageKnight(illusionMaster);
            var illusionKnight = this.CreateIllusionKnight(CharacterClassNumber.IllusionKnight, LocalizedString.FromResource(() => CharacterClassNames.IllusionKnight), false, mirageKnight, true);
            added.AddRange([illusionKnight, mirageKnight, illusionMaster]);
        }

        return added;
    }

    private CharacterClass CreateNewSeasonClass(CharacterClassNumber number, LocalizedString name, bool isMaster, CharacterClass? nextGenerationClass, bool canGetCreated, int homeMapId, byte creationAllowedFlag, short levelRequirementByCreation)
    {
        var result = this.Context.CreateNew<CharacterClass>();
        result.SetGuid((byte)number);
        this.GameConfiguration.CharacterClasses.Add(result);
        result.CanGetCreated = canGetCreated;
        result.HomeMap = this.GameConfiguration.Maps.FirstOrDefault(map => map.Number == homeMapId);
        result.Number = (byte)number;
        result.Name = name;
        result.CreationAllowedFlag = creationAllowedFlag;
        result.LevelRequirementByCreation = levelRequirementByCreation;
        result.IsMasterClass = isMaster;
        result.NextGenerationClass = nextGenerationClass;
        result.StatAttributes.Add(this.CreateStatAttributeDefinition(Stats.Level, 1, false));
        result.StatAttributes.Add(this.CreateStatAttributeDefinition(Stats.CurrentAbility, 1, false));
        result.StatAttributes.Add(this.CreateStatAttributeDefinition(Stats.IsInSafezone, 1, false));
        result.StatAttributes.Add(this.CreateStatAttributeDefinition(Stats.IsResting, 0, false));
        result.StatAttributes.Add(this.CreateStatAttributeDefinition(Stats.Resets, 0, false));
        result.StatAttributes.Add(this.CreateStatAttributeDefinition(Stats.NearbyPartyMemberCount, 0, false));

        this.AddCommonAttributeRelationships(result.AttributeCombinations);
        return result;
    }

    private void AddNewSeasonShieldAndPvpRelationships(CharacterClass characterClass, float attackRatePerAgility, float defenseRatePerAgility)
    {
        if (this.UseClassicPvp)
        {
            return;
        }

        var relationships = characterClass.AttributeCombinations;
        characterClass.StatAttributes.Add(this.CreateStatAttributeDefinition(Stats.CurrentShield, 1, false));

        relationships.Add(this.CreateAttributeRelationship(Stats.MaximumShield, 1.2f, Stats.TotalEnergy));
        relationships.Add(this.CreateAttributeRelationship(Stats.MaximumShield, 1.2f, Stats.TotalVitality));
        relationships.Add(this.CreateAttributeRelationship(Stats.MaximumShield, 1.2f, Stats.TotalAgility));
        relationships.Add(this.CreateAttributeRelationship(Stats.MaximumShield, 1.2f, Stats.TotalStrength));
        relationships.Add(this.CreateAttributeRelationship(Stats.MaximumShield, 1f, Stats.DefenseFinal));
        relationships.Add(this.CreateAttributeRelationship(Stats.MaximumShieldTemp, 2f, Stats.TotalLevel, InputOperator.Exponentiate));
        relationships.Add(this.CreateAttributeRelationship(Stats.MaximumShield, 1f / 30f, Stats.MaximumShieldTemp));

        relationships.Add(this.CreateAttributeRelationship(Stats.DefenseRatePvp, defenseRatePerAgility, Stats.TotalAgility));
        relationships.Add(this.CreateAttributeRelationship(Stats.DefenseRatePvp, 2, Stats.TotalLevel));

        relationships.Add(this.CreateAttributeRelationship(Stats.AttackRatePvp, attackRatePerAgility, Stats.TotalAgility));
        relationships.Add(this.CreateAttributeRelationship(Stats.AttackRatePvp, 3, Stats.TotalLevel));
    }
}
