// <copyright file="MarketCatalog.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

using Nito.AsyncEx;

/// <summary>
/// The listings which can be bought, kept in the memory, so that the searches of many players don't load the database.
/// </summary>
/// <remarks>
/// It may be outdated for some seconds. That's no risk, because every action on the market checks the listing in the database.
/// A listing never changes its item or its price, so just the new ones are loaded with their items.
/// </remarks>
internal sealed class MarketCatalog
{
    private static readonly TimeSpan MaximumAge = TimeSpan.FromSeconds(3);

    private readonly AsyncLock _refreshLock = new();

    private Dictionary<Guid, MarketListing> _listings = new();
    private DateTime _refreshedAt;

    /// <summary>
    /// Gets the listings which can be bought. They must not be modified.
    /// </summary>
    /// <param name="gameContext">The game context.</param>
    /// <returns>The listings.</returns>
    public async ValueTask<IReadOnlyCollection<MarketListing>> GetListingsAsync(IGameContext gameContext)
    {
        using var l = await this._refreshLock.LockAsync().ConfigureAwait(false);
        var now = DateTime.UtcNow;
        if (now - this._refreshedAt > MaximumAge)
        {
            await this.RefreshAsync(gameContext, now).ConfigureAwait(false);
            this._refreshedAt = now;
        }

        return this._listings.Values;
    }

    /// <summary>
    /// Lets the next search see the changes of an action.
    /// </summary>
    /// <returns>The task.</returns>
    public async ValueTask InvalidateAsync()
    {
        using var l = await this._refreshLock.LockAsync().ConfigureAwait(false);
        this._refreshedAt = default;
    }

    private async ValueTask RefreshAsync(IGameContext gameContext, DateTime now)
    {
        using var context = gameContext.PersistenceContextProvider.CreateNewPlayerContext(gameContext.Configuration);
        var expirations = await context.GetMarketListingExpirationsAsync(now).ConfigureAwait(false);
        var newIds = expirations.Keys.Where(id => !this._listings.ContainsKey(id)).ToList();

        // A new dictionary, because a search may still enumerate the previous one.
        var listings = this._listings.Values.Where(listing => expirations.ContainsKey(listing.Id)).ToDictionary(listing => listing.Id);
        if (newIds.Count > 0)
        {
            foreach (var listing in await context.GetMarketListingsAsync(newIds).ConfigureAwait(false))
            {
                listings[listing.Id] = listing;
            }
        }

        foreach (var listing in listings.Values)
        {
            // The expiration is postponed when the market was closed.
            listing.ExpiresAt = expirations[listing.Id];
        }

        this._listings = listings;
    }
}
