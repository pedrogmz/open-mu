// <copyright file="MarketSearchTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic.Market;
using BasicModel = MUnique.OpenMU.Persistence.BasicModel;

/// <summary>
/// Tests which listings are found by a <see cref="MarketSearch"/>, and on which page.
/// </summary>
[TestFixture]
internal class MarketSearchTest
{
    private static readonly DateTime Start = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly ItemDefinition _sword = CreateDefinition(0, 3, "Katana||es=Catana");
    private readonly ItemDefinition _shield = CreateDefinition(6, 0, "Small Shield");
    private readonly ItemDefinition _boots = CreateDefinition(11, 0, "Bronze Boots");
    private readonly ItemDefinition _wing = CreateWing();
    private readonly ItemDefinition _packedBless = CreateDefinition(12, 30, "Packed Jewel of Bless");
    private readonly ItemDefinition _bless = CreateDefinition(14, 13, "Jewel of Bless");
    private readonly ItemDefinition _potion = CreateDefinition(14, 0, "Apple");

    private readonly List<MarketListing> _listings = [];

    /// <summary>
    /// Fills the market with one listing per item, each one newer and more expensive than the one before.
    /// </summary>
    [SetUp]
    public void CreateListings()
    {
        this._listings.Clear();
        foreach (var definition in new[] { this._sword, this._shield, this._boots, this._wing, this._packedBless, this._bless, this._potion })
        {
            this.Add(definition, "Seller");
        }
    }

    /// <summary>
    /// Tests that every item belongs to exactly one category.
    /// </summary>
    /// <param name="category">The category.</param>
    /// <param name="expected">The groups and numbers of the found items, the most recent one first.</param>
    [TestCase(MarketCategory.All, "14/0 14/13 12/30 12/0 11/0 6/0 0/3")]
    [TestCase(MarketCategory.Weapons, "0/3")]
    [TestCase(MarketCategory.Armor, "11/0 6/0")]
    [TestCase(MarketCategory.Wings, "12/0")]
    [TestCase(MarketCategory.Jewels, "14/13 12/30")]
    [TestCase(MarketCategory.Others, "14/0")]
    [TestCase((MarketCategory)99, "")]
    public void FindsCategory(MarketCategory category, string expected)
        => Assert.That(this.Search(new(category, MarketOrder.Newest, MarketItemOptions.None, 0, 0, string.Empty)), Is.EqualTo(expected));

    /// <summary>
    /// Tests the search by a part of the item name in any language, or of the name of the seller.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The groups and numbers of the found items.</param>
    [TestCase("bless", "14/13 12/30")]
    [TestCase("catan", "0/3")]
    [TestCase("KÁTANA", "0/3")]
    [TestCase("other", "14/0")]
    [TestCase("es=", "")]
    [TestCase("nothing", "")]
    public void FindsText(string text, string expected)
    {
        this._listings[^1].SellerName = "Another";
        Assert.That(this.Search(new(MarketCategory.All, MarketOrder.Newest, MarketItemOptions.None, 0, 0, text)), Is.EqualTo(expected));
    }

    /// <summary>
    /// Tests that all required options and the level are considered.
    /// </summary>
    [Test]
    public void FindsOptionsAndLevel()
    {
        var item = this._listings[0].Deposit!.Items.Single();
        item.Level = 9;
        item.HasSkill = true;
        item.SocketCount = 2;

        Assert.That(this.Search(new(MarketCategory.All, MarketOrder.Newest, MarketItemOptions.None, 9, 0, string.Empty)), Is.EqualTo("0/3"));
        Assert.That(this.Search(new(MarketCategory.All, MarketOrder.Newest, MarketItemOptions.None, 10, 0, string.Empty)), Is.Empty);
        Assert.That(this.Search(new(MarketCategory.All, MarketOrder.Newest, MarketItemOptions.Skill | MarketItemOptions.Sockets, 0, 0, string.Empty)), Is.EqualTo("0/3"));
        Assert.That(this.Search(new(MarketCategory.All, MarketOrder.Newest, MarketItemOptions.Skill | MarketItemOptions.Luck, 0, 0, string.Empty)), Is.Empty);
    }

