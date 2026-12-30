// <copyright file="KingOfMuChatCommandPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.ChatCommands;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.KingOfMu;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// A chat command for guild masters, which takes the throne of the King of MU event.
/// </summary>
[Guid("9D3F8AEA-740E-4C99-94D1-54EDBD7D3B42")]
[PlugIn]
[Display(Name = nameof(PlugInResources.KingOfMuChatCommandPlugIn_Name), Description = nameof(PlugInResources.KingOfMuChatCommandPlugIn_Description), ResourceType = typeof(PlugInResources))]
[ChatCommandHelp(Command, CharacterStatus.Normal)]
public class KingOfMuChatCommandPlugIn : IChatCommandPlugIn
{
    private const string Command = "/rey";

    /// <inheritdoc />
    public string Key => Command;

    /// <inheritdoc />
    public CharacterStatus MinCharacterStatusRequirement => CharacterStatus.Normal;

    /// <inheritdoc />
    public async ValueTask HandleCommandAsync(Player player, string command)
    {
        if (player.GameContext.PlugInManager.GetActivePlugInsOf<IPeriodicTaskPlugIn>().OfType<KingOfMuPlugIn>().FirstOrDefault() is { } kingOfMu)
        {
            await kingOfMu.TakeThroneAsync(player).ConfigureAwait(false);
        }
        else
        {
            await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.KingOfMuNotActive)).ConfigureAwait(false);
        }
    }
}
