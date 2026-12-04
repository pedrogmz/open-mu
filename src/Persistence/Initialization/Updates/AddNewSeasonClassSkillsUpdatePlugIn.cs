// <copyright file="AddNewSeasonClassSkillsUpdatePlugIn.cs" company="MUnique">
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
/// This update adds the attack skills of the classes grow lancer, rune wizard and illusion knight with their skill books,
/// and lets these classes use the skills and scrolls of season 6 which they can learn as well.
/// </summary>
[PlugIn]
[Display(Name = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddNewSeasonClassSkillsUpdatePlugIn_Name), Description = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddNewSeasonClassSkillsUpdatePlugIn_Description), ResourceType = typeof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources))]
[Guid("3C1E3F0A-7A52-4F1B-9C2B-1E8D6B0A4D27")]
public class AddNewSeasonClassSkillsUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add skills of grow lancer, rune wizard and illusion knight";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "This update adds the attack skills of the classes grow lancer, rune wizard and illusion knight with their skill books, and lets these classes use the season 6 skills and skill books which they can learn as well. Existing skills and items with the same numbers are left unchanged.";

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 4, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    /// <remarks>
    /// The skill books get the item rule flags and a stat profile like the items of <see cref="AddNewSeasonClassItemsUpdatePlugIn"/>.
    /// </remarks>
    public override IEnumerable<UpdateDependency> DependsOn =>
    [
        typeof(AddNewSeasonClassItemsUpdatePlugIn).GUID,
    ];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        new SkillsInitializer(context, gameConfiguration).AddNewSeasonClassSkills();
        var addedBooks = new NewSeasonClassSkillBooks(context, gameConfiguration).AddNewSeasonClassSkillBooks();
        NewSeasonClassSkills.Apply(gameConfiguration);
        ItemRules.Apply(addedBooks);
        ItemStatProfiles.Apply(context, gameConfiguration);
        return ValueTask.CompletedTask;
    }
}
