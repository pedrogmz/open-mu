// <copyright file="StartOxQuizEventChatCommandPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.ChatCommands;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// A chat command plugin which starts the OX event.
/// </summary>
[Guid("7B94E1D6-2C5F-4A38-9D0B-E8A3F6517C04")]
[PlugIn]
[Display(Name = nameof(PlugInResources.StartOxQuizEventChatCommandPlugIn_Name), Description = nameof(PlugInResources.StartOxQuizEventChatCommandPlugIn_Description), ResourceType = typeof(PlugInResources))]
[ChatCommandHelp(Command, CharacterStatus.GameMaster)]
public class StartOxQuizEventChatCommandPlugIn : StartMiniGameEventChatCommandPlugInBase
{
    private const string Command = "/startox";

    /// <inheritdoc />
    public override string Key => Command;

    /// <inheritdoc />
    protected override MiniGameType MiniGameType => MiniGameType.OxQuiz;
}
