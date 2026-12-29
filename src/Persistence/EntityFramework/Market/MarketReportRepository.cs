// <copyright file="MarketReportRepository.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.EntityFramework.Market;

using System.Data;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using MUnique.OpenMU.Persistence.EntityFramework.Economy;
using MUnique.OpenMU.Persistence.Market;
using Npgsql;
using NpgsqlTypes;

/// <summary>Reads the listings and transactions of the market with queries, so that no account has to be loaded.</summary>
public sealed class MarketReportRepository : IMarketReportRepository
{
    /// <summary>The open listings which match the filter, except for its state. The numbers are the values of the enumerations.</summary>
    private const string Listings = """
        WITH listing AS (
            SELECT l.*, a."LoginName" AS login, c."Name"::text AS name, l."ExpiresAt" <= @time AS expired
            FROM data."MarketListing" l
                JOIN data."Account" a ON a."Id" = l."AccountId"
                JOIN data."Character" c ON c."Id" = l."CharacterId"
            WHERE l."Status" = 0
                AND (@seller IS NULL OR position(lower(@seller) IN lower(c."Name"::text)) > 0 OR position(lower(@seller) IN lower(a."LoginName")) > 0)
                AND (@definitions IS NULL OR EXISTS (SELECT 1 FROM data."Item" d WHERE d."ItemStorageId" = l."DepositId" AND d."DefinitionId" = ANY(@definitions)))
        )
        """;

    /// <summary>The transactions which match the filter. Characters and accounts could have been deleted in the meantime.</summary>
    private const string Transactions = """
        WITH entry AS (
            SELECT t.*, sc."Name"::text AS "SellerCurrentName", sa."LoginName" AS "SellerLoginName",
                bc."Name"::text AS "BuyerCurrentName", ba."LoginName" AS "BuyerLoginName"
            FROM data."MarketTransaction" t
                LEFT JOIN data."Character" sc ON sc."Id" = t."SellerCharacterId"
                LEFT JOIN data."Account" sa ON sa."Id" = t."SellerAccountId"
                LEFT JOIN data."Character" bc ON bc."Id" = t."BuyerCharacterId"
                LEFT JOIN data."Account" ba ON ba."Id" = t."BuyerAccountId"
            WHERE (@kind IS NULL OR t."Kind" = @kind)
                AND (@since IS NULL OR t."Timestamp" >= @since)
                AND (@until IS NULL OR t."Timestamp" <= @until)
                AND (@items IS NULL OR EXISTS (SELECT 1 FROM unnest(@items) text WHERE position(lower(text) IN lower(t."ItemDescription")) > 0))
                AND (@player IS NULL OR EXISTS (
                    SELECT 1 FROM unnest(ARRAY[t."SellerName", t."BuyerName", sc."Name"::text, bc."Name"::text, sa."LoginName", ba."LoginName"]) name
                    WHERE position(lower(@player) IN lower(name)) > 0))
        )
        """;

