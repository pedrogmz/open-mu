// <copyright file="MarketSearch.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

using System.Globalization;
using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;

/// <summary>
/// A search for items on the market.
/// </summary>
/// <param name="Category">The kind of the items.</param>
/// <param name="Order">The order of the found listings.</param>
/// <param name="RequiredOptions">The options which the items must have.</param>
/// <param name="MinimumLevel">The lowest item level.</param>
/// <param name="Page">The number of the page, beginning with 0.</param>
/// <param name="Text">A part of the name of the item or of the seller; empty, if it doesn't matter.</param>
public sealed record MarketSearch(MarketCategory Category, MarketOrder Order, MarketItemOptions RequiredOptions, byte MinimumLevel, int Page, string Text)
{
    /// <summary>
    /// The number of listings on one page.
    /// </summary>
    internal const int PageSize = 8;

    /// <summary>
    /// The group of the shields. The groups before are weapons.
    /// </summary>
    private const byte FirstArmorGroup = 6;

    /// <summary>
    /// The group of the boots.
    /// </summary>
    private const byte LastArmorGroup = 11;

    private const CompareOptions NameComparison = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

    /// <summary>
    /// Selects the page of the found listings. When there are fewer pages, e.g. because items were sold, it's the last one.
    /// </summary>
    /// <param name="listings">The listings of the market.</param>
    /// <param name="jewelMixes">The jewels of the game, single and packed.</param>
    /// <returns>The listings of the page.</returns>
    internal MarketListingPage SelectPage(IEnumerable<MarketListing> listings, IEnumerable<JewelMix> jewelMixes)
    {
        var jewels = jewelMixes.SelectMany(mix => new[] { mix.SingleJewel, mix.MixedJewel }).OfType<ItemDefinition>().Select(GetKey).ToHashSet();
        var found = this.Sort(listings.Where(listing => this.IsMatch(listing, jewels))).ToList();
        var pageCount = Math.Max(1, (found.Count + PageSize - 1) / PageSize);
        var page = Math.Clamp(this.Page, 0, pageCount - 1);
        return new MarketListingPage(found.Skip(page * PageSize).Take(PageSize).ToList(), page, pageCount, found.Count);
    }

    private static (byte Group, short Number) GetKey(ItemDefinition definition) => (definition.Group, definition.Number);

    private static MarketCategory GetCategory(ItemDefinition definition, IReadOnlySet<(byte Group, short Number)> jewels)
    {
        if (definition.IsWing())
        {
            return MarketCategory.Wings;
        }

        if (jewels.Contains(GetKey(definition)))
        {
            return MarketCategory.Jewels;
        }

        return definition.Group switch
        {
            < FirstArmorGroup => MarketCategory.Weapons,
            <= LastArmorGroup => MarketCategory.Armor,
            _ => MarketCategory.Others,
        };
    }

    private static MarketItemOptions GetOptions(Item item)
    {
        var result = MarketItemOptions.None;
        result |= item.ItemOptions.Any(link => link.ItemOption?.OptionType == ItemOptionTypes.Luck) ? MarketItemOptions.Luck : MarketItemOptions.None;
        result |= item.HasSkill ? MarketItemOptions.Skill : MarketItemOptions.None;
        result |= item.IsExcellent() ? MarketItemOptions.Excellent : MarketItemOptions.None;
        result |= item.IsAncient() ? MarketItemOptions.Ancient : MarketItemOptions.None;
        result |= item.SocketCount > 0 ? MarketItemOptions.Sockets : MarketItemOptions.None;
        return result;
    }

    private static bool Contains(string? name, string text)
        => name is not null && CultureInfo.InvariantCulture.CompareInfo.IndexOf(name, text, NameComparison) >= 0;

    private bool IsMatch(MarketListing listing, IReadOnlySet<(byte Group, short Number)> jewels)
    {
        return listing.Deposit?.Items.FirstOrDefault() is { Definition: { } definition } item
            && (this.Category == MarketCategory.All || GetCategory(definition, jewels) == this.Category)
            && item.Level >= this.MinimumLevel
            && (GetOptions(item) & this.RequiredOptions) == this.RequiredOptions
            && this.IsNameMatch(listing.SellerName, definition);
    }

    private bool IsNameMatch(string sellerName, ItemDefinition definition)
    {
        // The client may show the name in another language than the server, so every translation counts.
        return this.Text.Length == 0
            || Contains(sellerName, this.Text)
            || Contains(definition.Name.ToString(), this.Text)
            || definition.Name.GetTranslations().Any(translation => Contains(translation.Value, this.Text));
    }

    private IOrderedEnumerable<MarketListing> Sort(IEnumerable<MarketListing> listings)
    {
        var sorted = this.Order switch
        {
            MarketOrder.PriceAscending => listings.OrderBy(listing => listing.Price).ThenByDescending(listing => listing.CreatedAt),
            MarketOrder.PriceDescending => listings.OrderByDescending(listing => listing.Price).ThenByDescending(listing => listing.CreatedAt),
            _ => listings.OrderByDescending(listing => listing.CreatedAt),
        };

        // Otherwise, a listing could appear on two pages.
        return sorted.ThenBy(listing => listing.Id);
    }
}
