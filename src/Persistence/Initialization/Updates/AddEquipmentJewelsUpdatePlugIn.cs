// <copyright file="AddEquipmentJewelsUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.Properties;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update adds the jewels of luck, excellent, socket, level, mystery, rebirth and cleansing, and the item rarities.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.AddEquipmentJewelsUpdatePlugIn_Name), Description = nameof(PlugInResources.AddEquipmentJewelsUpdatePlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("95F6B197-05A4-4197-A6B4-F694B5D325AA")]
public class AddEquipmentJewelsUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add equipment jewels and item rarities";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "This update adds the jewels of luck, excellent, socket, level, mystery, rebirth and cleansing, and the options of the item rarities. The jewels are not added to any drop.";

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        new EquipmentJewels(context, gameConfiguration).Initialize();
        return ValueTask.CompletedTask;
    }
}
