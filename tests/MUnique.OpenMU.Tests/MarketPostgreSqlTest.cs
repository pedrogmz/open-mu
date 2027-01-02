// <copyright file="MarketPostgreSqlTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using System.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Market;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.PlayerActions.Character;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.GameLogic.Views.Character;
using MUnique.OpenMU.GameLogic.Views.Inventory;
using MUnique.OpenMU.GameLogic.Views.Market;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.Persistence.EntityFramework;
using MUnique.OpenMU.PlugIns;
using MUnique.OpenMU.Tests.PostgreSql;

/// <summary>
/// Tests the market with a PostgreSQL database, because it's the database which prevents that an item is duplicated:
/// players with different contexts act on the same listing at the same time, saves are rejected, and connections are lost.
/// Set <c>OPENMU_TEST_POSTGRES</c> to the connection string of a disposable PostgreSQL server to run it.
/// </summary>
[TestFixture]
[NonParallelizable]
internal class MarketPostgreSqlTest
{
    private const int StartCoins = 10_000;

    private const int Price = 100;

    private readonly MarketActions _actions = new();

    private readonly List<Player> _players = [];

    private PostgreSqlTestDatabase _database = null!;
    private CuttingTcpProxy _proxy = null!;
    private IDisposable? _connectionSettings;
    private PersistenceContextProvider _contextProvider = null!;
    private GameConfiguration _configuration = null!;
    private GameContext _gameContext = null!;
    private MarketFeaturePlugIn _plugIn = null!;

    /// <summary>
    /// Creates the database with the test accounts.
    /// </summary>
    [OneTimeSetUp]
    public async Task CreateDatabaseAsync()
    {
        this._database = await PostgreSqlTestDatabase.CreateAsync().ConfigureAwait(false);
        this._proxy = new CuttingTcpProxy(this._database.Settings.GetConnectionSetting(typeof(AccountContext)).ConnectionString!);
        this._connectionSettings = ConnectionConfigurator.UseTemporarily(new ProxySettingProvider(this._database.Settings, this._proxy.ConnectionString));
        this._contextProvider = new PersistenceContextProvider(new NullLoggerFactory(), null);
        await new MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.DataInitialization(this._contextProvider, new NullLoggerFactory()).CreateInitialDataAsync(1, true).ConfigureAwait(false);

        using var context = this._contextProvider.CreateNewConfigurationContext();
        this._configuration = (await context.GetAsync<GameConfiguration>().ConfigureAwait(false)).Single();
    }

