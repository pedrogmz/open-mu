// <copyright file="AddOxQuizUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence.Initialization.Properties;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Events;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update adds the data of the OX event, including the coliseum in the terrain of the arena.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.AddOxQuizUpdatePlugIn_Name), Description = nameof(PlugInResources.AddOxQuizUpdatePlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("2D6B8F13-90E4-4C7A-B5D8-7F4E1A03C96B")]
public class AddOxQuizUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Add OX event";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "This update adds the definition of the OX event, its guards in Lorencia and in the arena, and the coliseum to the terrain of the arena.";

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override bool IsMandatory => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2026, 12, 31, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        foreach (var arena in gameConfiguration.Maps.Where(map => map is { Number: Arena.Number, Discriminator: 0 }))
        {
            arena.UpdateTerrainFromResources();
        }

        new OxQuizInitializer(context, gameConfiguration).Initialize();
        return ValueTask.CompletedTask;
    }
}