    /// <summary>
    /// Tests the order by price.
    /// </summary>
    [Test]
    public void SortsByPrice()
    {
        this._listings[2].Price = 1;
        Assert.That(this.Search(new(MarketCategory.All, MarketOrder.PriceAscending, MarketItemOptions.None, 0, 0, string.Empty)), Does.StartWith("11/0 0/3"));
        Assert.That(this.Search(new(MarketCategory.All, MarketOrder.PriceDescending, MarketItemOptions.None, 0, 0, string.Empty)), Does.EndWith("0/3 11/0"));
    }

    /// <summary>
    /// Tests that every listing is on exactly one page, even when they were added at the same time, and that a page after
    /// the last one shows the last one.
    /// </summary>
    [Test]
    public void SplitsPages()
    {
        this._listings.Clear();
        for (var i = 0; i < (2 * MarketSearch.PageSize) + 1; i++)
        {
            this.Add(this._sword, "Seller").CreatedAt = Start;
        }

        var pages = Enumerable.Range(0, 4)
            .Select(page => new MarketSearch(MarketCategory.All, MarketOrder.Newest, MarketItemOptions.None, 0, page, string.Empty).SelectPage(this._listings, []))
            .ToList();

        Assert.That(pages.Select(page => page.Listings.Count), Is.EqualTo(new[] { MarketSearch.PageSize, MarketSearch.PageSize, 1, 1 }));
        Assert.That(pages.Select(page => page.Page), Is.EqualTo(new[] { 0, 1, 2, 2 }));
        Assert.That(pages.Select(page => page.PageCount), Is.All.EqualTo(3));
        Assert.That(pages.Select(page => page.TotalCount), Is.All.EqualTo(this._listings.Count));
        Assert.That(pages.Take(3).SelectMany(page => page.Listings).Distinct().Count(), Is.EqualTo(this._listings.Count));
    }

    /// <summary>
    /// Tests that an empty market has one empty page.
    /// </summary>
    [Test]
    public void EmptyMarketHasOnePage()
    {
        var page = new MarketSearch(MarketCategory.All, MarketOrder.Newest, MarketItemOptions.None, 0, 5, string.Empty).SelectPage([], []);
        Assert.That((page.Listings.Count, page.Page, page.PageCount, page.TotalCount), Is.EqualTo((0, 0, 1, 0)));
    }

    private static ItemDefinition CreateWing()
    {
        var slot = new BasicModel.ItemSlotType();
        slot.ItemSlots.Add(7);
        return new BasicModel.ItemDefinition { Group = 12, Name = "Wings of Elf", Width = 3, Height = 2, MaximumItemLevel = 15, Durability = 200, ItemSlot = slot };
    }

    private static ItemDefinition CreateDefinition(byte group, short number, string name)
        => new BasicModel.ItemDefinition { Group = group, Number = number, Name = name };

    private string Search(MarketSearch search)
    {
        var mix = new BasicModel.JewelMix { SingleJewel = this._bless, MixedJewel = this._packedBless };
        return string.Join(' ', search.SelectPage(this._listings, [mix]).Listings
            .Select(listing => listing.Deposit!.Items.Single().Definition!)
            .Select(definition => $"{definition.Group}/{definition.Number}"));
    }

    private MarketListing Add(ItemDefinition definition, string sellerName)
    {
        var deposit = new BasicModel.ItemStorage();
        deposit.Items.Add(new BasicModel.Item { Definition = definition });
        var listing = new BasicModel.MarketListing
        {
            Id = Guid.NewGuid(),
            SellerName = sellerName,
            Price = 100 + this._listings.Count,
            CreatedAt = Start.AddMinutes(this._listings.Count),
            Deposit = deposit,
        };
        this._listings.Add(listing);
        return listing;
    }
}
