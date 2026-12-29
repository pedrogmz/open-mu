// <copyright file="MarketTrader.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Market;

/// <summary>A seller or buyer of a transaction.</summary>
/// <param name="Name">The name of the character at the time of the transaction.</param>
/// <param name="CurrentName">The current name of the character, or <c>null</c> if it was deleted.</param>
/// <param name="LoginName">The login name, or <c>null</c> if the account was deleted.</param>
public sealed record MarketTrader(string Name, string? CurrentName, string? LoginName);
