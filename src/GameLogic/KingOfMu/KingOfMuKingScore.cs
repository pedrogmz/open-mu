// <copyright file="KingOfMuKingScore.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.KingOfMu;

/// <summary>
/// The total time in which a character held the throne.
/// </summary>
/// <param name="CharacterId">The identifier of the character.</param>
/// <param name="CharacterName">The name of the character.</param>
/// <param name="GuildName">The name of the guild for which it held the throne the last time.</param>
/// <param name="HoldingTime">The total time.</param>
public sealed record KingOfMuKingScore(Guid CharacterId, string CharacterName, string GuildName, TimeSpan HoldingTime);
