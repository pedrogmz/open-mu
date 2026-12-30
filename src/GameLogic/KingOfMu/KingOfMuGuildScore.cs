// <copyright file="KingOfMuGuildScore.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.KingOfMu;

/// <summary>
/// The total time in which a guild held the throne.
/// </summary>
/// <param name="GuildId">The identifier of the guild.</param>
/// <param name="GuildName">The name of the guild.</param>
/// <param name="HoldingTime">The total time.</param>
public sealed record KingOfMuGuildScore(uint GuildId, string GuildName, TimeSpan HoldingTime);
