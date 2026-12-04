// <copyright file="ShowCreatedCharacterExtendedPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView.Character;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.Views.Character;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.Packets;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The extended implementation of the <see cref="IShowCreatedCharacterPlugIn"/>, which sends the class of the created character in the whole byte.
/// The original packet shifts the class number by three bits, which leaves room for class numbers up to 31 only.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.ShowCreatedCharacterExtendedPlugIn_Name), Description = nameof(PlugInResources.ShowCreatedCharacterExtendedPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("3F6A9B27-0D4E-4E8B-B1C5-7A92E0D6F318")]
[MinimumClient(106, 3, ClientLanguage.Invariant)]
public class ShowCreatedCharacterExtendedPlugIn : IShowCreatedCharacterPlugIn
{
    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="ShowCreatedCharacterExtendedPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public ShowCreatedCharacterExtendedPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc/>
    public async ValueTask ShowCreatedCharacterAsync(Character character)
    {
        var connection = this._player.Connection;
        if (connection is null)
        {
            return;
        }

        int Write()
        {
            var size = CharacterCreationSuccessfulExtendedRef.Length;
            var span = connection.Output.GetSpan(size)[..size];
            var packet = new CharacterCreationSuccessfulExtendedRef(span)
            {
                CharacterName = character.Name,
                CharacterSlot = character.CharacterSlot,
                Level = (ushort)(character.Attributes.FirstOrDefault(a => a.Definition == Stats.Level)?.Value ?? 0),
                Class = (CharacterClassNumber)character.CharacterClass!.Number,
                CharacterStatus = (byte)character.CharacterStatus,
            };

            packet.PreviewData.Fill(0xFF);
            return size;
        }

        await connection.SendAsync(Write).ConfigureAwait(false);
    }
}
