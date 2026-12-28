// <copyright file="GuardPhrasesConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.GuardPhrases;

using MUnique.OpenMU.DataModel.Composition;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Interfaces;

/// <summary>
/// Configuration for the <see cref="GuardPhrasesFeaturePlugIn"/>.
/// </summary>
public class GuardPhrasesConfiguration
{
    /// <summary>
    /// Gets or sets the NPCs which say the phrases.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.GuardPhrasesConfiguration_Guards_Name), Description = nameof(PlugInResources.GuardPhrasesConfiguration_Guards_Description))]
    public ICollection<MonsterDefinition> Guards { get; set; } = new List<MonsterDefinition>();

    /// <summary>
    /// Gets or sets the phrases, of which a random one is said each time a player talks to a guard.
    /// </summary>
    [MemberOfAggregate]
    [ScaffoldColumn(true)]
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.GuardPhrasesConfiguration_Phrases_Name), Description = nameof(PlugInResources.GuardPhrasesConfiguration_Phrases_Description))]
    public ICollection<GuardPhrase> Phrases { get; set; } = new List<GuardPhrase>();
}
