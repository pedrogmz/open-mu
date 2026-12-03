// <copyright file="LegacyQuestRewardExtendedPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView.Quest;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The extended implementation of the <see cref="LegacyQuestRewardPlugIn"/>, which sends the new class of a character evolution in the whole byte.
/// The original clients expect the class number shifted by three bits, which leaves room for class numbers up to 31 only.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.LegacyQuestRewardExtendedPlugIn_Name), Description = nameof(PlugInResources.LegacyQuestRewardExtendedPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("8E1C2D44-5F0B-4C61-9A7E-3B2D6F4A1C90")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class LegacyQuestRewardExtendedPlugIn : LegacyQuestRewardPlugIn
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LegacyQuestRewardExtendedPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public LegacyQuestRewardExtendedPlugIn(RemotePlayer player)
        : base(player)
    {
    }

    /// <inheritdoc />
    protected override byte GetEvolutionClassValue(Player player)
    {
        return player.SelectedCharacter?.CharacterClass?.Number ?? 0;
    }
}
