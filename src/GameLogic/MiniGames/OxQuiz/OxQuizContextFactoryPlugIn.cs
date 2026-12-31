// <copyright file="OxQuizContextFactoryPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Creates the <see cref="OxQuizContext"/> for mini games of the type <see cref="MiniGameType.OxQuiz"/>.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.OxQuizContextFactoryPlugIn_Name), Description = nameof(PlugInResources.OxQuizContextFactoryPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("5E2C9A47-8D13-4E0B-B6C4-91D07A3F2E58")]
public sealed class OxQuizContextFactoryPlugIn : IMiniGameContextFactoryPlugIn
{
    /// <inheritdoc />
    public MiniGameType Key => MiniGameType.OxQuiz;

    /// <inheritdoc />
    public MiniGameContext CreateContext(MiniGameMapKey key, MiniGameDefinition definition, IGameContext gameContext, IMapInitializer mapInitializer)
        => new OxQuizContext(key, definition, gameContext, mapInitializer);
}
