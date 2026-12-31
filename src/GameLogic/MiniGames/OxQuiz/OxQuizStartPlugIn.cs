// <copyright file="OxQuizStartPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This plugin starts the OX event, a quiz in which the players answer by standing on one of two fields.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.OxQuizStartPlugIn_Name), Description = nameof(PlugInResources.OxQuizStartPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("A6F0B3D1-5C0E-4B57-9A0A-2F7F1B5E6C11")]
public sealed class OxQuizStartPlugIn : MiniGameStartBasePlugIn<OxQuizStartConfiguration, OxQuizGameServerState>, IDisabledByDefault
{
    /// <inheritdoc />
    public override MiniGameType Key => MiniGameType.OxQuiz;

    /// <summary>
    /// Gets the active plugin of the game context.
    /// </summary>
    /// <param name="gameContext">The game context.</param>
    /// <returns>The plugin; <c>null</c>, if it's not active.</returns>
    public static OxQuizStartPlugIn? GetActive(IGameContext gameContext)
        => gameContext.PlugInManager.GetStrategy<MiniGameType, IPeriodicMiniGameStartPlugIn>(MiniGameType.OxQuiz) as OxQuizStartPlugIn;

    /// <inheritdoc />
    public override object CreateDefaultConfig() => OxQuizStartConfiguration.Default;

    /// <summary>
    /// Draws the questions of the next event.
    /// </summary>
    /// <param name="gameContext">The game context.</param>
    /// <param name="configuration">The configuration with the questions.</param>
    /// <returns>The drawn questions.</returns>
    public IReadOnlyList<OxQuizQuestion> DrawQuestions(IGameContext gameContext, OxQuizStartConfiguration configuration)
        => this.GetStateByGameContext(gameContext).Questions.Draw(configuration.Questions, configuration.MaximumQuestions);

    /// <inheritdoc />
    protected override OxQuizGameServerState CreateState(IGameContext gameContext) => new(gameContext);
}
