// <copyright file="ListedItem.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Operations.Market;

using MUnique.OpenMU.Web.AdminPanel.Operations.Economy;

/// <summary>An item on the market.</summary>
/// <param name="Id">The identifier of the listing.</param>
/// <param name="Item">The item, or <c>null</c> if it's missing in the database.</param>
/// <param name="CharacterName">The name of the selling character.</param>
/// <param name="LoginName">The login name of the seller.</param>
/// <param name="Price">The price.</param>
/// <param name="CreatedAt">The UTC time at which the item was offered.</param>
/// <param name="ExpiresAt">The UTC time after which nobody can buy the item anymore.</param>
/// <param name="IsExpired">Whether the listing is expired and waits for its seller.</param>
public sealed record ListedItem(Guid Id, HeldItem? Item, string CharacterName, string LoginName, int Price, DateTime CreatedAt, DateTime ExpiresAt, bool IsExpired);
