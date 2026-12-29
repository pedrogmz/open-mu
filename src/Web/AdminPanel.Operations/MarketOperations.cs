// <copyright file="MarketOperations.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Operations;

using System.Globalization;
using System.Threading;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic.Market;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.Persistence.AdminAuth;
using MUnique.OpenMU.Persistence.Market;
using MUnique.OpenMU.Web.AdminPanel.Operations.Economy;
using MUnique.OpenMU.Web.AdminPanel.Operations.Market;

/// <summary>Shows the items on the market of the players, and its transactions. They only read the database.</summary>
/// <param name="repository">The repository.</param>
/// <param name="configurations">The active game configuration.</param>
/// <param name="persistence">The persistence provider.</param>
/// <param name="executor">The authorization executor.</param>
public sealed class MarketOperations(
    IMarketReportRepository repository,
    IDataSource<GameConfiguration> configurations,
    IPersistenceContextProvider persistence,
    AdminOperationExecutor executor)
{
    private const int MaximumTextLength = 100;

    /// <summary>The names of an item for its levels are separated by this character.</summary>
    private const char LevelNameSeparator = ';';

    /// <summary>Finds the items which are on the market, including the expired ones which wait for their seller.</summary>
    /// <param name="search">What to find.</param>
    /// <param name="offset">The page offset.</param>
    /// <param name="limit">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    [AdminOperation(AdminRole.Viewer)]
    public async ValueTask<ListedItems> GetListingsAsync(MarketListingSearch search, int offset, int limit, CancellationToken cancellationToken)
    {
        await executor.RequireAsync(AdminRoles.Viewer, cancellationToken).ConfigureAwait(false);
        AdminReadResult.ValidatePage(offset, limit);
        ValidateTexts(search.Item, search.Seller);
        using var read = new ConfigurationReadScope();
        await read.LoadAsync(persistence, configurations, cancellationToken).ConfigureAwait(false);
        var definitions = Normalize(search.Item) is { } text
            ? read.Configuration.Items.Where(item => GetNames(item).Any(name => Contains(name, text))).Select(item => item.GetId()).ToList()
            : null;
        var page = await repository.GetListingsAsync(new MarketListingFilter(definitions, search.Seller, search.IsExpired, search.Order), MarketFeaturePlugIn.MaximumClockInterval, offset, limit, cancellationToken).ConfigureAwait(false);
        var describer = new StoredItemDescriber(read.Configuration);
        var items = page.Listings
            .Select(listing => new ListedItem(
                listing.Id,
                listing.Item is { } item ? describer.Describe(item) : null,
                listing.CharacterName,
                listing.LoginName,
                listing.Price,
                listing.CreatedAt,
                listing.ExpiresAt,
                listing.IsExpired))
            .ToList();
        var total = search.IsExpired switch
        {
            true => page.Expired,
            false => page.ForSale,
            null => page.ForSale + page.Expired,
        };
        var isOpen = read.Configuration.PlugInConfigurations.Any(plugIn => plugIn.TypeId == typeof(MarketFeaturePlugIn).GUID && plugIn.IsActive);
        return new ListedItems(isOpen, items, total, page.ForSale, page.Expired);
    }

    /// <summary>Finds the sales on the market, and the items which went back to their seller, starting with the newest one.</summary>
    /// <param name="search">What to find.</param>
    /// <param name="offset">The page offset.</param>
    /// <param name="limit">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transactions, with the totals of all found ones.</returns>
    [AdminOperation(AdminRole.Viewer)]
    public async ValueTask<StoredMarketTransactionPage> GetTransactionsAsync(MarketTransactionSearch search, int offset, int limit, CancellationToken cancellationToken)
    {
        await executor.RequireAsync(AdminRoles.Viewer, cancellationToken).ConfigureAwait(false);
        AdminReadResult.ValidatePage(offset, limit);
        ValidateTexts(search.Item, search.Player);
        IReadOnlyCollection<string>? texts = null;
        if (Normalize(search.Item) is { } text)
        {
            using var read = new ConfigurationReadScope();
            await read.LoadAsync(persistence, configurations, cancellationToken).ConfigureAwait(false);

            // The descriptions were stored in English, but the text could be a part of a translated name.
            texts = read.Configuration.Items.SelectMany(item => GetEnglishNames(item, text)).Prepend(text).Distinct().ToList();
        }

        return await repository.GetTransactionsAsync(new MarketTransactionFilter(search.Kind, search.Player, texts, search.Since, search.Until), offset, limit, cancellationToken).ConfigureAwait(false);
    }

    private static string? Normalize(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static void ValidateTexts(params string?[] texts)
    {
        if (texts.Any(text => text?.Length > MaximumTextLength))
        {
            throw new AdminOperationException($"Search for at most {MaximumTextLength} characters.", AdminOperationErrorKind.InvalidInput);
        }
    }

    private static bool Contains(string name, string text)
        => CultureInfo.InvariantCulture.CompareInfo.IndexOf(name, text, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private static IEnumerable<string> GetNames(ItemDefinition item) => item.Name.GetTranslations().Select(translation => translation.Value).Prepend(item.Name.ValueInNeutralLanguage);

    /// <summary>Gets the English names, for each level, whose translation contains the text.</summary>
    private static IEnumerable<string> GetEnglishNames(ItemDefinition item, string text)
    {
        var names = item.Name.ValueInNeutralLanguage.Split(LevelNameSeparator);
        return GetNames(item).Skip(1)
            .SelectMany(translation => translation.Split(LevelNameSeparator).Index())
            .Where(name => name.Index < names.Length && names[name.Index].Length > 0 && Contains(name.Item, text))
            .Select(name => names[name.Index]);
    }
}
