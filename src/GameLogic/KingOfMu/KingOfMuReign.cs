// <copyright file="KingOfMuReign.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.KingOfMu;

/// <summary>
/// The time in which a player holds the throne for its guild, without interruption.
/// </summary>
/// <param name="King">The player on the throne.</param>
/// <param name="CharacterId">The identifier of the character on the throne.</param>
/// <param name="CharacterName">The name of the character on the throne.</param>
/// <param name="GuildId">The identifier of the guild for which the throne was taken.</param>
/// <param name="GuildName">The name of the guild for which the throne was taken.</param>
/// <param name="StartedAtUtc">The time at which the throne was taken.</param>
public sealed record KingOfMuReign(Player King, Guid CharacterId, string CharacterName, uint GuildId, string GuildName, DateTime StartedAtUtc);
