// <copyright file="MarketListingRepository.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.EntityFramework;

using System.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.Persistence.EntityFramework.Json;
using MUnique.OpenMU.Persistence.EntityFramework.Model;

/// <summary>
/// Repository for the listings of the market, which loads them with their items.
/// </summary>
/// <remarks>
/// The generic way doesn't work here: the repository of the items only knows the ones of the configuration, e.g. of
/// merchants, so a listing would look empty. The items of an account are loaded with a json query for the same reason.
/// </remarks>
internal class MarketListingRepository : GenericRepository<MarketListing>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarketListingRepository" /> class.
    /// </summary>
    /// <param name="repositoryProvider">The repository provider.</param>
    /// <param name="loggerFactory">The logger factory.</param>
    public MarketListingRepository(IContextAwareRepositoryProvider repositoryProvider, ILoggerFactory loggerFactory)
        : base(repositoryProvider, loggerFactory, null)
    {
    }

    /// <inheritdoc />
    public override async ValueTask<MarketListing?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        (this.RepositoryProvider as ICacheAwareRepositoryProvider)?.EnsureCachesForCurrentGameConfiguration();

        using var context = this.GetContext();
        if (context.Context.ChangeTracker.Entries<MarketListing>().FirstOrDefault(entry => entry.Entity.Id == id) is { } tracked)
        {
            return tracked.Entity;
        }

        await context.Context.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var objectLoader = new AccountJsonObjectLoader((this.RepositoryProvider as CacheAwareRepositoryProvider)?.ConfigurationReferences);
            var entry = await objectLoader.LoadObjectAsync<MarketListing>(id, context.Context, cancellationToken).ConfigureAwait(false);
            if (entry is not null)
            {
                context.Context.Attach(entry);
            }

            return entry;
        }
        finally
        {
            await context.Context.Database.CloseConnectionAsync().ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Loads objects of an account, e.g. listings with their items, without tracking them.
    /// </summary>
    /// <typeparam name="T">The type of the objects.</typeparam>
    /// <param name="ids">The identifiers of the objects.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The objects which exist.</returns>
    public async ValueTask<IReadOnlyList<T>> LoadUntrackedAsync<T>(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
        where T : class, IIdentifiable
    {
        cancellationToken.ThrowIfCancellationRequested();
        (this.RepositoryProvider as ICacheAwareRepositoryProvider)?.EnsureCachesForCurrentGameConfiguration();

        using var context = this.GetContext();
        await context.Context.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var objectLoader = new AccountJsonObjectLoader((this.RepositoryProvider as CacheAwareRepositoryProvider)?.ConfigurationReferences);
            return await objectLoader.LoadObjectsAsync<T>(ids, context.Context, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            await context.Context.Database.CloseConnectionAsync().ConfigureAwait(false);
        }
    }
}
