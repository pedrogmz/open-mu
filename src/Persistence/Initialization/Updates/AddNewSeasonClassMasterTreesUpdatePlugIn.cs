// <copyright file="AddNewSeasonClassMasterTreesUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.Items;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update adds the buff skills and the master skill trees of the classes grow lancer, rune wizard and illusion knight,
/// with the books of the buff skills, and adds the buff skills of the rune wizard as rewards of its class evolution quests.
/// </summary>
[PlugIn]
[Display(Name = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddNewSeasonClassMasterTreesUpdatePlugIn_Name), Description = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddNewSeasonClassMasterTreesUpdatePlugIn_Description), ResourceType = typeof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources))]
[Guid("167496B1-590B-43D1-9774-A2C15B619DF7")]
public class AddNewSeasonClassMasterTreesUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add master skill trees of grow lancer, rune wizard and illusion knight";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "This update adds the buff skills and the master skill trees (ranks 1 to 5) of the classes grow lancer, rune wizard and illusion knight, the books of the buff skills, and the buff skills of the rune wizard as rewards of its class evolution quests. The third classes can learn the common master skills of season 6 as well.";

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 4, 14, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    public override IEnumerable<UpdateDependency> DependsOn =>
    [
        typeof(AddNewSeasonClassSkillsUpdatePlugIn).GUID,
        typeof(AddNewSeasonClassQuestsUpdatePlugIn).GUID,
    ];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        new SkillsInitializer(context, gameConfiguration).AddNewSeasonClassMasterTrees();
        var addedBooks = new NewSeasonClassSkillBooks(context, gameConfiguration).AddNewSeasonClassBuffSkillBooks();
        ItemRules.Apply(addedBooks);
        ItemStatProfiles.Apply(context, gameConfiguration);
        new Quests(context, gameConfiguration).AddNewSeasonClassQuestSkillRewards();
        return ValueTask.CompletedTask;
    }
}
