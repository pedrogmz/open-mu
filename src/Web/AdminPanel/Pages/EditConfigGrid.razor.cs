// <copyright file="EditConfigGrid.razor.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Pages;

using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Threading;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.Web.AdminPanel.Auth;
using MUnique.OpenMU.Web.AdminPanel.Components.ItemDefinitions;
using MUnique.OpenMU.Web.AdminPanel.Properties;
using MUnique.OpenMU.Web.AdminPanel.Services;
using MUnique.OpenMU.Web.Shared;
using MUnique.OpenMU.Web.Shared.Components;
using MUnique.OpenMU.Web.Shared.Components.Modal;
using MUnique.OpenMU.Web.Shared.Components.Toast;
using MUnique.OpenMU.Web.Shared.Services;

/// <summary>
/// Razor page which shows objects of the specified type in a grid.
/// </summary>
public partial class EditConfigGrid : ComponentBase, IAsyncDisposable
{
    private const string SearchKey = "search";

    private readonly PaginationState _pagination = new() { ItemsPerPage = 20 };

    private readonly Debouncer _searchDebouncer = new(300);

    private Task? _loadTask;
    private CancellationTokenSource? _disposeCts;

    private List<ViewModel>? _viewModels;

    private string? _previousSearchQuery;
    private ItemDefinitionFilter _itemFilter = ItemDefinitionFilter.None;
    private IReadOnlyList<CharacterClass> _characterClasses = [];
    private IReadOnlyList<byte> _itemGroups = [];