    /// <summary>
    /// Drops the database.
    /// </summary>
    [OneTimeTearDown]
    public async Task DropDatabaseAsync()
    {
        this._connectionSettings?.Dispose();
        this._proxy?.Dispose();
        if (this._database is not null)
        {
            await this._database.DisposeAsync().ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Opens an empty market.
    /// </summary>
    [SetUp]
    public async Task OpenMarketAsync()
    {
        await ExecuteAsync($"""
            DELETE FROM data."MarketTransaction";
            DELETE FROM data."MarketListing";
            DELETE FROM data."MarketClock";
            DELETE FROM data."CashShopCoinGrant";
            UPDATE data."Account" SET "WCoinC" = {StartCoins};
            """).ConfigureAwait(false);

        var mapInitializer = new MapInitializer(this._configuration, new NullLogger<MapInitializer>(), NullDropGenerator.Instance, null);

        // The market is registered like in a real server, so its feature and its periodic task are different instances.
        var plugInManager = new PlugInManager(null, new NullLoggerFactory(), null, null);
        plugInManager.RegisterPlugIn<IFeaturePlugIn, MarketFeaturePlugIn>();
        plugInManager.RegisterPlugIn<IPeriodicTaskPlugIn, MarketFeaturePlugIn>();
        plugInManager.RegisterPlugIn<IPlayerStateChangedPlugIn, MarketFeaturePlugIn>();
        this._gameContext = new GameContext(this._configuration, this._contextProvider, mapInitializer, new NullLoggerFactory(), plugInManager, NullDropGenerator.Instance, new ConfigurationChangeMediator());
        mapInitializer.PlugInManager = this._gameContext.PlugInManager;
        mapInitializer.PathFinderPool = this._gameContext.PathFinderPool;
        plugInManager.ActivatePlugIn<MarketFeaturePlugIn>();
        this._plugIn = this._gameContext.FeaturePlugIns.GetPlugIn<MarketFeaturePlugIn>()!;
        this._plugIn.Configuration = new MarketConfiguration();
    }

    /// <summary>
    /// Removes the players of the test.
    /// </summary>
    [TearDown]
    public async Task DisposePlayersAsync()
    {
        this._proxy.Disarm();
        foreach (var player in this._players)
        {
            await player.DisposeAsync().ConfigureAwait(false);
        }

        this._players.Clear();
        await this._gameContext.DisposeAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that a listed item is moved to the market, and that the seller can't change it there anymore.
    /// </summary>
    [Test]
    public async Task ListedItemBelongsToTheMarketAsync()
    {
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var item = await this.AddItemAsync(seller).ConfigureAwait(false);
        var slot = item.ItemSlot;

        Assert.That(await this._actions.ListItemAsync(seller, slot, Price).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));

        Mock.Get(seller.ViewPlugIns.GetPlugIn<IItemRemovedPlugIn>()!).Verify(p => p.RemoveItemAsync(slot), Times.Once);
        Assert.That(seller.Inventory!.GetItem(slot), Is.Null);
        Assert.That(await IsOnMarketAsync(item).ConfigureAwait(false), Is.True);

        // The context of the seller doesn't know the item anymore, so it can't write an outdated state.
        item.Level = 15;
        Assert.That(await seller.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(await QueryAsync<int>($"""SELECT "Level"::int AS "Value" FROM data."Item" WHERE "Id" = '{item.GetId()}'""").ConfigureAwait(false), Is.EqualTo(7));

        using var context = this._contextProvider.CreateNewPlayerContext(this._configuration);
        var listing = (await context.GetOpenMarketListingsAsync(seller.Account!.GetId()).ConfigureAwait(false)).Single();
        Assert.That(listing.Price, Is.EqualTo(Price));
        Assert.That(listing.SellerName, Is.EqualTo("test1Dk"));
        Assert.That(listing.ExpiresAt - listing.CreatedAt, Is.EqualTo(TimeSpan.FromDays(14)));
        var listedItem = listing.Deposit!.Items.Single();
        Assert.That(listedItem.Definition, Is.SameAs(item.Definition));
        Assert.That(listedItem.ItemOptions.Single().ItemOption!.OptionType, Is.EqualTo(ItemOptionTypes.Luck));
    }

    /// <summary>
    /// Tests a purchase from the listing until the seller got the coins.
    /// </summary>
    /// <param name="commissionPercentage">The configured commission.</param>
    /// <param name="commission">The expected commission in coins.</param>
    [TestCase(0, 0)]
    [TestCase(5, 5)]
    [TestCase(100, 100)]
    public async Task SaleMovesItemAndCoinsAsync(int commissionPercentage, int commission)
    {
        this._plugIn.Configuration!.CommissionPercentage = commissionPercentage;
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var (item, listingId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);

        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));

        Assert.That(buyer.Account!.WCoinC, Is.EqualTo(StartCoins - Price));
        var boughtItem = buyer.Inventory!.Items.Single(i => i.GetId() == item.GetId());
        Mock.Get(buyer.ViewPlugIns.GetPlugIn<IItemAppearPlugIn>()!).Verify(p => p.ItemAppearAsync(boughtItem), Times.Once);
        Assert.That(await IsInInventoryAsync(item, buyer).ConfigureAwait(false), Is.True);

        // The seller is in the game, so the coins arrive with the next periodic run.
        Assert.That(seller.Account!.WCoinC, Is.EqualTo(StartCoins));
        await this._gameContext.AddPlayerAsync(seller).ConfigureAwait(false);
        Assert.That(() => seller.Account.WCoinC, Is.EqualTo(StartCoins + Price - commission).After(10_000, 100));
        Assert.That(await seller.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(seller.Account.WCoinC, Is.EqualTo(StartCoins + Price - commission));
        Assert.That(await GetSavedCoinsAsync("test1").ConfigureAwait(false), Is.EqualTo(StartCoins + Price - commission));
        Assert.That(await GetSavedCoinsAsync("test2").ConfigureAwait(false), Is.EqualTo(StartCoins - Price));

        await using var context = new EntityDataContext();
        var transaction = await context.Set<MUnique.OpenMU.Persistence.EntityFramework.Model.MarketTransaction>().SingleAsync().ConfigureAwait(false);
        Assert.That(transaction.Kind, Is.EqualTo(MarketTransactionKind.Sale));
        Assert.That((transaction.SellerName, transaction.BuyerName), Is.EqualTo(("test1Dk", "test2Dk")));
        Assert.That((transaction.ItemId, transaction.Price, transaction.Commission), Is.EqualTo((item.GetId(), Price, commission)));
        Assert.That(transaction.ItemDescription, Does.Contain("+7").And.Contain("Luck").And.Not.Contain("Slot"));
        Assert.That(MarketItemDescription.GetName(transaction.ItemDescription), Does.EndWith("+7"));

        // The bought item is a normal item: its changes are saved, and it can be sold again.
        boughtItem.Level = 8;
        Assert.That(await buyer.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(await QueryAsync<int>($"""SELECT "Level"::int AS "Value" FROM data."Item" WHERE "Id" = '{item.GetId()}'""").ConfigureAwait(false), Is.EqualTo(8));
        Assert.That(await this._actions.ListItemAsync(buyer, boughtItem.ItemSlot, Price).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        await AssertNothingDuplicatedAsync(commission).ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that a seller who was offline gets the coins when entering the game.
    /// </summary>
    [Test]
    public async Task OfflineSellerGetsCoinsLaterAsync()
    {
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var (_, listingId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);
        await seller.DisconnectAsync().ConfigureAwait(false);
        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));

        seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        Assert.That(() => seller.Account!.WCoinC, Is.EqualTo(StartCoins + Price).After(10_000, 100));
        Assert.That(await seller.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(await GetSavedCoinsAsync("test1").ConfigureAwait(false), Is.EqualTo(StartCoins + Price));
    }

    /// <summary>
    /// Tests that just one of several players gets an item which they buy at the same time, and that just this one pays.
    /// </summary>
    [Test]
    public async Task OnlyOneOfSimultaneousBuyersGetsTheItemAsync()
    {
        const int rounds = 15;
        this._plugIn.Configuration!.MaximumListingsPerAccount = rounds;
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        Player[] buyers =
        [
            await this.CreatePlayerAsync("test2").ConfigureAwait(false),
            await this.CreatePlayerAsync("test3").ConfigureAwait(false),
            await this.CreatePlayerAsync("test4").ConfigureAwait(false),
        ];
        var purchases = buyers.ToDictionary(buyer => buyer, _ => 0);
        for (var round = 0; round < rounds; round++)
        {
            var (item, listingId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);

            var results = await RunAtTheSameTimeAsync(buyers.Select<Player, Func<ValueTask<MarketResult>>>(buyer => () => this._actions.BuyItemAsync(buyer, listingId))).ConfigureAwait(false);

            Assert.That(results.Count(result => result == MarketResult.Success), Is.EqualTo(1), string.Join(", ", results));
            Assert.That(results.Count(result => result == MarketResult.ListingNotFound), Is.EqualTo(buyers.Length - 1), string.Join(", ", results));
            var winner = buyers[Array.IndexOf(results, MarketResult.Success)];
            purchases[winner]++;
            Assert.That(await IsInInventoryAsync(item, winner).ConfigureAwait(false), Is.True);
            foreach (var buyer in buyers)
            {
                Assert.That(buyer.Inventory!.Items.Count(i => i.GetId() == item.GetId()), Is.EqualTo(buyer == winner ? 1 : 0));
                Assert.That(buyer.Account!.WCoinC, Is.EqualTo(StartCoins - (purchases[buyer] * Price)));
            }
        }

        // A rejected purchase leaves nothing in the context which prevents a later save, or which is saved later.
        foreach (var buyer in buyers)
        {
            Assert.That(await buyer.SaveProgressAsync().ConfigureAwait(false), Is.True);
            Assert.That(await GetSavedCoinsAsync(buyer.Account!.LoginName).ConfigureAwait(false), Is.EqualTo(StartCoins - (purchases[buyer] * Price)));
        }

        Assert.That(await CountAsync("MarketTransaction").ConfigureAwait(false), Is.EqualTo(rounds));
        await AssertNothingDuplicatedAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that an item is either sold or returned, when it's bought while the seller takes it back.
    /// </summary>
    [Test]
    public async Task ItemIsEitherSoldOrTakenBackAsync()
    {
        const int rounds = 20;
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var sales = 0;
        for (var round = 0; round < rounds; round++)
        {
            var (item, listingId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);

            var results = await RunAtTheSameTimeAsync(
            [
                () => this._actions.BuyItemAsync(buyer, listingId),
                () => this._actions.TakeBackItemAsync(seller, listingId),
            ]).ConfigureAwait(false);

            Assert.That(results, Is.EquivalentTo(new[] { MarketResult.Success, MarketResult.ListingNotFound }));
            var isSold = results[0] == MarketResult.Success;
            sales += isSold ? 1 : 0;
            Assert.That(await IsInInventoryAsync(item, isSold ? buyer : seller).ConfigureAwait(false), Is.True);
            Assert.That(buyer.Account!.WCoinC, Is.EqualTo(StartCoins - (sales * Price)));

            // Makes place for the next one.
            var owner = isSold ? buyer : seller;
            var ownedItem = owner.Inventory!.Items.Single(i => i.GetId() == item.GetId());
            await owner.Inventory.RemoveItemAsync(ownedItem).ConfigureAwait(false);
            await owner.PersistenceContext.DeleteAsync(ownedItem).ConfigureAwait(false);
        }

        TestContext.Out.WriteLine($"{sales} of {rounds} items were sold.");

        Assert.That(await seller.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(await buyer.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(await CountAsync("CashShopCoinGrant").ConfigureAwait(false), Is.EqualTo(sales));
        await AssertNothingDuplicatedAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that nothing changes when the database rejects a save, and that the player can go on afterwards.
    /// </summary>
    [Test]
    public async Task RejectedSaveChangesNothingAsync()
    {
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var item = await this.AddItemAsync(seller).ConfigureAwait(false);
        var slot = item.ItemSlot;

        await using (await FailingInserts.CreateAsync("MarketListing", "23514").ConfigureAwait(false))
        {
            Assert.That(await this._actions.ListItemAsync(seller, slot, Price).ConfigureAwait(false), Is.EqualTo(MarketResult.Failed));
        }

        Assert.That(seller.Inventory!.GetItem(slot), Is.SameAs(item));
        Assert.That(await seller.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(await IsInInventoryAsync(item, seller).ConfigureAwait(false), Is.True);
        Assert.That(await this._actions.ListItemAsync(seller, slot, Price).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        var listingId = await QueryAsync<Guid>("""SELECT "Id" AS "Value" FROM data."MarketListing" """).ConfigureAwait(false);

        await using (await FailingInserts.CreateAsync("MarketTransaction", "23514").ConfigureAwait(false))
        {
            Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.ListingNotFound));
            Assert.That(await this._actions.TakeBackItemAsync(seller, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.ListingNotFound));
        }

        Assert.That(buyer.Account!.WCoinC, Is.EqualTo(StartCoins));
        Assert.That(await buyer.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(await IsOnMarketAsync(item).ConfigureAwait(false), Is.True);
        Assert.That(await CountAsync("CashShopCoinGrant").ConfigureAwait(false), Is.Zero);
        await AssertNothingDuplicatedAsync().ConfigureAwait(false);

        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        Assert.That(await IsInInventoryAsync(item, buyer).ConfigureAwait(false), Is.True);
        await AssertNothingDuplicatedAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that an unexpected error of the database ends the session of the player, and that nothing changes if it stays.
    /// </summary>
    [Test]
    public async Task UnknownErrorDisconnectsThePlayerAsync()
    {
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var (item, listingId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);

        await using (await FailingInserts.CreateAsync("MarketTransaction", "P0001").ConfigureAwait(false))
        {
            Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.Disconnected));
        }

        Assert.That(buyer.PlayerState.CurrentState, Is.EqualTo(PlayerState.Finished));
        Assert.That(await IsOnMarketAsync(item).ConfigureAwait(false), Is.True);
        Assert.That(await GetSavedCoinsAsync("test2").ConfigureAwait(false), Is.EqualTo(StartCoins));
        await AssertNothingDuplicatedAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that every action is done completely or not at all, when the connection is lost right before or after its commit.
    /// </summary>
    /// <param name="action">The action during which the connection is lost.</param>
    /// <param name="isCommitted">If set to <c>true</c>, the server still gets the commit, but its answer is lost.</param>
    [Test]
    [Combinatorial]
    public async Task LostConnectionDuplicatesNothingAsync([Values("list", "buy", "take back")] string action, [Values] bool isCommitted)
    {
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var player = action == "buy" ? buyer : seller;
        var item = await this.AddItemAsync(seller).ConfigureAwait(false);
        var listingId = Guid.Empty;
        if (action != "list")
        {
            Assert.That(await this._actions.ListItemAsync(seller, item.ItemSlot, Price).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
            listingId = await QueryAsync<Guid>("""SELECT "Id" AS "Value" FROM data."MarketListing" """).ConfigureAwait(false);
        }

        // There is nothing else to save, so the first commit is the one of the action.
        Assert.That(await player.SaveProgressAsync().ConfigureAwait(false), Is.True);
        this._proxy.CutAtNextCommit(isCommitted);
        var result = action switch
        {
            "list" => await this._actions.ListItemAsync(seller, item.ItemSlot, Price).ConfigureAwait(false),
            "buy" => await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false),
            _ => await this._actions.TakeBackItemAsync(seller, listingId).ConfigureAwait(false),
        };

        Assert.That(this._proxy.HasCut, Is.True);
        TestContext.Out.WriteLine($"{action}, committed: {isCommitted} => {result}");
        Assert.That(result, Is.AnyOf(MarketResult.Success, MarketResult.Disconnected));
        if (result == MarketResult.Success)
        {
            Assert.That(await player.SaveProgressAsync().ConfigureAwait(false), Is.True);
        }

        // The save of the logout includes the action if it wasn't committed before, and is rejected otherwise.
        await player.DisconnectAsync().ConfigureAwait(false);
        Assert.That(await CountAsync("MarketListing").ConfigureAwait(false), Is.EqualTo(1));
        Assert.That(await CountAsync("MarketTransaction").ConfigureAwait(false), Is.EqualTo(action == "list" ? 0 : 1));
        Assert.That(await CountAsync("CashShopCoinGrant").ConfigureAwait(false), Is.EqualTo(action == "buy" ? 1 : 0));
        Assert.That(await GetSavedCoinsAsync("test2").ConfigureAwait(false), Is.EqualTo(action == "buy" ? StartCoins - Price : StartCoins));
        Assert.That(action == "list" ? await IsOnMarketAsync(item).ConfigureAwait(false) : await IsInInventoryAsync(item, player).ConfigureAwait(false), Is.True);
        await AssertNothingDuplicatedAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Tests that an expired item can't be bought anymore, but waits for its seller.
    /// </summary>
    [Test]
    public async Task ExpiredItemWaitsForItsSellerAsync()
    {
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var (item, listingId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);
        await ExecuteAsync("""UPDATE data."MarketListing" SET "ExpiresAt" = now() - interval '1 second' """).ConfigureAwait(false);

        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.ListingNotFound));
        Assert.That(await this._actions.TakeBackItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.ListingNotFound));
        Assert.That(await this._actions.TakeBackItemAsync(seller, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        Assert.That(await this._actions.TakeBackItemAsync(seller, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.ListingNotFound));

        Assert.That(await IsInInventoryAsync(item, seller).ConfigureAwait(false), Is.True);
        Assert.That(await QueryAsync<int>("""SELECT "Kind" AS "Value" FROM data."MarketTransaction" """).ConfigureAwait(false), Is.EqualTo((int)MarketTransactionKind.Expiration));
        Assert.That(await CountAsync("CashShopCoinGrant").ConfigureAwait(false), Is.Zero);
    }

    /// <summary>
    /// Tests what the windows of the market show while items are listed, sold and expired.
    /// </summary>
    [Test]
    public async Task WindowsShowTheMarketAsync()
    {
        var windows = new MarketWindowActions();
        var search = new MarketSearch(MarketCategory.Weapons, MarketOrder.Newest, MarketItemOptions.Luck, 7, 0, "test1");
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var view = Mock.Get(buyer.ViewPlugIns.GetPlugIn<IMarketViewPlugIn>()!);
        var sellerView = Mock.Get(seller.ViewPlugIns.GetPlugIn<IMarketViewPlugIn>()!);
        MarketListingPage page = null!;
        view.Setup(v => v.ShowSearchResultAsync(It.IsAny<MarketListingPage>(), 5)).Callback((MarketListingPage p, byte _) => page = p);
        IReadOnlyList<MarketListing> own = [];
        sellerView.Setup(v => v.ShowOwnListingsAsync(It.IsAny<IReadOnlyList<MarketListing>>())).Callback((IReadOnlyList<MarketListing> l) => own = l);
        IReadOnlyList<MarketTransaction> history = [];
        sellerView.Setup(v => v.ShowHistoryAsync(It.IsAny<IReadOnlyList<MarketTransaction>>())).Callback((IReadOnlyList<MarketTransaction> t) => history = t);
        MarketState state = default;
        sellerView.Setup(v => v.ShowStateAsync(It.IsAny<MarketState>())).Callback((MarketState s) => state = s);

        await windows.SearchAsync(buyer, search, 5).ConfigureAwait(false);
        Assert.That(page.TotalCount, Is.Zero);

        var first = await this.AddItemAsync(seller).ConfigureAwait(false);
        await windows.ListItemAsync(seller, first.ItemSlot, Price).ConfigureAwait(false);
        var (second, secondId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);
        await this._plugIn.Catalog.InvalidateAsync().ConfigureAwait(false);
        await windows.SearchAsync(buyer, search, 5).ConfigureAwait(false);
        Assert.That(page.Listings.Select(listing => listing.Deposit!.Items.Single().GetId()), Is.EqualTo(new[] { second.GetId(), first.GetId() }));
        Assert.That(page.Listings.Select(listing => listing.Deposit!.Items.Single().Level), Is.All.EqualTo(7));

        await windows.BuyItemAsync(buyer, secondId).ConfigureAwait(false);
        view.Verify(v => v.ShowActionResultAsync(MarketActionKind.Buy, MarketResult.Success, secondId), Times.Once);
        await windows.SearchAsync(buyer, search, 5).ConfigureAwait(false);
        Assert.That(page.TotalCount, Is.EqualTo(1), "The sold item must disappear at once.");

        await ExecuteAsync("""UPDATE data."MarketListing" SET "ExpiresAt" = now() - interval '1 second' """).ConfigureAwait(false);
        await this._plugIn.Catalog.InvalidateAsync().ConfigureAwait(false);
        await windows.SearchAsync(buyer, search, 5).ConfigureAwait(false);
        Assert.That(page.TotalCount, Is.Zero, "An expired item can't be bought.");
        await windows.ShowOwnListingsAsync(seller).ConfigureAwait(false);
        Assert.That(own.Single().Deposit!.Items.Single().GetId(), Is.EqualTo(first.GetId()), "An expired item waits for its seller.");

        await windows.ShowHistoryAsync(seller).ConfigureAwait(false);
        Assert.That((history.Single().Kind, history.Single().Price), Is.EqualTo((MarketTransactionKind.Sale, Price)));
        await windows.ShowStateAsync(seller).ConfigureAwait(false);
        Assert.That((state.ListingCount, state.RecentIncome), Is.EqualTo((1, Price)));
    }

    /// <summary>
    /// Tests that nothing is shown to players who don't talk to the NPC, or while the market is closed.
    /// </summary>
    [Test]
    public async Task WindowsNeedTheNpcAndAnOpenMarketAsync()
    {
        var windows = new MarketWindowActions();
        var search = new MarketSearch(MarketCategory.All, MarketOrder.Newest, MarketItemOptions.None, 0, 0, string.Empty);
        var player = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var view = Mock.Get(player.ViewPlugIns.GetPlugIn<IMarketViewPlugIn>()!);

        this._gameContext.PlugInManager.DeactivatePlugIn<MarketFeaturePlugIn>();
        await windows.SearchAsync(player, search, 0).ConfigureAwait(false);
        await windows.ShowSellerAsync(player, "test1Dk").ConfigureAwait(false);
        await windows.ShowOwnListingsAsync(player).ConfigureAwait(false);
        await windows.ShowHistoryAsync(player).ConfigureAwait(false);
        view.VerifyNoOtherCalls();
        await windows.ShowStateAsync(player).ConfigureAwait(false);
        view.Verify(v => v.ShowStateAsync(It.Is<MarketState>(state => state.Configuration == null)), Times.Once, "The buttons of the NPC have to know that it's closed.");

        this._gameContext.PlugInManager.ActivatePlugIn<MarketFeaturePlugIn>();
        await player.PlayerState.TryAdvanceToAsync(PlayerState.EnteredWorld).ConfigureAwait(false);
        await windows.SearchAsync(player, search, 0).ConfigureAwait(false);
        await windows.ShowStateAsync(player).ConfigureAwait(false);
        view.VerifyNoOtherCalls();
    }

    /// <summary>
    /// Tests that the time in which the market was closed doesn't count for the expiration.
    /// </summary>
    [Test]
    public async Task ClosedMarketPostponesExpirationAsync()
    {
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var (_, runningId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);
        var (_, expiredId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);

        // It's in the future, so that the periodic task doesn't interfere.
        var start = new DateTime(2100, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var interval = TimeSpan.FromMinutes(5);
        await ExecuteAsync($"""
            INSERT INTO data."MarketClock" ("Id", "LastOpenAt") VALUES ('00000000-0000-0000-0000-000000000001', '2099-12-31 23:59:00Z')
                ON CONFLICT ("Id") DO UPDATE SET "LastOpenAt" = excluded."LastOpenAt";
            UPDATE data."MarketListing" SET "ExpiresAt" = '2100-01-01 01:00:00Z' WHERE "Id" = '{runningId}';
            UPDATE data."MarketListing" SET "ExpiresAt" = '2099-12-31 23:00:00Z' WHERE "Id" = '{expiredId}';
            """).ConfigureAwait(false);

        using var context = this._contextProvider.CreateNewPlayerContext(this._configuration);
        Assert.That(await context.KeepMarketOpenAsync(start, interval).ConfigureAwait(false), Is.EqualTo(TimeSpan.Zero));
        Assert.That(await context.KeepMarketOpenAsync(start.AddMinutes(1), interval).ConfigureAwait(false), Is.EqualTo(TimeSpan.Zero));
        Assert.That(await context.KeepMarketOpenAsync(start.AddMinutes(1).AddDays(3), interval).ConfigureAwait(false), Is.EqualTo(TimeSpan.FromDays(3)));
        Assert.That(await context.KeepMarketOpenAsync(start.AddMinutes(1).AddDays(3), interval).ConfigureAwait(false), Is.EqualTo(TimeSpan.Zero));

        Assert.That(await GetExpirationAsync(runningId).ConfigureAwait(false), Is.EqualTo(start.AddHours(1).AddDays(3)));
        Assert.That(await GetExpirationAsync(expiredId).ConfigureAwait(false), Is.EqualTo(start.AddHours(-1)));
    }

    /// <summary>
    /// Tests the conditions which an action has to fulfill. None of the refused actions changes anything.
    /// </summary>
    [Test]
    public async Task RefusedActionsChangeNothingAsync()
    {
        var configuration = this._plugIn.Configuration!;
        configuration.MaximumListingsPerAccount = 1;
        configuration.MinimumPrice = 10;
        configuration.MaximumPrice = StartCoins + 1;
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var item = await this.AddItemAsync(seller).ConfigureAwait(false);
        var slot = item.ItemSlot;

        async Task AssertListingAsync(MarketResult expected, byte itemSlot, int price)
            => Assert.That(await this._actions.ListItemAsync(seller, itemSlot, price).ConfigureAwait(false), Is.EqualTo(expected));

        await AssertListingAsync(MarketResult.PriceNotAllowed, slot, 9).ConfigureAwait(false);
        await AssertListingAsync(MarketResult.PriceNotAllowed, slot, -10).ConfigureAwait(false);
        await AssertListingAsync(MarketResult.PriceNotAllowed, slot, StartCoins + 2).ConfigureAwait(false);
        await AssertListingAsync(MarketResult.ItemNotFound, (byte)(slot + 20), Price).ConfigureAwait(false);
        await AssertListingAsync(MarketResult.ItemNotFound, seller.Inventory!.EquippedItems.First().ItemSlot, Price).ConfigureAwait(false);
        await AssertListingAsync(MarketResult.ItemNotFound, InventoryConstants.FirstStoreItemSlotIndex, Price).ConfigureAwait(false);

        item.ExpiresAt = DateTime.UtcNow.AddDays(1);
        await AssertListingAsync(MarketResult.ItemNotSellable, slot, Price).ConfigureAwait(false);
        item.ExpiresAt = null;

        // Without talking to Julia, nothing is possible.
        var julia = seller.OpenedNpc;
        seller.OpenedNpc = new NonPlayerCharacter(null!, new MonsterDefinition { NpcWindow = NpcWindow.VaultStorage }, null!);
        await AssertListingAsync(MarketResult.NotAvailable, slot, Price).ConfigureAwait(false);
        seller.OpenedNpc = julia;

        await AssertListingAsync(MarketResult.Success, slot, StartCoins + 1).ConfigureAwait(false);
        var listingId = await QueryAsync<Guid>("""SELECT "Id" AS "Value" FROM data."MarketListing" """).ConfigureAwait(false);
        var secondItem = await this.AddItemAsync(seller).ConfigureAwait(false);
        await AssertListingAsync(MarketResult.TooManyListings, secondItem.ItemSlot, Price).ConfigureAwait(false);

        Assert.That(await this._actions.BuyItemAsync(seller, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.OwnListing));
        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.NotEnoughCoins));
        Assert.That(await this._actions.BuyItemAsync(buyer, Guid.NewGuid()).ConfigureAwait(false), Is.EqualTo(MarketResult.ListingNotFound));
        Assert.That(await this._actions.TakeBackItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.ListingNotFound));

        await ExecuteAsync($"""UPDATE data."MarketListing" SET "Price" = {Price}""").ConfigureAwait(false);
        while (buyer.Inventory!.CheckInvSpace(item) is not null)
        {
            await this.AddItemAsync(buyer).ConfigureAwait(false);
        }

        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.InventoryFull));

        // While the market is closed, e.g. for maintenance, everything stays as it is.
        this._gameContext.PlugInManager.DeactivatePlugIn(typeof(MarketFeaturePlugIn));
        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.NotAvailable));
        Assert.That(await this._actions.TakeBackItemAsync(seller, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.NotAvailable));

        Assert.That(await buyer.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(await IsOnMarketAsync(item).ConfigureAwait(false), Is.True);
        Assert.That(await CountAsync("MarketTransaction").ConfigureAwait(false), Is.Zero);
        Assert.That(await GetSavedCoinsAsync("test2").ConfigureAwait(false), Is.EqualTo(StartCoins));
    }

    /// <summary>
    /// Tests that a character can't be deleted while its items are on the market, and that the history outlives the character.
    /// </summary>
    [Test]
    public async Task CharacterWithListingsCannotBeDeletedAsync()
    {
        const string name = "test5Dk";
        var seller = await this.CreatePlayerAsync("test5").ConfigureAwait(false);
        var (_, listingId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);
        await seller.DisconnectAsync().ConfigureAwait(false);

        seller = await this.CreatePlayerInCharacterSelectionAsync("test5").ConfigureAwait(false);
        await new DeleteCharacterAction().DeleteCharacterAsync(seller, name, "test5").ConfigureAwait(false);
        var view = Mock.Get(seller.ViewPlugIns.GetPlugIn<IShowCharacterDeleteResponsePlugIn>()!);
        view.Verify(p => p.ShowCharacterDeleteResponseAsync(CharacterDeleteResult.Unsuccessful), Times.Once);

        // After the sale, the listing doesn't matter anymore.
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        await new DeleteCharacterAction().DeleteCharacterAsync(seller, name, "test5").ConfigureAwait(false);
        view.Verify(p => p.ShowCharacterDeleteResponseAsync(CharacterDeleteResult.Successful), Times.Once);
        Assert.That(await CountAsync("MarketListing").ConfigureAwait(false), Is.Zero);
        Assert.That(await QueryAsync<string>("""SELECT "SellerName" AS "Value" FROM data."MarketTransaction" WHERE "ListingId" IS NULL""").ConfigureAwait(false), Is.EqualTo(name));
    }

    /// <summary>
    /// Tests that a purchase is rejected without a charge, when the listing is deleted at the same time.
    /// </summary>
    [Test]
    public async Task PurchaseOfDeletedListingIsRejectedAsync()
    {
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var buyer = await this.CreatePlayerAsync("test2").ConfigureAwait(false);
        var (item, listingId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);
        var storageId = await QueryAsync<Guid>("""SELECT "DepositId" AS "Value" FROM data."MarketListing" """).ConfigureAwait(false);

        await using (var context = new EntityDataContext())
        {
            await using var transaction = await context.Database.BeginTransactionAsync().ConfigureAwait(false);
            await context.Database.ExecuteSqlAsync($"""DELETE FROM data."MarketListing" WHERE "Id" = {listingId}""").ConfigureAwait(false);
            var purchase = Task.Run(async () => await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false));

            // Longer than the deadlock_timeout of PostgreSQL (1 s). So if the purchase locked the item before the listing,
            // the commit would always be the one which is cancelled because of the deadlock.
            await Task.Delay(2000).ConfigureAwait(false);
            Assert.That(purchase.IsCompleted, Is.False);
            await transaction.CommitAsync().ConfigureAwait(false);
            Assert.That(await purchase.ConfigureAwait(false), Is.EqualTo(MarketResult.ListingNotFound));
        }

        Assert.That(buyer.Account!.WCoinC, Is.EqualTo(StartCoins));
        Assert.That(buyer.Inventory!.Items.Any(i => i.GetId() == item.GetId()), Is.False);
        Assert.That(await buyer.SaveProgressAsync().ConfigureAwait(false), Is.True);
        Assert.That(await GetSavedCoinsAsync("test2").ConfigureAwait(false), Is.EqualTo(StartCoins));
        Assert.That(await CountAsync("CashShopCoinGrant").ConfigureAwait(false), Is.Zero);
        Assert.That(await QueryAsync<int>($"""SELECT count(*)::int AS "Value" FROM data."ItemStorage" WHERE "Id" = '{storageId}'""").ConfigureAwait(false), Is.Zero);
        Assert.That(await QueryAsync<int>($"""SELECT count(*)::int AS "Value" FROM data."Item" WHERE "Id" = '{item.GetId()}'""").ConfigureAwait(false), Is.Zero);
    }

    /// <summary>
    /// Tests that a seller has one stall on the market map while items are for sale, also while being offline.
    /// </summary>
    [Test]
    public async Task SellerHasOneStallWhileItemsAreForSaleAsync()
    {
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var map = (await this._gameContext.GetMapAsync((ushort)MarketStalls.MapNumber).ConfigureAwait(false))!;
        await this.UpdateStallsAsync().ConfigureAwait(false);
        Assert.That(map.GetObjects<MarketStall>(), Is.Empty);

        var (_, firstId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);
        await seller.DisconnectAsync().ConfigureAwait(false);
        await this.UpdateStallsAsync().ConfigureAwait(false);
        var stall = map.GetObjects<MarketStall>().Single();
        Assert.That((stall.SellerName, stall.ItemCount), Is.EqualTo(("test1Dk", 1)));
        Assert.That(stall.Appearance.CharacterClass, Is.Not.Null);
        Assert.That(stall.Appearance.EquippedItems, Is.Not.Empty, "The stall must wear the equipment of the seller.");
        Assert.That(map.Terrain.WalkMap[stall.Position.X, stall.Position.Y], Is.True);
        Assert.That(map.GetObject(stall.Id), Is.SameAs(stall));

        seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var (_, secondId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);
        await this.UpdateStallsAsync().ConfigureAwait(false);
        Assert.That(map.GetObjects<MarketStall>().Single(), Is.SameAs(stall), "It stays at its place.");
        Assert.That(stall.ItemCount, Is.EqualTo(2));

        Assert.That(await this._actions.TakeBackItemAsync(seller, firstId).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        Assert.That(await this._actions.TakeBackItemAsync(seller, secondId).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        await this.UpdateStallsAsync().ConfigureAwait(false);
        Assert.That(map.GetObjects<MarketStall>(), Is.Empty);
        Assert.That(stall.CurrentMap, Is.Null);
    }

    /// <summary>
    /// Tests that the configured number of stalls isn't exceeded, and that they have different places.
    /// </summary>
    [Test]
    public async Task NumberOfStallsIsLimitedAsync()
    {
        foreach (var name in new[] { "test1", "test2", "test3" })
        {
            await this.ListNewItemAsync(await this.CreatePlayerAsync(name).ConfigureAwait(false)).ConfigureAwait(false);
        }

        var map = (await this._gameContext.GetMapAsync((ushort)MarketStalls.MapNumber).ConfigureAwait(false))!;
        await this.UpdateStallsAsync().ConfigureAwait(false);
        Assert.That(map.GetObjects<MarketStall>().Select(stall => stall.Position).Distinct().Count(), Is.EqualTo(3));
        var gate = map.Definition.ExitGates.First(g => g.IsSpawnGate);
        Assert.That(map.GetObjects<MarketStall>().Any(stall => stall.Position.X >= gate.X1 && stall.Position.X <= gate.X2 && stall.Position.Y >= gate.Y1 && stall.Position.Y <= gate.Y2), Is.False, "Players arrive there.");

        this._plugIn.Configuration = new MarketConfiguration { MaximumStalls = 2 };
        await this.UpdateStallsAsync().ConfigureAwait(false);
        Assert.That(map.GetObjects<MarketStall>().Select(stall => stall.SellerName), Is.EquivalentTo(new[] { "test2Dk", "test3Dk" }));

        this._plugIn.Configuration = new MarketConfiguration { MaximumStalls = 0 };
        await this.UpdateStallsAsync().ConfigureAwait(false);
        Assert.That(map.GetObjects<MarketStall>(), Is.Empty);
    }

    /// <summary>
    /// Tests that the stalls disappear when the market is closed, although its periodic task isn't executed anymore.
    /// </summary>
    [Test]
    public async Task ClosedMarketHasNoStallsAsync()
    {
        await this.ListNewItemAsync(await this.CreatePlayerAsync("test1").ConfigureAwait(false)).ConfigureAwait(false);
        var map = (await this._gameContext.GetMapAsync((ushort)MarketStalls.MapNumber).ConfigureAwait(false))!;
        await this.UpdateStallsAsync().ConfigureAwait(false);
        Assert.That(map.GetObjects<MarketStall>(), Has.Count.EqualTo(1));

        this._gameContext.PlugInManager.DeactivatePlugIn<MarketFeaturePlugIn>();
        Assert.That(() => map.GetObjects<MarketStall>(), Is.Empty.After(5000, 20));

        this._gameContext.PlugInManager.ActivatePlugIn<MarketFeaturePlugIn>();
        await this.UpdateStallsAsync().ConfigureAwait(false);
        Assert.That(map.GetObjects<MarketStall>(), Has.Count.EqualTo(1));
    }

    /// <summary>
    /// Tests that a player can buy the items of a stall in view without the NPC, and nothing else.
    /// </summary>
    [Test]
    public async Task StallSellsOnlyItsItemsAsync()
    {
        var windows = new MarketWindowActions();
        var seller = await this.CreatePlayerAsync("test1").ConfigureAwait(false);
        var (item, listingId) = await this.ListNewItemAsync(seller).ConfigureAwait(false);
        var (_, otherId) = await this.ListNewItemAsync(await this.CreatePlayerAsync("test2").ConfigureAwait(false)).ConfigureAwait(false);
        await this.UpdateStallsAsync().ConfigureAwait(false);
        var (buyer, stall) = await this.CreateVisitorAsync("test3", "test1Dk").ConfigureAwait(false);
        var view = Mock.Get(buyer.ViewPlugIns.GetPlugIn<IMarketViewPlugIn>()!);
        var ownItem = await this.AddItemAsync(buyer).ConfigureAwait(false);

        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.NotAvailable), "The stall wasn't visited yet.");
        await windows.ShowStallAsync(buyer, stall.Id).ConfigureAwait(false);
        view.Verify(v => v.ShowSellerAsync("test1Dk", It.Is<IReadOnlyList<MarketListing>>(listings => listings.Single().GetId() == listingId)), Times.Once);
        view.Verify(v => v.ShowStateAsync(It.Is<MarketState>(state => state.Configuration != null)), Times.Once);

        Assert.That(await this._actions.BuyItemAsync(buyer, otherId).ConfigureAwait(false), Is.EqualTo(MarketResult.ListingNotFound), "It belongs to another stall.");
        Assert.That(await this._actions.ListItemAsync(buyer, ownItem.ItemSlot, Price).ConfigureAwait(false), Is.EqualTo(MarketResult.NotAvailable), "Selling requires the NPC.");

        var position = buyer.Position;
        buyer.Position = new Point((byte)(stall.Position.X + buyer.InfoRange + 1), stall.Position.Y);
        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.NotAvailable), "The stall is out of view.");
        buyer.Position = position;

        await buyer.PlayerState.TryAdvanceToAsync(PlayerState.TradeRequested).ConfigureAwait(false);
        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.NotAvailable), "The player is trading.");
        await buyer.PlayerState.TryAdvanceToAsync(PlayerState.EnteredWorld).ConfigureAwait(false);

