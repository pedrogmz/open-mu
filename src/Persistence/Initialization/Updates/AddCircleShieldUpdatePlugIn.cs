// <copyright file="AddCircleShieldUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update adds the 'Circle Shield' buff skill of the grow lancer, its effect, and the skill as reward of the quest
/// of the grow lancer for the hero status.
/// </summary>
/// <remarks>
/// Characters who completed the quest before don't get the skill with this update.
/// </remarks>
[PlugIn]
[Display(Name = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddCircleShieldUpdatePlugIn_Name), Description = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddCircleShieldUpdatePlugIn_Description), ResourceType = typeof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources))]
[Guid("ECEB8223-0AFD-4720-897E-9B596F536A8F")]
public class AddCircleShieldUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug-in name.
    /// </summary>
    internal const string PlugInName = "Add Circle Shield of the grow lancer";

    /// <summary>
    /// The plug-in description.
    /// </summary>
    internal const string PlugInDescription = "This update adds the buff skill 'Circle Shield' of the grow lancer and its effect. The grow lancer gets the skill with the quest for the hero status. While the buff is active, a player who hits the grow lancer may lose AG.";

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    /// <remarks>
    /// The quests of the grow lancer are added by <see cref="AddNewSeasonClassQuestsUpdatePlugIn"/>, and the
    /// buff skills of the classes of later seasons by <see cref="AddNewSeasonClassMasterTreesUpdatePlugIn"/>.
    /// </remarks>
    public override IEnumerable<UpdateDependency> DependsOn =>
    [
        typeof(AddNewSeasonClassQuestsUpdatePlugIn).GUID,
        typeof(AddNewSeasonClassMasterTreesUpdatePlugIn).GUID,
    ];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        new SkillsInitializer(context, gameConfiguration).AddCircleShield();
        new Quests(context, gameConfiguration).AddNewSeasonClassQuestSkillRewards();
        return ValueTask.CompletedTask;
    }
}
