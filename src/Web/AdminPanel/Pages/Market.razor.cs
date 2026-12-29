// <copyright file="Market.razor.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Pages;

using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.Persistence.Market;
using MUnique.OpenMU.Web.AdminPanel.Operations;
using MUnique.OpenMU.Web.AdminPanel.Operations.Market;
using MUnique.OpenMU.Web.AdminPanel.Properties;
using MUnique.OpenMU.Web.AdminPanel.Services;
using MUnique.OpenMU.Web.Shared.Components.Toast;

/// <summary>
/// Shows the items which players offer on the market, and all of its transactions.
/// </summary>
public partial class Market : ComponentBase
{
    private const string TransactionsView = "transactions";
    private const string ForSaleState = "sale";
    private const string ExpiredState = "expired";
    private const int PageSize = 50;

    private string? _item;
    private string? _seller;
    private string _state = string.Empty;
    private MarketListingOrder _order;
    private MarketListingSearch _listingSearch = new();
    private ListedItems? _listings;
    private int _listingsPage = 1;

    private MarketTransactionKind? _kind;
    private string? _soldItem;
    private string? _player;
    private DateTime? _since;
    private DateTime? _until;
    private MarketTransactionSearch _transactionSearch = new();
    private StoredMarketTransactionPage? _transactions;
    private int _transactionsPage = 1;

    private bool _isLoading;
    private string? _loadedView;

    /// <summary>
    /// Gets or sets the view: <c>transactions</c>, or none for the items on the market.
    /// </summary>
    [SupplyParameterFromQuery(Name = "view")]
    public string? View { get; set; }

    private static string CoinName => CashShopCoinCaption.Get(CashShopCoinType.WCoinC);

    [Inject]
    private MarketOperations Operations { get; set; } = null!;

    [Inject]
    private IToastService ToastService { get; set; } = null!;

    [Inject]
    private ILogger<Market> Logger { get; set; } = null!;

    private bool IsTransactions => this.View == TransactionsView;

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // Operations need an interactive circuit, so nothing can be loaded while the page is prerendered.
        var view = this.IsTransactions ? TransactionsView : string.Empty;
        if (this._loadedView != view && !this._isLoading)
        {
            this._loadedView = view;
            await (this.IsTransactions ? this.LoadTransactionsAsync(this._transactionsPage) : this.LoadListingsAsync(this._listingsPage)).ConfigureAwait(true);
            this.StateHasChanged();
        }
    }

    private static string Format(long value) => value.ToString("N0", CultureInfo.CurrentCulture);

    private static string Format(DateTime time) => time.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    private static int GetPageCount(int total) => (total + PageSize - 1) / PageSize;

    private static string GetCaption(MarketTransactionKind kind) => kind switch
    {
        MarketTransactionKind.Sale => Resources.MarketSale,
        MarketTransactionKind.Withdrawal => Resources.MarketWithdrawal,
        MarketTransactionKind.Expiration => Resources.MarketExpiration,
        _ => kind.ToString(),
    };

    private static string GetCaption(MarketListingOrder order) => order switch
    {
        MarketListingOrder.LowestPrice => Resources.MarketLowestPrice,
        MarketListingOrder.HighestPrice => Resources.MarketHighestPrice,
        MarketListingOrder.FirstToExpire => Resources.MarketFirstToExpire,
        _ => Resources.MarketNewest,
    };

    private Task SearchListingsAsync()
    {
        bool? isExpired = this._state switch
        {
            ForSaleState => false,
            ExpiredState => true,
            _ => null,
        };
        this._listingSearch = new MarketListingSearch(this._item, this._seller, isExpired, this._order);
        return this.LoadListingsAsync(1);
    }

    private Task SearchTransactionsAsync()
    {
        this._transactionSearch = new MarketTransactionSearch(
            this._kind,
            this._soldItem,
            this._player,
            this._since is { } since ? DateTime.SpecifyKind(since.Date, DateTimeKind.Utc) : null,
            this._until is { } until ? DateTime.SpecifyKind(until.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc) : null);
        return this.LoadTransactionsAsync(1);
    }

    private Task LoadListingsAsync(int page) => this.RunAsync(async () =>
    {
        this._listings = await this.Operations.GetListingsAsync(this._listingSearch, (page - 1) * PageSize, PageSize, default).ConfigureAwait(true);
        this._listingsPage = page;
    });

    private Task LoadTransactionsAsync(int page) => this.RunAsync(async () =>
    {
        this._transactions = await this.Operations.GetTransactionsAsync(this._transactionSearch, (page - 1) * PageSize, PageSize, default).ConfigureAwait(true);
        this._transactionsPage = page;
    });

    private async Task RunAsync(Func<Task> action)
    {
        if (this._isLoading)
        {
            return;
        }

        this._isLoading = true;
        this.StateHasChanged();
        try
        {
            await action().ConfigureAwait(true);
        }
        catch (AdminOperationException ex)
        {
            this.ToastService.ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            this.Logger.LogError(ex, "An unexpected error occurred on the market page.");
            this.ToastService.ShowError(string.Format(CultureInfo.CurrentCulture, Resources.UnexpectedErrorOccurred, ex.Message));
        }
        finally
        {
            this._isLoading = false;
        }
    }
}