        Assert.That(await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        Assert.That(buyer.PlayerState.CurrentState, Is.EqualTo(PlayerState.EnteredWorld), "The player can walk on.");
        Assert.That(await IsInInventoryAsync(item, buyer).ConfigureAwait(false), Is.True);
        await AssertNothingDuplicatedAsync().ConfigureAwait(false);

        await this.UpdateStallsAsync().ConfigureAwait(false);
        await windows.ShowStallAsync(buyer, stall.Id).ConfigureAwait(false);
        view.Verify(v => v.ShowSellerAsync(string.Empty, It.Is<IReadOnlyList<MarketListing>>(listings => listings.Count == 0)), Times.Once, "Everything was sold.");
    }

    /// <summary>
    /// Tests that no trade can start during a purchase at a stall. A trade restores the inventory when it's cancelled, so
    /// it could bring back what the purchase changed.
    /// </summary>
    [Test]
    public async Task NoTradeStartsDuringPurchaseAtStallAsync()
    {
        var (_, listingId) = await this.ListNewItemAsync(await this.CreatePlayerAsync("test1").ConfigureAwait(false)).ConfigureAwait(false);
        await this.UpdateStallsAsync().ConfigureAwait(false);
        var (buyer, stall) = await this.CreateVisitorAsync("test3", "test1Dk").ConfigureAwait(false);
        await new MarketWindowActions().ShowStallAsync(buyer, stall.Id).ConfigureAwait(false);

        // The purchase waits for the row of the listing, which another transaction holds.
        await using var context = new EntityDataContext();
        await using var transaction = await context.Database.BeginTransactionAsync().ConfigureAwait(false);
        await context.Database.ExecuteSqlAsync($"""SELECT 1 FROM data."MarketListing" WHERE "Id" = {listingId} FOR UPDATE""").ConfigureAwait(false);
        var purchase = Task.Run(async () => await this._actions.BuyItemAsync(buyer, listingId).ConfigureAwait(false));
        Assert.That(() => buyer.PlayerState.CurrentState, Is.EqualTo(PlayerState.NpcDialogOpened).After(5000, 5));
        Assert.That(await buyer.PlayerState.TryAdvanceToAsync(PlayerState.TradeRequested).ConfigureAwait(false), Is.False);
        Assert.That(purchase.IsCompleted, Is.False);
        await transaction.RollbackAsync().ConfigureAwait(false);

        Assert.That(await purchase.ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        Assert.That(buyer.PlayerState.CurrentState, Is.EqualTo(PlayerState.EnteredWorld));
        await AssertNothingDuplicatedAsync().ConfigureAwait(false);
    }

    private static async Task<MarketResult[]> RunAtTheSameTimeAsync(IEnumerable<Func<ValueTask<MarketResult>>> actions)
    {
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var tasks = actions.Select(action => Task.Run(async () =>
        {
            await start.Task.ConfigureAwait(false);
            return await action().ConfigureAwait(false);
        })).ToList();
        start.SetResult();
        return await Task.WhenAll(tasks).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks the whole database: no coins were created or lost, and the item of each listing is where its status says.
    /// </summary>
    /// <param name="commission">The expected commission of all sales.</param>
    private static async Task AssertNothingDuplicatedAsync(int commission = 0)
    {
        var accounts = await CountAsync("Account").ConfigureAwait(false);
        var coins = await QueryAsync<long>("""
            SELECT ((SELECT sum("WCoinC") FROM data."Account") + (SELECT coalesce(sum("Amount"), 0) FROM data."CashShopCoinGrant" WHERE "AppliedAt" IS NULL))::bigint AS "Value"
            """).ConfigureAwait(false);
        Assert.That(coins, Is.EqualTo(((long)accounts * StartCoins) - commission), "All coins of the server");

        // An open listing holds exactly one item, and a closed one none.
        var wrongListings = await QueryAsync<int>("""
            SELECT count(*)::int AS "Value" FROM data."MarketListing" l
            WHERE (SELECT count(*) FROM data."Item" i WHERE i."ItemStorageId" = l."DepositId") <> CASE WHEN l."Status" = 0 THEN 1 ELSE 0 END
                OR (SELECT count(*) FROM data."MarketTransaction" t WHERE t."ListingId" = l."Id") <> CASE WHEN l."Status" = 0 THEN 0 ELSE 1 END
            """).ConfigureAwait(false);
        Assert.That(wrongListings, Is.Zero);
    }

    private static async Task<bool> IsOnMarketAsync(Item item)
        => await QueryAsync<int>($"""
            SELECT count(*)::int AS "Value" FROM data."Item" i JOIN data."MarketListing" l ON l."DepositId" = i."ItemStorageId" WHERE i."Id" = '{item.GetId()}' AND l."Status" = 0
            """).ConfigureAwait(false) == 1;

    private static async Task<bool> IsInInventoryAsync(Item item, Player player)
        => await QueryAsync<int>($"""
            SELECT count(*)::int AS "Value" FROM data."Item" i JOIN data."Character" c ON c."InventoryId" = i."ItemStorageId" WHERE i."Id" = '{item.GetId()}' AND c."Name" = '{player.Account!.LoginName}Dk'
            """).ConfigureAwait(false) == 1;

    private static Task<int> GetSavedCoinsAsync(string loginName)
        => QueryAsync<int>($"""SELECT "WCoinC" AS "Value" FROM data."Account" WHERE "LoginName" = '{loginName}'""");

    private static Task<DateTime> GetExpirationAsync(Guid listingId)
        => QueryAsync<DateTime>($"""SELECT "ExpiresAt" AS "Value" FROM data."MarketListing" WHERE "Id" = '{listingId}'""");

    private static Task<int> CountAsync(string table)
        => QueryAsync<int>($"""SELECT count(*)::int AS "Value" FROM data."{table}" """);

    private static async Task<T> QueryAsync<T>(string sql)
    {
        await using var context = new EntityDataContext();
        return (await context.Database.SqlQueryRaw<T>(sql).ToListAsync().ConfigureAwait(false)).Single();
    }

    private static async Task ExecuteAsync(string sql)
    {
        await using var context = new EntityDataContext();
        await context.Database.ExecuteSqlRawAsync(sql).ConfigureAwait(false);
    }

    private async Task<(Item Item, Guid ListingId)> ListNewItemAsync(Player seller)
    {
        var item = await this.AddItemAsync(seller).ConfigureAwait(false);
        Assert.That(await this._actions.ListItemAsync(seller, item.ItemSlot, Price).ConfigureAwait(false), Is.EqualTo(MarketResult.Success));
        var listingId = await QueryAsync<Guid>($"""
            SELECT l."Id" AS "Value" FROM data."MarketListing" l JOIN data."Item" i ON i."ItemStorageId" = l."DepositId" WHERE i."Id" = '{item.GetId()}'
            """).ConfigureAwait(false);
        return (item, listingId);
    }

    private async Task<Item> AddItemAsync(Player player)
    {
        var definition = this._configuration.Items.First(item => item is { Group: 0, Number: 3 });
        var item = player.PersistenceContext.CreateNew<Item>();
        item.Definition = definition;
        item.Level = 7;
        item.Durability = definition.Durability;
        var link = player.PersistenceContext.CreateNew<ItemOptionLink>();
        link.ItemOption = definition.PossibleItemOptions.SelectMany(options => options.PossibleOptions).First(option => option.OptionType == ItemOptionTypes.Luck);
        item.ItemOptions.Add(link);
        Assert.That(await player.Inventory!.AddItemAsync(item).ConfigureAwait(false), Is.True);
        return item;
    }

    private async Task<Player> CreatePlayerInCharacterSelectionAsync(string loginName)
    {
        var player = new DatabasePlayer(this._gameContext);
        this._players.Add(player);
        player.Account = await player.PersistenceContext.GetAccountByLoginNameAsync(loginName).ConfigureAwait(false);
        await player.PlayerState.TryAdvanceToAsync(PlayerState.LoginScreen).ConfigureAwait(false);
        await player.PlayerState.TryAdvanceToAsync(PlayerState.Authenticated).ConfigureAwait(false);
        await player.PlayerState.TryAdvanceToAsync(PlayerState.CharacterSelection).ConfigureAwait(false);
        return player;
    }

    /// <summary>
    /// Runs the periodic task of the market, like the game server does.
    /// </summary>
    private async Task UpdateStallsAsync()
    {
        await this._plugIn.Catalog.InvalidateAsync().ConfigureAwait(false);
        var task = this._gameContext.PlugInManager.GetPlugInPoint<IPeriodicTaskPlugIn>()!;
        foreach (var plugIn in this._gameContext.PlugInManager.GetActivePlugInsOf<IPeriodicTaskPlugIn>())
        {
            plugIn.ForceStart();
        }

        await task.ExecuteTaskAsync(this._gameContext).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a player who walks around next to the stall of a seller.
    /// </summary>
    private async Task<(Player Player, MarketStall Stall)> CreateVisitorAsync(string loginName, string sellerName)
    {
        var player = await this.CreatePlayerAsync(loginName).ConfigureAwait(false);
        var map = (await this._gameContext.GetMapAsync((ushort)MarketStalls.MapNumber).ConfigureAwait(false))!;
        var stall = map.GetObjects<MarketStall>().Single(s => s.SellerName == sellerName);
        player.OpenedNpc = null;
        await player.PlayerState.TryAdvanceToAsync(PlayerState.EnteredWorld).ConfigureAwait(false);
        await player.WarpToAsync(map.Definition.ExitGates.First(gate => gate.IsSpawnGate)).ConfigureAwait(false);
        await player.ClientReadyAfterMapChangeAsync().ConfigureAwait(false);
        player.Position = stall.Position;
        return (player, stall);
    }

    private async Task<Player> CreatePlayerAsync(string loginName)
    {
        var player = await this.CreatePlayerInCharacterSelectionAsync(loginName).ConfigureAwait(false);
        await player.SetSelectedCharacterAsync(player.Account!.Characters.Single(character => character.Name == loginName + "Dk")).ConfigureAwait(false);
        await player.PlayerState.TryAdvanceToAsync(PlayerState.EnteredWorld).ConfigureAwait(false);

        // The test characters have a full inventory.
        foreach (var item in player.Inventory!.Items.Where(item => item.ItemSlot >= InventoryConstants.EquippableSlotsCount).ToList())
        {
            await player.Inventory.RemoveItemAsync(item).ConfigureAwait(false);
            await player.PersistenceContext.DeleteAsync(item).ConfigureAwait(false);
        }

        await player.PlayerState.TryAdvanceToAsync(PlayerState.NpcDialogOpened).ConfigureAwait(false);
        player.OpenedNpc = new NonPlayerCharacter(null!, new MonsterDefinition { NpcWindow = NpcWindow.JuliaWarpMarketServer }, null!);
        return player;
    }

    private sealed class DatabasePlayer(IGameContext gameContext) : Player(gameContext)
    {
        /// <inheritdoc />
        protected override ICustomPlugInContainer<IViewPlugIn> CreateViewPlugInContainer() => new MockViewPlugInContainer();
    }

    /// <summary>
    /// Lets the database reject new rows of a table with an error code, until it's disposed.
    /// </summary>
    private sealed class FailingInserts : IAsyncDisposable
    {
        public static async Task<FailingInserts> CreateAsync(string table, string errorCode)
        {
            await ExecuteAsync($"""
                CREATE FUNCTION data.fail_market() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test' USING ERRCODE = '{errorCode}'; END $$;
                CREATE TRIGGER fail_market BEFORE INSERT ON data."{table}" FOR EACH ROW EXECUTE FUNCTION data.fail_market();
                """).ConfigureAwait(false);
            return new FailingInserts();
        }

        /// <inheritdoc />
        public async ValueTask DisposeAsync() => await ExecuteAsync("DROP FUNCTION data.fail_market() CASCADE").ConfigureAwait(false);
    }

    /// <summary>
    /// Leads the connections of the players through the proxy.
    /// </summary>
    private sealed class ProxySettingProvider(IDatabaseConnectionSettingProvider settings, string proxyConnectionString) : IDatabaseConnectionSettingProvider
    {
        public Task? Initialization => null;

        public Task InitializeAsync(CancellationToken cancellationToken) => settings.InitializeAsync(cancellationToken);

        public ConnectionSetting GetConnectionSetting<TContextType>()
            where TContextType : DbContext
            => this.GetConnectionSetting(typeof(TContextType));

        public ConnectionSetting GetConnectionSetting(Type contextType)
        {
            var setting = settings.GetConnectionSetting(contextType);
            return contextType == typeof(AccountContext)
                ? new ConnectionSetting { ContextTypeName = setting.ContextTypeName, ConnectionString = proxyConnectionString, DatabaseEngine = setting.DatabaseEngine }
                : setting;
        }
    }
}
