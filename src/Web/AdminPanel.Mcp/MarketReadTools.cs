// <copyright file="MarketReadTools.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Mcp;

using System.ComponentModel;
using System.Text.Json.Nodes;
using System.Threading;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.Persistence.Market;
using MUnique.OpenMU.Web.AdminPanel.Operations;
using MUnique.OpenMU.Web.AdminPanel.Operations.Market;

/// <summary>Thin MCP adapters to read the items and transactions of the market of the players.</summary>
[McpServerToolType]
public sealed class MarketReadTools
{
    private MarketReadTools()
    {
    }

    /// <summary>Find the items which players offer on the market, including the expired ones which wait for their seller.</summary>
    /// <param name="operations">The shared operations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="item">Part of the item name.</param>
    /// <param name="seller">Part of the name of the selling character or its account.</param>
    /// <param name="expired">True for expired items only, false for items which are for sale only.</param>
    /// <param name="order">The order.</param>
    /// <param name="offset">Number of items to skip.</param>
    /// <param name="limit">Maximum items, 1-100.</param>
    /// <returns>The safe operation result.</returns>
    [McpServerTool(Name = "market_listings", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Find the items which players offer on the market, including the expired ones which wait for their seller. Prices are in WCoinC.")]
    [Authorize(Roles = "Viewer")]
    [ExposesOperation(typeof(MarketOperations), nameof(MarketOperations.GetListingsAsync))]
    public static ValueTask<JsonObject> MarketListingsAsync(
        [FromServices] MarketOperations operations,
        CancellationToken cancellationToken,
        [Description("Optional part of the item name, in any language.")] string? item = null,
        [Description("Optional part of the name of the selling character or its account.")] string? seller = null,
        [Description("True for expired items only, false for items which are for sale only.")] bool? expired = null,
        [Description("The order.")] MarketListingOrder order = MarketListingOrder.Newest,
        [Description("Number of items to skip.")] int offset = 0,
        [Description("Maximum items, 1-100.")] int limit = 50)
        => AdminToolExecution.ExecuteAsync(async () =>
        {
            var listings = await operations.GetListingsAsync(new MarketListingSearch(item, seller, expired, order), offset, limit, cancellationToken).ConfigureAwait(false);
            var items = listings.Items.Select(listing => new
            {
                listing.Id,
                name = listing.Item?.Description.Name,
                options = listing.Item?.Description.Options,
                pieces = listing.Item?.Pieces,
                itemId = listing.Item?.Id,
                listing.CharacterName,
                listing.LoginName,
                listing.Price,
                listing.CreatedAt,
                listing.ExpiresAt,
                listing.IsExpired,
            });
            var result = AdminReadResult.Page(items, listings.Total, offset, limit);
            result["isOpen"] = listings.IsOpen;
            result["forSale"] = listings.ForSale;
            result["expired"] = listings.Expired;
            return result;
        });

    /// <summary>Find the sales on the market and the items which went back to their seller, starting with the newest one.</summary>
    /// <param name="operations">The shared operations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="kind">The kind of transaction.</param>
    /// <param name="item">Part of the item name.</param>
    /// <param name="player">Part of the name of the seller, the buyer, or one of their accounts.</param>
    /// <param name="since">Inclusive lower bound of the time.</param>
    /// <param name="until">Inclusive upper bound of the time.</param>
    /// <param name="offset">Number of transactions to skip.</param>
    /// <param name="limit">Maximum transactions, 1-100.</param>
    /// <returns>The safe operation result.</returns>
    [McpServerTool(Name = "market_transactions", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Find the sales on the market and the items which went back to their seller, starting with the newest one. Prices are in WCoinC. The totals count all found transactions.")]
    [Authorize(Roles = "Viewer")]
    [ExposesOperation(typeof(MarketOperations), nameof(MarketOperations.GetTransactionsAsync))]
    public static ValueTask<JsonObject> MarketTransactionsAsync(
        [FromServices] MarketOperations operations,
        CancellationToken cancellationToken,
        [Description("Optional kind: Sale, Withdrawal (taken back before it expired) or Expiration (taken back after it expired).")] MarketTransactionKind? kind = null,
        [Description("Optional part of the item name, in any language, or of the English description of the item.")] string? item = null,
        [Description("Optional part of the name of the seller, the buyer, or one of their accounts.")] string? player = null,
        [Description("Optional inclusive lower bound of the time.")] DateTimeOffset? since = null,
        [Description("Optional inclusive upper bound of the time.")] DateTimeOffset? until = null,
        [Description("Number of transactions to skip.")] int offset = 0,
        [Description("Maximum transactions, 1-100.")] int limit = 50)
        => AdminToolExecution.ExecuteAsync(async () =>
        {
            var page = await operations.GetTransactionsAsync(new MarketTransactionSearch(kind, item, player, since?.UtcDateTime, until?.UtcDateTime), offset, limit, cancellationToken).ConfigureAwait(false);
            var transactions = page.Transactions.Select(transaction => new
            {
                transaction.Id,
                kind = transaction.Kind.ToString(),
                transaction.Timestamp,
                transaction.Seller,
                transaction.Buyer,
                transaction.ItemId,
                item = transaction.ItemDescription,
                transaction.Price,
                transaction.Commission,
            });
            var result = AdminReadResult.Page(transactions, page.Total, offset, limit);
            result["sales"] = page.Sales;
            result["salesPrice"] = page.SalesPrice;
            result["commission"] = page.Commission;
            return result;
        });
}
