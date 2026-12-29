// <copyright file="MarketPageTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.Tests.Pages;

using System.Threading;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic.Market;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.Persistence.Economy;
using MUnique.OpenMU.Persistence.InMemory;
using MUnique.OpenMU.Persistence.Market;
using MUnique.OpenMU.PlugIns;
using MUnique.OpenMU.Web.AdminPanel.Operations;
using MUnique.OpenMU.Web.Shared.Components.Toast;
using MUnique.OpenMU.Web.Shared.Services;
using MUnique.OpenMU.Web.Tests.Mcp;
using MarketPage = MUnique.OpenMU.Web.AdminPanel.Pages.Market;

/// <summary>
/// Tests for the <see cref="MarketPage"/>.
/// </summary>
[TestFixture]
public class MarketPageTests
{
    private const string BlessName = "Jewel of Bless||es=Joya de Bendici\u00F3n";

    private Mock<IMarketReportRepository> _repository = null!;
    private Mock<IToastService> _toasts = null!;
    private Guid _blessId;

    /// <summary>
    /// Creates the mocks.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        this._repository = new Mock<IMarketReportRepository>();
        this._toasts = new Mock<IToastService>();
        this.SetupListings(new StoredMarketListingPage([], 0, 0));
        this._repository.Setup(r => r.GetTransactionsAsync(It.IsAny<MarketTransactionFilter>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(new StoredMarketTransactionPage([], 0, 0, 0, 0));
    }

    /// <summary>
    /// The page shows the items on the market with their sellers, and tells when the market is closed.
    /// </summary>
    /// <param name="isOpen">If set to <c>true</c>, the plugin of the market is active.</param>
    [TestCase(true)]
    [TestCase(false)]
    public async Task ShowsListingsAsync(bool isOpen)
    {
        await using var context = this.CreateContext(isOpen);
        var now = DateTime.UtcNow;
        this.SetupListings(new StoredMarketListingPage(
            [
                new StoredMarketListing(Guid.NewGuid(), new StoredItem(Guid.NewGuid(), this._blessId, "test1", "test1Dk", ItemPlace.Market, 0, 0, 1, false, 0, [], []), "test1Dk", "test1", 1234, now, now.AddDays(1), false),
                new StoredMarketListing(Guid.NewGuid(), null, "test2Dk", "test2", 5, now, now, true),
            ],
            1,
            1));
        var page = context.Render<MarketPage>();
        await page.WaitForStateAsync(() => page.FindAll("#listings tbody tr").Count == 2).ConfigureAwait(false);
        var rows = page.FindAll("#listings tbody tr");
        Assert.That(rows[0].TextContent, Does.Contain("Jewel of Bless").And.Contain("test1Dk"));
        Assert.That(rows[0].QuerySelector("a")!.GetAttribute("href"), Is.EqualTo("characters/test1Dk"));
        Assert.That(rows[1].QuerySelectorAll(".text-danger"), Has.Length.EqualTo(1));
        Assert.That(page.FindAll("#closed"), Has.Count.EqualTo(isOpen ? 0 : 1));
        Assert.That(page.FindAll(".pagination"), Is.Empty);
    }

    /// <summary>
    /// An item is found by its name in any language, regardless of accents, and the other filters are passed on.
    /// </summary>
    [Test]
    public async Task SearchesListingsAsync()
    {
        await using var context = this.CreateContext(true);
        var page = context.Render<MarketPage>();
        await page.WaitForStateAsync(() => page.FindAll("#listing-totals").Count == 1).ConfigureAwait(false);
        await page.Find("#item").ChangeAsync(new ChangeEventArgs { Value = "joya de bendicion" }).ConfigureAwait(false);
        await page.Find("#seller").ChangeAsync(new ChangeEventArgs { Value = "test1" }).ConfigureAwait(false);
        await page.Find("#state").ChangeAsync(new ChangeEventArgs { Value = "expired" }).ConfigureAwait(false);
        await page.Find("#order").ChangeAsync(new ChangeEventArgs { Value = nameof(MarketListingOrder.LowestPrice) }).ConfigureAwait(false);
        await page.Find("#listing-search").SubmitAsync().ConfigureAwait(false);
        this._repository.Verify(
            r => r.GetListingsAsync(
                It.Is<MarketListingFilter>(filter => filter.DefinitionIds != null && filter.DefinitionIds.SequenceEqual(new[] { this._blessId }) && filter.Seller == "test1" && filter.IsExpired == true && filter.Order == MarketListingOrder.LowestPrice),
                MarketFeaturePlugIn.MaximumClockInterval,
                0,
                50,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    /// <summary>
    /// The next page keeps the search, even if another text was entered but not searched yet.
    /// </summary>
    [Test]
    public async Task NextPageKeepsSearchAsync()
    {
        await using var context = this.CreateContext(true);
        this.SetupListings(new StoredMarketListingPage([], 120, 0));
        var page = context.Render<MarketPage>();
        await page.WaitForStateAsync(() => page.FindAll(".pagination").Count == 1).ConfigureAwait(false);
        await page.Find("#seller").ChangeAsync(new ChangeEventArgs { Value = "test1" }).ConfigureAwait(false);
        await page.InvokeAsync(() => page.FindComponent<MUnique.OpenMU.Web.Shared.Components.Pager>().Instance.PageChanged.InvokeAsync(3)).ConfigureAwait(false);
        this._repository.Verify(r => r.GetListingsAsync(new MarketListingFilter(), It.IsAny<TimeSpan>(), 100, 50, It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// The other tab shows the transactions. Only existing characters have a link, and the text of a translated name
    /// is searched with the English name, because the descriptions are stored in English.
    /// </summary>
    [Test]
    public async Task ShowsAndSearchesTransactionsAsync()
    {
        var sale = new StoredMarketTransaction(Guid.NewGuid(), MarketTransactionKind.Sale, new DateTime(2026, 5, 20, 10, 30, 0, DateTimeKind.Utc), new MarketTrader("Old", "New", "test1"), new MarketTrader("Gone", null, null), Guid.NewGuid(), "Jewel of Bless", 500, 25);
        this._repository.Setup(r => r.GetTransactionsAsync(It.IsAny<MarketTransactionFilter>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(new StoredMarketTransactionPage([sale], 1, 1, 500, 25));
        await using var context = this.CreateContext(true);
        var page = context.Render<MarketPage>();
        await page.WaitForStateAsync(() => page.FindAll("#listing-totals").Count == 1).ConfigureAwait(false);
        await page.InvokeAsync(() => context.Services.GetRequiredService<NavigationManager>().NavigateTo("market?view=transactions")).ConfigureAwait(false);
        await page.WaitForStateAsync(() => page.FindAll("#transactions tbody tr").Count == 1).ConfigureAwait(false);
        var row = page.Find("#transactions tbody tr");
        Assert.That(row.TextContent, Does.Contain("2026-05-20 10:30").And.Contain("500").And.Contain("25").And.Contain("Gone"));
        Assert.That(row.QuerySelectorAll("a").Select(link => (link.TextContent, link.GetAttribute("href"))), Is.EqualTo(new[] { ("Old", "characters/New") }));

        await page.Find("#kind").ChangeAsync(new ChangeEventArgs { Value = nameof(MarketTransactionKind.Sale) }).ConfigureAwait(false);
        await page.Find("#sold-item").ChangeAsync(new ChangeEventArgs { Value = "Joya" }).ConfigureAwait(false);
        await page.Find("#since").ChangeAsync(new ChangeEventArgs { Value = "2026-05-20" }).ConfigureAwait(false);
        await page.Find("#until").ChangeAsync(new ChangeEventArgs { Value = "2026-05-20" }).ConfigureAwait(false);
        await page.Find("#transaction-search").SubmitAsync().ConfigureAwait(false);
        var day = new DateTime(2026, 5, 20, 0, 0, 0, DateTimeKind.Utc);
        this._repository.Verify(
            r => r.GetTransactionsAsync(
                It.Is<MarketTransactionFilter>(filter => filter.Kind == MarketTransactionKind.Sale && filter.ItemTexts != null && filter.ItemTexts.SequenceEqual(new[] { "Joya", "Jewel of Bless" }) && filter.Since == day && filter.Until == day.AddDays(1).AddTicks(-1)),
                0,
                50,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    /// <summary>
    /// A failure is reported once, and the search can be repeated.
    /// </summary>
    [Test]
    public async Task FailureCanBeRepeatedAsync()
    {
        this._repository.SetupSequence(r => r.GetListingsAsync(It.IsAny<MarketListingFilter>(), It.IsAny<TimeSpan>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("no database"))
            .ReturnsAsync(new StoredMarketListingPage([], 0, 0));
        await using var context = this.CreateContext(true);
        var page = context.Render<MarketPage>();
        await page.WaitForStateAsync(() => this._toasts.Invocations.Count > 0 && page.FindAll(".spinner-border").Count == 0).ConfigureAwait(false);
        page.Render();
        this._toasts.Verify(service => service.ShowError(It.IsAny<string>()), Times.Once);
        await page.Find("#listing-search").SubmitAsync().ConfigureAwait(false);
        Assert.That(page.FindAll("#listing-totals"), Has.Count.EqualTo(1));
    }

    private void SetupListings(StoredMarketListingPage page)
        => this._repository.Setup(r => r.GetListingsAsync(It.IsAny<MarketListingFilter>(), It.IsAny<TimeSpan>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(page);

    private BunitContext CreateContext(bool isOpen)
    {
        var context = new BunitContext();
        var persistence = new InMemoryPersistenceContextProvider();
        var source = new Mock<IDataSource<GameConfiguration>>();
        using (var setup = persistence.CreateNewContext())
        {
            var configuration = setup.CreateNew<GameConfiguration>();
            foreach (var name in new[] { BlessName, "Katache" })
            {
                var item = setup.CreateNew<ItemDefinition>();
                (item.Group, item.Number, item.Name) = (14, (short)(13 + configuration.Items.Count), name);
                configuration.Items.Add(item);
            }

            this._blessId = configuration.Items.First().GetId();
            var plugIn = setup.CreateNew<PlugInConfiguration>();
            plugIn.TypeId = typeof(MarketFeaturePlugIn).GUID;
            plugIn.IsActive = isOpen;
            configuration.PlugInConfigurations.Add(plugIn);
            source.Setup(s => s.GetOwnerAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(configuration);
        }

        context.Services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        context.Services.AddSingleton(this._toasts.Object);
        context.Services.AddScoped<NavigationHistory>();
        context.Services.AddSingleton<IPersistenceContextProvider>(persistence);
        context.Services.AddSingleton(source.Object);
        context.Services.AddSingleton(this._repository.Object);
        context.Services.AddSingleton(AdminOperationTestServices.CreateExecutor());
        context.Services.AddSingleton<MarketOperations>();
        return context;
    }
}
