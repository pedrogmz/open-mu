// <copyright file="OxQuizRegistrationPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.PlayerActions.MiniGames;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.GameLogic.Views.NPC;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Handles talking to the guard who registers the players for the OX event.
/// </summary>
/// <remarks>
/// While the event is not active, or when it's talked to one of these guards on the map of the event, it's an ordinary guard.
/// </remarks>
[PlugIn]
[Display(Name = nameof(PlugInResources.OxQuizRegistrationPlugIn_Name), Description = nameof(PlugInResources.OxQuizRegistrationPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("C1D7E0B4-3A69-4F82-8E25-6B0F94A7D3C2")]
public class OxQuizRegistrationPlugIn : NpcTalkPlugInBase
{
    /// <summary>
    /// The number of the Arena Guard.
    /// </summary>
    internal const short ArenaGuardNumber = 239;

    /// <inheritdoc />
    public override short DefaultNpcNumber => ArenaGuardNumber;

    /// <inheritdoc />
    protected override async ValueTask PlayerTalksToConfiguredNpcAsync(Player player, NonPlayerCharacter npc, NpcTalkEventArgs eventArgs)
    {
        if (OxQuizStartPlugIn.GetActive(player.GameContext) is not { Configuration: { } configuration } startPlugIn
            || !startPlugIn.IsEnabledOn(player.GameContext)
            || player.GetSuitableMiniGameDefinition(MiniGameType.OxQuiz, 1) is not { } definition
            || npc.CurrentMap.Definition == definition.Entrance?.Map)
        {
            return;
        }

        eventArgs.HasBeenHandled = true;
        var game = player.GameContext.MiniGames.TryGetRunningMiniGame(definition, null);
        if (game is { State: MiniGameState.Open })
        {
            // The client keeps the window open until the player participates or closes it. The request to
            // participate is only accepted as long as the player is assigned to this NPC.
            eventArgs.LeavesDialogOpen = true;
            var isSpecialCharacter = player.SelectedCharacter?.IsSpecialCharacter() is true;
            var registration = new OxQuizRegistration(
                (game.EnterEndsAtUtc - DateTime.UtcNow).AtLeast(TimeSpan.Zero),
                (game as OxQuizContext)?.RegisteredPlayerCount ?? game.PlayerCount,
                definition.MinimumPlayerCount,
                definition.MaximumPlayerCount,
                isSpecialCharacter ? definition.MinimumSpecialCharacterLevel : definition.MinimumCharacterLevel,
                configuration.MaximumQuestions,
                configuration.AnswerTime);
            await player.InvokeViewPlugInAsync<IOxQuizViewPlugIn>(p => p.ShowRegistrationAsync(registration)).ConfigureAwait(false);
            return;
        }

        var message = GetClosedMessage(player, startPlugIn, configuration);
        await player.InvokeViewPlugInAsync<IShowMessageOfObjectPlugIn>(p => p.ShowMessageOfObjectAsync(message, npc)).ConfigureAwait(false);
    }

    private static string GetClosedMessage(Player player, OxQuizStartPlugIn startPlugIn, OxQuizStartConfiguration configuration)
    {
        if (startPlugIn.IsEventActive(player.GameContext))
        {
            return player.GetLocalizedMessage(nameof(PlayerMessage.OxQuizAlreadyRunning));
        }

        var now = DateTime.UtcNow;
        if (configuration.GetNextStartUtc(now, player.GameContext.ServerTimeZone) is not { } nextStart)
        {
            return player.GetLocalizedMessage(nameof(PlayerMessage.OxQuizNotPlanned));
        }

        var minutes = (int)Math.Ceiling((nextStart - now).TotalMinutes);
        return player.GetLocalizedMessage(nameof(PlayerMessage.OxQuizNextStartFormat), minutes / 60, minutes % 60);
    }
}
