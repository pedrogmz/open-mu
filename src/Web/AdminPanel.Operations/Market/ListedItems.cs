// <copyright file="ListedItems.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Operations.Market;

/// <summary>A page of the items on the market.</summary>
/// <param name="IsOpen">Whether the plugin of the market is active.</param>
/// <param name="Items">The items of the page.</param>
/// <param name="Total">The number of all found items.</param>
/// <param name="ForSale">The number of items which are for sale, regardless of the state which was searched.</param>
/// <param name="Expired">The number of expired items, regardless of the state which was searched.</param>
public sealed record ListedItems(bool IsOpen, IReadOnlyList<ListedItem> Items, int Total, int ForSale, int Expired);