    /// <summary>
    /// Gets or sets the <see cref="Type.FullName"/> of the object which should be edited.
    /// </summary>
    [Parameter]
    public string TypeString { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text of the search by name.
    /// </summary>
    /// <remarks>
    /// The search and the filters are part of the address, so that they are still selected when the user returns from editing an entry.
    /// </remarks>
    [SupplyParameterFromQuery(Name = SearchKey)]
    public string? SearchQuery { get; set; }

    /// <summary>
    /// Gets or sets the text of <see cref="ItemDefinitionFilter.ClassNumber"/>. Only applies to item definitions.
    /// </summary>
    [SupplyParameterFromQuery(Name = ItemDefinitionFilter.ClassKey)]
    public string? ClassQuery { get; set; }

    /// <summary>
    /// Gets or sets the text of <see cref="ItemDefinitionFilter.IsExclusive"/>. Only applies to item definitions.
    /// </summary>
    [SupplyParameterFromQuery(Name = ItemDefinitionFilter.ExclusiveKey)]
    public string? ExclusiveQuery { get; set; }

    /// <summary>
    /// Gets or sets the text of <see cref="ItemDefinitionFilter.Group"/>. Only applies to item definitions.
    /// </summary>
    [SupplyParameterFromQuery(Name = ItemDefinitionFilter.GroupKey)]
    public string? GroupQuery { get; set; }

    /// <summary>
    /// Gets or sets the text of <see cref="ItemDefinitionFilter.IsActive"/>. Only applies to item definitions.
    /// </summary>
    [SupplyParameterFromQuery(Name = ItemDefinitionFilter.ActiveKey)]
    public string? ActiveQuery { get; set; }

    /// <summary>
    /// Gets or sets the text of <see cref="ItemDefinitionFilter.DropsFromMonsters"/>. Only applies to item definitions.
    /// </summary>
    [SupplyParameterFromQuery(Name = ItemDefinitionFilter.DropsKey)]
    public string? DropsQuery { get; set; }

    /// <summary>
    /// Gets or sets the text of <see cref="ItemDefinitionFilter.MinimumDropLevel"/>. Only applies to item definitions.
    /// </summary>
    [SupplyParameterFromQuery(Name = ItemDefinitionFilter.MinimumDropLevelKey)]
    public string? MinimumDropLevelQuery { get; set; }

    /// <summary>
    /// Gets or sets the text of <see cref="ItemDefinitionFilter.MaximumDropLevel"/>. Only applies to item definitions.
    /// </summary>
    [SupplyParameterFromQuery(Name = ItemDefinitionFilter.MaximumDropLevelKey)]
    public string? MaximumDropLevelQuery { get; set; }

    /// <summary>
    /// Gets or sets the text of <see cref="ItemDefinitionFilter.Feature"/>. Only applies to item definitions.
    /// </summary>
    [SupplyParameterFromQuery(Name = ItemDefinitionFilter.FeatureKey)]
    public string? FeatureQuery { get; set; }

    /// <summary>
    /// Gets or sets the text of <see cref="ItemDefinitionFilter.Restriction"/>. Only applies to item definitions.
    /// </summary>
    [SupplyParameterFromQuery(Name = ItemDefinitionFilter.RestrictionKey)]
    public string? RestrictionQuery { get; set; }

    /// <summary>
    /// Gets or sets the guard which checks the permission of the current user before saving.
    /// </summary>
    [Inject]
    public AdminPolicyGuard PolicyGuard { get; set; } = null!;

    /// <summary>
    /// Gets or sets the data source.
    /// </summary>
    [Inject]
    public IDataSource<GameConfiguration> DataSource { get; set; } = null!;

    /// <summary>
    /// Gets or sets the navigation manager.
    /// </summary>
    [Inject]
    public NavigationManager NavigationManager { get; set; } = null!;

    /// <summary>
    /// Gets or sets the persistence context provider which loads and saves the object.
    /// </summary>
    [Inject]
    public IPersistenceContextProvider PersistenceContextProvider { get; set; } = null!;

    /// <summary>
    /// Gets or sets the modal service.
    /// </summary>
    [Inject]
    public IModalService ModalService { get; set; } = null!;

    /// <summary>
    /// Gets or sets the creation panel service which hosts the "create new" form in a persistent side panel.
    /// </summary>
    [Inject]
    public CreationPanelService CreationPanelService { get; set; } = null!;

    /// <summary>
    /// Gets or sets the toast service.
    /// </summary>
    [Inject]
    public IToastService ToastService { get; set; } = null!;

    /// <summary>
    /// Gets or sets the logger.
    /// </summary>
    [Inject]
    public ILogger<EditConfigGrid> Logger { get; set; } = null!;

    /// <summary>
    /// Gets or sets the loading overlay service.
    /// </summary>
    [Inject]
    public LoadingOverlayService LoadingService { get; set; } = null!;

    /// <summary>
    /// Gets or sets the type.
    /// </summary>
    private Type? Type { get; set; }

    private IQueryable<ViewModel>? ViewModels
    {
        get
        {
            IEnumerable<ViewModel>? result = this._viewModels;
            if (!string.IsNullOrWhiteSpace(this.NameFilter))
            {
                result = result?.Where(vm => vm.Name.Contains(this.NameFilter.Trim(), StringComparison.InvariantCultureIgnoreCase));
            }

            if (this.IsItemGrid && this._itemFilter != ItemDefinitionFilter.None)
            {
                result = result is null ? null : this._itemFilter.Apply(result, vm => vm.Parent as ItemDefinition, this._characterClasses);
            }

            return result?.AsQueryable();
        }
    }

    private string NameFilter { get; set; } = string.Empty;

    private bool IsItemGrid => this.Type == typeof(ItemDefinition);

    /// <summary>
    /// Gets a value indicating whether at least one entry has a number which can be displayed and used for sorting.
    /// </summary>
    private bool HasNumbers => this._viewModels?.Any(viewModel => viewModel.Number is not null) ?? false;

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        this.CreationPanelService.ItemCreated -= this.OnItemCreatedAsync;
        this._searchDebouncer.Dispose();

        await (this._disposeCts?.CancelAsync() ?? Task.CompletedTask).ConfigureAwait(false);
        this._disposeCts?.Dispose();
        this._disposeCts = null;

        try
        {
            await (this._loadTask ?? Task.CompletedTask).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // we can ignore that ...
        }
        catch
        {
            // and we should not throw exceptions in the dispose method ...
        }
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        this.CreationPanelService.ItemCreated += this.OnItemCreatedAsync;
    }

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        var type = this.DetermineTypeByTypeString();
        var itemFilter = ItemDefinitionFilter.FromQuery(new Dictionary<string, string?>
        {
            [ItemDefinitionFilter.ClassKey] = this.ClassQuery,
            [ItemDefinitionFilter.ExclusiveKey] = this.ExclusiveQuery,
            [ItemDefinitionFilter.GroupKey] = this.GroupQuery,
            [ItemDefinitionFilter.ActiveKey] = this.ActiveQuery,
            [ItemDefinitionFilter.DropsKey] = this.DropsQuery,
            [ItemDefinitionFilter.MinimumDropLevelKey] = this.MinimumDropLevelQuery,
            [ItemDefinitionFilter.MaximumDropLevelKey] = this.MaximumDropLevelQuery,
            [ItemDefinitionFilter.FeatureKey] = this.FeatureQuery,
            [ItemDefinitionFilter.RestrictionKey] = this.RestrictionQuery,
        });
        var isSearchChanged = this.SearchQuery != this._previousSearchQuery;
        var isOnlyQueryChanged = type is not null && type == this.Type && (isSearchChanged || itemFilter != this._itemFilter);
        this._previousSearchQuery = this.SearchQuery;
        this._itemFilter = itemFilter;
        if (isOnlyQueryChanged)
        {
            // The search text is usually already set, because the address just follows the input. It must not be overwritten,
            // because the user may have typed more in the meantime. Only a link without a search, e.g. of the menu, clears it.
            if (isSearchChanged && this.SearchQuery is null)
            {
                this.NameFilter = string.Empty;
            }

            await this._pagination.SetCurrentPageIndexAsync(0).ConfigureAwait(true);
            return;
        }

