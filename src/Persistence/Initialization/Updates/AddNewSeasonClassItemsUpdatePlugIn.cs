// <copyright file="AddNewSeasonClassItemsUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.Items;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update adds the items of the classes grow lancer, rune wizard and illusion knight, up to their third class:
/// weapons, shields, armor sets, wings and cloaks. Items of season 6 which these classes can use as well get these classes.
/// </summary>
[PlugIn]
[Display(Name = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddNewSeasonClassItemsUpdatePlugIn_Name), Description = nameof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources.AddNewSeasonClassItemsUpdatePlugIn_Description), ResourceType = typeof(MUnique.OpenMU.Persistence.Initialization.Properties.PlugInResources))]
[Guid("B655F686-535D-4363-930D-F30753CE8149")]
public class AddNewSeasonClassItemsUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add items of grow lancer, rune wizard and illusion knight";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "This update adds the items of the classes grow lancer, rune wizard and illusion knight, up to their third class: their weapons, shields, armor sets with set bonuses, wings and cloaks. Items of season 6 which these classes can use as well, like rings, pendants and pets, get these classes. Existing items with the same numbers are left unchanged.";

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    /// <remarks>
    /// The items are for the classes which <see cref="AddNewSeasonClassesUpdatePlugIn"/> adds. Like the fourth wings,
    /// they get the movement speed attributes, the item rule flags and a stat profile, so these have to exist first.
    /// </remarks>
    public override IEnumerable<UpdateDependency> DependsOn =>
    [
        typeof(AddNewSeasonClassesUpdatePlugIn).GUID,
        typeof(AddFourthWingsUpdatePlugIn).GUID,
    ];

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        var addedItems = new List<DataModel.Configuration.Items.ItemDefinition>();
        addedItems.AddRange(new Weapons(context, gameConfiguration).AddNewSeasonClassWeapons());
        addedItems.AddRange(new Armors(context, gameConfiguration).AddNewSeasonClassArmors());
        addedItems.AddRange(new Wings(context, gameConfiguration).AddNewSeasonClassWings());
        NewSeasonClassItems.Apply(gameConfiguration);
        ItemRules.Apply(addedItems);
        ItemStatProfiles.Apply(context, gameConfiguration);
        return ValueTask.CompletedTask;
    }
}
