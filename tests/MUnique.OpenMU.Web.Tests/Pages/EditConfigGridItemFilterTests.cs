// <copyright file="EditConfigGridItemFilterTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.Tests.Pages;

using System.Globalization;
using System.Threading;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.Web.AdminPanel.Components.ItemDefinitions;
using MUnique.OpenMU.Web.AdminPanel.Pages;
using MUnique.OpenMU.Web.Shared.Components.Modal;
using MUnique.OpenMU.Web.Shared.Components.Toast;
using MUnique.OpenMU.Web.Shared.Services;
using MUnique.OpenMU.Web.Tests.AdminAuth;
using BasicModel = MUnique.OpenMU.Persistence.BasicModel;
using ItemDefinition = MUnique.OpenMU.DataModel.Configuration.Items.ItemDefinition;

/// <summary>
/// Tests for the item filters of the <see cref="EditConfigGrid"/>.
/// </summary>
[TestFixture]
[NonParallelizable]
public class EditConfigGridItemFilterTests
{
    private BunitContext _context = null!;

    private CultureInfo _previousUiCulture = null!;

    private Mock<IDataSource<GameConfiguration>> _source = null!;

    private BasicModel.GameConfiguration _configuration = null!;

    /// <summary>
    /// Sets up a configuration with two lines of classes and their items.
    /// </summary>
    [SetUp]
    public void Setup()
    {
        this._previousUiCulture = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");

        var bladeKnight = new BasicModel.CharacterClass { Id = Guid.NewGuid(), Number = 6, Name = "Blade Knight" };
        var darkKnight = new BasicModel.CharacterClass { Id = Guid.NewGuid(), Number = 4, Name = "Dark Knight", NextGenerationClass = bladeKnight };
        var darkWizard = new BasicModel.CharacterClass { Id = Guid.NewGuid(), Number = 0, Name = "Dark Wizard" };
        var configuration = new BasicModel.GameConfiguration();
        this._configuration = configuration;
        configuration.CharacterClasses.Add(bladeKnight);
        configuration.CharacterClasses.Add(darkKnight);
        configuration.CharacterClasses.Add(darkWizard);
        configuration.Items.Add(CreateItem("Blade", 0, true, darkKnight, bladeKnight));
        configuration.Items.Add(CreateItem("Lightning Sword", 0, true, bladeKnight));
        configuration.Items.Add(CreateItem("Dragon Armor", 8, false, darkKnight, bladeKnight));
        configuration.Items.Add(CreateItem("Skull Staff", 5, true, darkWizard));
        configuration.Items.Add(CreateItem("Jewel of Bless", 14, true));

        this._source = new Mock<IDataSource<GameConfiguration>>();
        this._source.Setup(s => s.GetOwnerAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(configuration);
        this._source.Setup(s => s.IsSupporting(It.IsAny<Type>())).Returns(true);
        this._source.Setup(s => s.GetAll(typeof(ItemDefinition))).Returns(configuration.Items);
        this._source.Setup(s => s.GetAll(typeof(CharacterClass))).Returns(configuration.CharacterClasses);

        this._context = new BunitContext();
        this._context.JSInterop.Mode = JSRuntimeMode.Loose;
        this._context.AddAdministratorAuthorization();
        this._context.Services.AddSingleton(this._source.Object);
        this._context.Services.AddSingleton(Mock.Of<IPersistenceContextProvider>());
        this._context.Services.AddSingleton(Mock.Of<IToastService>());
        this._context.Services.AddSingleton(Mock.Of<IModalService>());
        this._context.Services.AddSingleton(Mock.Of<ILogger<EditConfigGrid>>());
        this._context.Services.AddSingleton<LoadingOverlayService>();
        this._context.Services.AddSingleton<CreationPanelService>();
        this._context.ComponentFactories.AddStub<MUnique.OpenMU.Web.Shared.Components.Breadcrumb>();
    }

    /// <summary>
    /// Restores the culture and disposes the test context.
    /// </summary>
    [TearDown]
    public async Task TeardownAsync()
    {
        await this._context.DisposeAsync().ConfigureAwait(false);
        CultureInfo.CurrentUICulture = this._previousUiCulture;
    }

    /// <summary>
    /// Selecting a class shows the items which it can use, without loading the items again.
    /// </summary>
    [Test]
    public void ClassFilterShowsItemsOfTheClass()
    {
        var grid = this.RenderGrid<ItemDefinition>(5);

        grid.FindAll("select")[0].Change("4");

        WaitForNames(grid, "Blade", "Dragon Armor");
        Assert.That(this._context.Services.GetRequiredService<NavigationManager>().Uri, Does.EndWith("?class=4"));
        this._source.Verify(s => s.GetAll(typeof(ItemDefinition)), Times.Once);
    }

    /// <summary>
    /// The filters and the search by name are combined, and the button removes the filters, but not the search.
    /// </summary>
    [Test]
    public void FiltersAreCombinedAndCanBeCleared()
    {
        var grid = this.RenderGrid<ItemDefinition>(5);

        grid.FindAll("select")[0].Change("6");
        grid.FindAll("select")[1].Change("0");
        WaitForNames(grid, "Blade", "Lightning Sword");
        grid.FindAll("select")[2].Change("false");
        WaitForNames(grid);
        grid.FindAll("select")[1].Change(string.Empty);
        WaitForNames(grid, "Dragon Armor");

        grid.Find("input[type=search]").Input("sword");
        WaitForNames(grid);
        grid.FindAll("button").Single(b => b.TextContent == "Clear filters").Click();
        WaitForNames(grid, "Lightning Sword");
        Assert.That(this._context.Services.GetRequiredService<NavigationManager>().Uri, Does.EndWith("/?search=sword"));
    }

    /// <summary>
    /// The filters of the address are selected, e.g. when the user returns from editing an item.
    /// </summary>
    [Test]
    public void FiltersOfTheAddressAreSelected()
    {
        this._context.Services.GetRequiredService<NavigationManager>().NavigateTo("edit-config-grid/x/?class=0&group=5&active=true");

        var grid = this.RenderGrid<ItemDefinition>(1);

        Assert.That(GetNames(grid), Is.EqualTo(new[] { "Skull Staff" }));
        Assert.That(grid.FindAll("select").Select(s => s.GetAttribute("value")), Is.EqualTo(new[] { "0", "5", "true" }));
    }

    /// <summary>
    /// The exclusive items of a class are the ones which no other line can use.
    /// </summary>
    [Test]
    public void ExclusiveFilterHidesItemsOfOtherLines()
    {
        var shared = CreateItem("Small Axe", 1, true, this._configuration.CharacterClasses.ToArray());
        this._configuration.Items.Add(shared);
        var grid = this.RenderGrid<ItemDefinition>(6);
        Assert.That(grid.FindAll("input[type=checkbox]"), Is.Empty);

        grid.FindAll("select")[0].Change("4");
        WaitForNames(grid, "Blade", "Dragon Armor", "Small Axe");
        grid.Find("input[type=checkbox]").Change(true);
        WaitForNames(grid, "Blade", "Dragon Armor");

        // Without a class, nothing is exclusive.
        grid.FindAll("select")[0].Change(string.Empty);
        grid.WaitForState(() => GetNames(grid).Count() == 6, TimeSpan.FromSeconds(10));
        Assert.That(this._context.Services.GetRequiredService<NavigationManager>().Uri, Does.Not.Contain("?"));
    }

    /// <summary>
    /// The additional filters are shown by the button, which also shows how many of them are selected.
    /// </summary>
    [Test]
    public void AdditionalFiltersAreShownAndCounted()
    {
        var items = this._configuration.Items.ToDictionary(i => i.Name.ToString()!);
        items["Blade"].DropsFromMonsters = true;
        items["Blade"].DropLevel = 36;
        items["Skull Staff"].DropsFromMonsters = true;
        items["Skull Staff"].DropLevel = 6;
        var grid = this.RenderGrid<ItemDefinition>(5);
        Assert.That(grid.FindAll("select"), Has.Count.EqualTo(3));

        grid.FindAll("button").Single(b => b.TextContent.Trim() == "More filters").Click();
        grid.FindAll("select")[3].Change("true");
        WaitForNames(grid, "Blade", "Skull Staff");
        grid.FindAll("input[type=number]")[0].Change("10");
        WaitForNames(grid, "Blade");
        grid.FindAll("input[type=number]")[0].Change(string.Empty);
        WaitForNames(grid, "Blade", "Skull Staff");
        grid.FindAll("input[type=number]")[1].Change("10");
        WaitForNames(grid, "Skull Staff");
        Assert.That(grid.Find(".badge").TextContent, Is.EqualTo("2"));
    }

    /// <summary>
    /// Every feature and every restriction matches exactly the item which has it.
    /// </summary>
    [Test]
    public void FeaturesAndRestrictionsMatch()
    {
        var plain = CreateItem("Plain", 0, true);
        AssertMatch(new() { Feature = ItemFeature.Sockets }, i => i.MaximumSockets = 1);
        AssertMatch(new() { Feature = ItemFeature.Skill }, i => i.Skill = new BasicModel.Skill());
        AssertMatch(new() { Feature = ItemFeature.Ammunition }, i => i.IsAmmunition = true);
        AssertMatch(new() { Feature = ItemFeature.Ancient }, i => AddSet(i, 1));
        AddSet(plain, 0); // e.g. the defense bonus of a complete set
        AssertMatch(new() { Feature = ItemFeature.Ancient }, i => AddSet(i, 2));
        AssertMatch(new() { Restriction = ItemRestriction.NotTradable }, i => i.IsTradable = false);
        AssertMatch(new() { Restriction = ItemRestriction.NotDroppable }, i => i.IsDroppable = false);
        AssertMatch(new() { Restriction = ItemRestriction.NotStorable }, i => i.IsStorable = false);
        AssertMatch(new() { Restriction = ItemRestriction.NotSellableToNpc }, i => i.IsSellableToNpc = false);
        AssertMatch(new() { Restriction = ItemRestriction.NotSellableInStore }, i => i.IsPersonalStoreSellable = false);
        AssertMatch(new() { Restriction = ItemRestriction.BoundToCharacter }, i => i.IsBoundToCharacter = true);
        AssertMatch(new() { Restriction = ItemRestriction.QuestItem }, i => i.IsQuestItem = true);

        void AssertMatch(ItemDefinitionFilter filter, Action<ItemDefinition> change)
        {
            var changed = CreateItem("Changed", 0, true);
            change(changed);
            Assert.That(filter.Apply<ItemDefinition>([plain, changed], i => i, []), Is.EqualTo(new[] { changed }), filter.ToString());
            Assert.That(ItemDefinitionFilter.FromQuery(filter.ToQuery()), Is.EqualTo(filter));
        }

        static void AddSet(ItemDefinition item, int discriminator)
        {
            var set = new BasicModel.ItemSetGroup();
            set.Items.Add(new BasicModel.ItemOfItemSet { ItemDefinition = item, AncientSetDiscriminator = discriminator });
            item.PossibleItemSetGroups.Add(set);
        }
    }

    /// <summary>
    /// The search is part of the address without loading the entries again, and a link without a search clears it.
    /// </summary>
    [Test]
    public void SearchIsPartOfTheAddress()
    {
        var navigation = this._context.Services.GetRequiredService<NavigationManager>();
        var grid = this.RenderGrid<ItemDefinition>(5);
        var address = navigation.Uri;

        grid.Find("input[type=search]").Input("sword");
        WaitForNames(grid, "Lightning Sword");
        Assert.That(() => navigation.Uri, Does.EndWith("?search=sword").After(5000, 50));
        this._source.Verify(s => s.GetAll(typeof(ItemDefinition)), Times.Once);

        navigation.NavigateTo(address);
        grid.WaitForState(() => GetNames(grid).Count() == 5, TimeSpan.FromSeconds(10));
    }

    /// <summary>
    /// The classes are grouped by their line, and only the item groups with items can be selected.
    /// </summary>
    [Test]
    public void OptionsComeFromTheConfiguration()
    {
        var grid = this.RenderGrid<ItemDefinition>(5);

        var selects = grid.FindAll("select");
        Assert.That(selects[0].QuerySelectorAll("optgroup").Select(g => string.Join(",", g.QuerySelectorAll("option").Select(o => o.TextContent))), Is.EqualTo(new[] { "Dark Wizard", "Dark Knight,Blade Knight" }));
        Assert.That(selects[1].QuerySelectorAll("option").Select(o => o.GetAttribute("value")), Is.EqualTo(new[] { string.Empty, "0", "5", "8", "14" }));
    }

    /// <summary>
    /// The lists of other objects have no item filters.
    /// </summary>
    [Test]
    public void OtherListsHaveNoItemFilters()
    {
        var grid = this.RenderGrid<CharacterClass>(3);

        Assert.That(grid.FindAll("select"), Is.Empty);
    }

    /// <summary>
    /// Evolutions which are configured as a circle don't prevent that the classes are shown.
    /// </summary>
    [Test]
    public void CircularEvolutionsAreOneLine()
    {
        var first = new BasicModel.CharacterClass { Number = 1 };
        var second = new BasicModel.CharacterClass { Number = 2, NextGenerationClass = first };
        first.NextGenerationClass = second;

        var lines = CharacterClassLine.Create([second, first]);

        Assert.That(lines.Single().Classes, Is.EqualTo(new[] { first, second }));
    }

    private static BasicModel.ItemDefinition CreateItem(string name, byte group, bool isActive, params CharacterClass[] classes)
    {
        var item = new BasicModel.ItemDefinition { Id = Guid.NewGuid(), Name = name, Group = group, IsActive = isActive };
        foreach (var characterClass in classes)
        {
            item.QualifiedCharacters.Add(characterClass);
        }

        return item;
    }

    private static IEnumerable<string> GetNames(IRenderedComponent<EditConfigGrid> grid)
    {
        return grid.FindAll("tbody tr").Where(row => row.QuerySelector("a") is not null).Select(row => row.QuerySelectorAll("td")[1].TextContent.Trim());
    }

    // WaitForAssertion can't be used here: NUnit also reports the failed assertions of the attempts before the last one.
    private static void WaitForNames(IRenderedComponent<EditConfigGrid> grid, params string[] names)
    {
        grid.WaitForState(() => GetNames(grid).SequenceEqual(names), TimeSpan.FromSeconds(10));
    }

    private IRenderedComponent<EditConfigGrid> RenderGrid<T>(int expectedRows)
    {
        var grid = this._context.Render<EditConfigGrid>(p => p.Add(g => g.TypeString, typeof(T).FullName!));
        grid.WaitForState(() => GetNames(grid).Count() == expectedRows, TimeSpan.FromSeconds(10));
        return grid;
    }
}