        this._searchDebouncer.Cancel();
        this.NameFilter = this.SearchQuery ?? string.Empty;
        this.Type = type;
        var cts = new CancellationTokenSource();
        this._disposeCts = cts;
        this._loadTask = Task.Run(() => this.LoadDataAsync(cts.Token), cts.Token);
        await base.OnParametersSetAsync().ConfigureAwait(true);
    }

    private async Task LoadDataAsync(CancellationToken cancellationToken)
    {
        using var loading = this.LoadingService.ShowLoadingIndicator();
        cancellationToken.ThrowIfCancellationRequested();
        if (this.Type is null)
        {
            throw new InvalidOperationException($"Only types of namespace {nameof(MUnique)} can be edited on this page.");
        }

        IEnumerable data;
        var gameConfiguration = await this.DataSource.GetOwnerAsync(default, cancellationToken).ConfigureAwait(true);
        if (this.DataSource.IsSupporting(this.Type))
        {
            cancellationToken.ThrowIfCancellationRequested();
            data = this.DataSource.GetAll(this.Type!);
        }
        else
        {
            using var context = this.PersistenceContextProvider.CreateNewTypedContext(this.Type, true, gameConfiguration);
            data = await context.GetAsync(this.Type, cancellationToken).ConfigureAwait(false);
        }

        // Objects with a number, like monsters, are ordered by it; the name is only the fallback
        // for objects without a number, and for entries which share the same number.
        this._viewModels = data.OfType<object>()
            .Select(o => new ViewModel(o))
            .OrderBy(o => o.Number is null)
            .ThenBy(o => o.Number)
            .ThenBy(o => o.Name)
            .ToList();
        this._characterClasses = gameConfiguration.CharacterClasses.ToList();
        this._itemGroups = this._viewModels.Select(vm => vm.Parent).OfType<ItemDefinition>().Select(item => item.Group).Distinct().Order().ToList();

        await this.InvokeAsync(async () =>
        {
            await this._pagination.SetCurrentPageIndexAsync(0).ConfigureAwait(true);
            this.StateHasChanged();
        }).ConfigureAwait(false);
    }

    private Type? DetermineTypeByTypeString()
    {
        return AppDomain.CurrentDomain.GetAssemblies().Where(assembly => assembly.FullName?.StartsWith(nameof(MUnique)) ?? false)
            .Select(assembly => assembly.GetType(this.TypeString)).FirstOrDefault(t => t != null);
    }

    private void OnItemFilterChanged(ItemDefinitionFilter filter)
    {
        this._searchDebouncer.Cancel();
        this.UpdateAddress(filter);
    }

    private void OnNameFilterChanged(string nameFilter)
    {
        this.NameFilter = nameFilter;
        _ = this._searchDebouncer.DebounceAsync(() => this.InvokeAsync(() => this.UpdateAddress(this._itemFilter)));
    }

    private void UpdateAddress(ItemDefinitionFilter filter)
    {
        var query = filter.ToQuery().ToDictionary(entry => entry.Key, entry => (object?)entry.Value);
        query[SearchKey] = string.IsNullOrWhiteSpace(this.NameFilter) ? null : this.NameFilter.Trim();
        var uri = this.NavigationManager.GetUriWithQueryParameters(query);
        if (uri != this.NavigationManager.Uri)
        {
            this.NavigationManager.NavigateTo(uri, replace: true);
        }
    }

    private async Task OnDeleteButtonClickAsync(ViewModel viewModel)
    {
        if (!await this.PolicyGuard.IsAuthorizedAsync(AdminPolicies.Administrator).ConfigureAwait(true))
        {
            this.ToastService.ShowError(Resources.ChangeNotPermitted);
            return;
        }

        try
        {
            var dialogResult = await this.ModalService.ShowQuestionAsync(Resources.ConfirmDelete, string.Format(Resources.ConfirmDeleteEntry, viewModel.Name)).ConfigureAwait(true);
            if (!dialogResult)
            {
                return;
            }

            var cancellationToken = this._disposeCts?.Token ?? default;
            var gameConfiguration = await this.DataSource.GetOwnerAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            using var deleteContext = this.PersistenceContextProvider.CreateNewTypedContext(this.Type!, false, gameConfiguration);
            var toDelete = await deleteContext.GetByIdAsync(viewModel.Id, this.Type!, cancellationToken).ConfigureAwait(false);
            if (toDelete is null)
            {
                this.ToastService.ShowError(string.Format(Resources.CouldNotFindToDelete, viewModel.Name));
                return;
            }

            await deleteContext.DeleteAsync(toDelete).ConfigureAwait(false);
            await deleteContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await this.DataSource.ForceDiscardChangesAsync().ConfigureAwait(false);
            this.ToastService.ShowSuccess(string.Format(Resources.DeletedSuccessfully, viewModel.Name));
            this._viewModels = null;
            this._loadTask = Task.Run(() => this.LoadDataAsync(cancellationToken), cancellationToken);
        }
        catch (Exception ex)
        {
            this.Logger.LogError(ex, "Couldn't delete {viewModelName}, probably because it's referenced by another object.", viewModel.Name);
            this.ToastService.ShowError(Resources.DeleteFailedReferenced);
        }
    }

    private async Task OnCreateButtonClickAsync()
    {
        if (!await this.PolicyGuard.IsAuthorizedAsync(AdminPolicies.Administrator).ConfigureAwait(true))
        {
            this.ToastService.ShowError(Resources.ChangeNotPermitted);
            return;
        }

        var cancellationToken = this._disposeCts?.Token ?? default;
        var gameConfiguration = await this.DataSource.GetOwnerAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var creationContext = this.PersistenceContextProvider.CreateNewTypedContext(this.Type!, true, gameConfiguration);
        try
        {
            var newObject = creationContext.CreateNew(this.Type!);

            var session = new CreationSession
            {
                Title = string.Format(Resources.CreateEntry, this.Type!.GetTypeCaption()),
                Item = newObject,
                ItemType = this.Type!,
                Context = creationContext,
                OwnsContext = true,
                SaveAsync = async () =>
                {
                    await creationContext.SaveChangesAsync().ConfigureAwait(false);
                    await this.DataSource.ForceDiscardChangesAsync().ConfigureAwait(false);
                    this.ToastService.ShowSuccess(Resources.CreatedSuccessfully);
                },
            };

            var started = await this.CreationPanelService.BeginAsync(session).ConfigureAwait(false);
            if (!started)
            {
                creationContext.Dispose();
            }
        }
        catch
        {
            creationContext.Dispose();
            throw;
        }
    }

    private Task OnItemCreatedAsync(Type createdType)
    {
        if (createdType != this.Type)
        {
            return Task.CompletedTask;
        }

        return this.InvokeAsync(() =>
        {
            var cancellationToken = this._disposeCts?.Token ?? default;
            this._viewModels = null;
            this.StateHasChanged();
            this._loadTask = Task.Run(() => this.LoadDataAsync(cancellationToken), cancellationToken);
        });
    }

    private async Task OnDuplicateButtonClickAsync(ViewModel viewModel)
    {
        if (!await this.PolicyGuard.IsAuthorizedAsync(AdminPolicies.Administrator).ConfigureAwait(true))
        {
            this.ToastService.ShowError(Resources.ChangeNotPermitted);
            return;
        }

        if (!ConfigurationObjectDuplicator.IsSupported(this.Type!))
        {
            this.ToastService.ShowError(string.Format(Resources.TypeDoesNotSupportCloning, this.Type!.GetTypeCaption()));
            return;
        }

        try
        {
            var cancellationToken = this._disposeCts?.Token ?? default;
            var gameConfiguration = await this.DataSource.GetOwnerAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            var context = this.PersistenceContextProvider.CreateNewTypedContext(this.Type!, true, gameConfiguration);
            try
            {
                var newObject = await ConfigurationObjectDuplicator.DuplicateAsync(viewModel.Id, this.Type!, this.PersistenceContextProvider, context, cancellationToken).ConfigureAwait(false);
                if (newObject is null)
                {
                    this.ToastService.ShowError(string.Format(Resources.CouldNotFindToDuplicate, viewModel.Name));
                    context.Dispose();
                    return;
                }

                var duplicatedName = viewModel.Name;
                var session = new CreationSession
                {
                    Title = string.Format(Resources.DuplicateEntry, duplicatedName),
                    Item = newObject,
                    ItemType = this.Type!,
                    Context = context,
                    OwnsContext = true,
                    SaveAsync = async () =>
                    {
                        await context.SaveChangesAsync().ConfigureAwait(false);
                        await this.DataSource.ForceDiscardChangesAsync().ConfigureAwait(false);
                        this.ToastService.ShowSuccess(string.Format(Resources.DuplicatedSuccessfully, duplicatedName));
                    },
                };

                var started = await this.CreationPanelService.BeginAsync(session).ConfigureAwait(false);
                if (!started)
                {
                    context.Dispose();
                }
            }
            catch
            {
                context.Dispose();
                throw;
            }
        }
        catch (Exception ex)
        {
            this.Logger.LogError(ex, "Error duplicating {viewModelName}.", viewModel.Name);
            this.ToastService.ShowError(string.Format(Resources.ErrorDuplicating, viewModel.Name, ex.Message));
        }
    }

    /// <summary>
    /// The view model for the grid.
    /// We use this instead of the objects, because it makes the code simpler.
    /// Creating generic components is a bit complicated when you don't
    /// have the type as generic type parameter.
    /// </summary>
    public class ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ViewModel"/> class.
        /// </summary>
        /// <param name="parent">The parent.</param>
        public ViewModel(object parent)
        {
            this.Parent = parent;
            this.Id = parent.GetId();
            this.Number = parent.GetNumber();
            this.Name = parent.GetName();
        }

        /// <summary>
        /// Gets the parent object, which is displayed.
        /// </summary>
        [Browsable(false)]
        public object Parent { get; }

        /// <summary>
        /// Gets or sets the identifier of the object.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the number of the object, e.g. the number of a monster or an item, if it has one.
        /// </summary>
        public int? Number { get; set; }

        /// <summary>
        /// Gets or sets the name of the object.
        /// </summary>
        [System.ComponentModel.DataAnnotations.Display(Name = nameof(Resources.ConfigurationEntryName), ResourceType = typeof(Resources))]
        public string Name { get; set; }
    }
}