    /// <inheritdoc />
    public ValueTask<StoredMarketListingPage> GetListingsAsync(MarketListingFilter filter, TimeSpan maximumClockInterval, int offset, int limit, CancellationToken cancellationToken = default)
        => ReadAsync(
            async context =>
            {
                // Nothing expires while the market is closed: when it opens again, the listings get this time back.
                var now = DateTime.UtcNow;
                var clock = await context.Database.SqlQueryRaw<DateTime>("""SELECT "LastOpenAt" AS "Value" FROM data."MarketClock" """).ToListAsync(cancellationToken).ConfigureAwait(false);
                var time = clock.Count > 0 && now - clock[0] > maximumClockInterval ? clock[0] : now;

                object[] CreateParameters() =>
                [
                    new NpgsqlParameter("time", time),
                    CreateParameter("seller", NpgsqlDbType.Text, Normalize(filter.Seller)),
                    CreateParameter("definitions", NpgsqlDbType.Array | NpgsqlDbType.Uuid, filter.DefinitionIds?.ToArray()),
                ];

                var totals = await context.Database.SqlQueryRaw<MarketListingTotalsRow>(
                    $"""
                    {Listings}
                    SELECT (count(*) FILTER (WHERE NOT expired))::int AS "ForSale", (count(*) FILTER (WHERE expired))::int AS "Expired" FROM listing
                    """,
                    CreateParameters()).ToListAsync(cancellationToken).ConfigureAwait(false);
                var rows = await context.Database.SqlQueryRaw<MarketListingRow>(
                    $"""
                    {Listings}
                    SELECT l."Id" AS "ListingId", l."Price", l."CreatedAt", l."ExpiresAt", l.expired AS "IsExpired",
                        l.login AS "LoginName", l.name AS "CharacterName", 4 AS "Place",
                        coalesce(i."Id", @none) AS "Id", coalesce(i."DefinitionId", @none) AS "DefinitionId",
                        coalesce(i."ItemSlot", 0)::smallint AS "Slot", coalesce(i."Level", 0)::smallint AS "Level",
                        coalesce(i."Durability", 0)::float8 AS "Durability", coalesce(i."HasSkill", false) AS "HasSkill",
                        coalesce(i."SocketCount", 0) AS "SocketCount", {EconomyRepository.OptionColumns}
                    FROM listing l
                        LEFT JOIN LATERAL (SELECT * FROM data."Item" d WHERE d."ItemStorageId" = l."DepositId" ORDER BY d."Id" LIMIT 1) i ON true
                    WHERE @expired IS NULL OR l.expired = @expired
                    ORDER BY CASE @order WHEN 1 THEN l."Price" WHEN 2 THEN -l."Price" END, CASE @order WHEN 3 THEN l."ExpiresAt" END, l."CreatedAt" DESC, l."Id"
                    OFFSET @offset LIMIT @limit
                    """,
                    [
                        .. CreateParameters(),
                        new NpgsqlParameter("none", Guid.Empty),
                        CreateParameter("expired", NpgsqlDbType.Boolean, filter.IsExpired),
                        new NpgsqlParameter("order", (int)filter.Order),
                        new NpgsqlParameter("offset", offset),
                        new NpgsqlParameter("limit", limit),
                    ]).ToListAsync(cancellationToken).ConfigureAwait(false);
                var total = totals.Single();
                return new StoredMarketListingPage(rows.Select(row => row.ToListing()).ToList(), total.ForSale, total.Expired);
            },
            cancellationToken);

    /// <inheritdoc />
    public ValueTask<StoredMarketTransactionPage> GetTransactionsAsync(MarketTransactionFilter filter, int offset, int limit, CancellationToken cancellationToken = default)
        => ReadAsync(
            async context =>
            {
                object[] CreateParameters() =>
                [
                    CreateParameter("kind", NpgsqlDbType.Integer, (int?)filter.Kind),
                    CreateParameter("since", NpgsqlDbType.TimestampTz, filter.Since),
                    CreateParameter("until", NpgsqlDbType.TimestampTz, filter.Until),
                    CreateParameter("items", NpgsqlDbType.Array | NpgsqlDbType.Text, filter.ItemTexts?.ToArray()),
                    CreateParameter("player", NpgsqlDbType.Text, Normalize(filter.Player)),
                ];

                var totals = await context.Database.SqlQueryRaw<MarketTransactionTotalsRow>(
                    $"""
                    {Transactions}
                    SELECT count(*)::int AS "Total", (count(*) FILTER (WHERE "Kind" = 0))::int AS "Sales",
                        coalesce(sum("Price") FILTER (WHERE "Kind" = 0), 0)::bigint AS "SalesPrice",
                        coalesce(sum("Commission") FILTER (WHERE "Kind" = 0), 0)::bigint AS "Commission"
                    FROM entry
                    """,
                    CreateParameters()).ToListAsync(cancellationToken).ConfigureAwait(false);
                var rows = await context.Database.SqlQueryRaw<MarketTransactionRow>(
                    $"""
                    {Transactions}
                    SELECT "Id", "Kind", "Timestamp", "SellerName", "SellerCurrentName", "SellerLoginName", "BuyerName", "BuyerCurrentName", "BuyerLoginName",
                        "ItemId", "ItemDescription", "Price", "Commission"
                    FROM entry
                    ORDER BY "Timestamp" DESC, "Id"
                    OFFSET @offset LIMIT @limit
                    """,
                    [.. CreateParameters(), new NpgsqlParameter("offset", offset), new NpgsqlParameter("limit", limit)]).ToListAsync(cancellationToken).ConfigureAwait(false);
                var total = totals.Single();
                return new StoredMarketTransactionPage(rows.Select(row => row.ToTransaction()).ToList(), total.Total, total.Sales, total.SalesPrice, total.Commission);
            },
            cancellationToken);

    private static string? Normalize(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static NpgsqlParameter CreateParameter(string name, NpgsqlDbType type, object? value) => new(name, type) { Value = value ?? DBNull.Value };

    /// <summary>Runs the queries of a page with one snapshot of the database.</summary>
    private static async ValueTask<T> ReadAsync<T>(Func<DbContext, Task<T>> read, CancellationToken cancellationToken)
    {
        await using var context = new EntityDataContext();
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken).ConfigureAwait(false);
        return await read(context).ConfigureAwait(false);
    }
}
