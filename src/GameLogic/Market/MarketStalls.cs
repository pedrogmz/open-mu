// <copyright file="MarketStalls.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

using MUnique.OpenMU.GameLogic.Bots;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.Offline;
using MUnique.OpenMU.GameLogic.Views.Market;
using MUnique.OpenMU.Pathfinding;
using Nito.AsyncEx;

/// <summary>
/// The stalls of the sellers on the market map of one game server: every character with items on the market has one.
/// </summary>
internal sealed class MarketStalls
{
    /// <summary>
    /// The number of the map Loren Market.
    /// </summary>
    internal const short MapNumber = 79;

    /// <summary>
    /// How far from the arrival point a place is looked for. The next range is used when the previous one is full, so that
    /// the stalls are together where the players arrive. The last one is the whole safezone.
    /// </summary>
    private static readonly int?[] SearchRanges = [10, BotMarketPlanner.StallSearchRange, null];

    private readonly IGameContext _gameContext;

    private readonly AsyncLock _lock = new();

    private readonly Dictionary<Guid, MarketStall> _stalls = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="MarketStalls"/> class.
    /// </summary>
    /// <param name="gameContext">The game context of the server.</param>
    public MarketStalls(IGameContext gameContext)
    {
        this._gameContext = gameContext;
    }

    /// <summary>
    /// Adds, updates and removes stalls, so that they fit to the listings. Without an open market, all are removed.
    /// </summary>
    /// <returns>The task.</returns>
    public async ValueTask UpdateAsync()
    {
        using var l = await this._lock.LockAsync().ConfigureAwait(false);
        var sellers = await this.GetSellersAsync().ConfigureAwait(false);
        foreach (var stall in this._stalls.Values.Where(stall => !sellers.ContainsKey(stall.CharacterId)).ToList())
        {
            this._stalls.Remove(stall.CharacterId);
            await stall.RemoveAsync().ConfigureAwait(false);
        }

        if (sellers.Count == 0 || await this._gameContext.GetMapAsync((ushort)MapNumber).ConfigureAwait(false) is not { } map)
        {
            return;
        }

        var characters = await this.LoadChangedSellersAsync(sellers).ConfigureAwait(false);
        foreach (var (characterId, seller) in sellers)
        {
            var character = characters.GetValueOrDefault(characterId);
            if (this._stalls.TryGetValue(characterId, out var stall))
            {
                await UpdateStallAsync(stall, seller, character).ConfigureAwait(false);
            }
            else if (character is not null)
            {
                await this.AddStallAsync(map, characterId, seller, character).ConfigureAwait(false);
            }
            else
            {
                // The character doesn't exist anymore.
            }
        }
    }

    private static async ValueTask UpdateStallAsync(MarketStall stall, Seller seller, Character? character)
    {
        if (character is null && stall.ItemCount == seller.ItemCount)
        {
            return;
        }

        if (character is not null)
        {
            stall.Update(character);
            stall.NewestListingAt = seller.NewestListingAt;
        }

        stall.ItemCount = seller.ItemCount;
        await stall.ForEachWorldObserverAsync<IShowMarketStallsPlugIn>(p => p.ShowMarketStallsAsync([stall], false), true).ConfigureAwait(false);
    }

    private static Point? FindPlace(GameMap map, ExitGate arrivalGate)
    {
        var arrival = new Point((byte)((arrivalGate.X1 + arrivalGate.X2) / 2), (byte)((arrivalGate.Y1 + arrivalGate.Y2) / 2));
        var takenPlaces = GetTakenPlaces(map).Concat(GetArea(arrivalGate)).ToList();
        return SearchRanges
            .Select(range => BotMarketPlanner.FindStall(map.Terrain, arrival, takenPlaces, Rand.NextInt, range))
            .FirstOrDefault(place => place is not null);
    }

    /// <summary>
    /// Gets the places where players arrive. They stay free of stalls.
    /// </summary>
    private static IEnumerable<Point> GetArea(ExitGate gate)
    {
        for (int x = gate.X1; x <= gate.X2; x++)
        {
            for (int y = gate.Y1; y <= gate.Y2; y++)
            {
                yield return new Point((byte)x, (byte)y);
            }
        }
    }

    private static IEnumerable<Point> GetTakenPlaces(GameMap map)
    {
        foreach (var locateable in map.GetObjects<ILocateable>())
        {
            if (locateable is MarketStall or NonPlayerCharacter)
            {
                yield return locateable.Position;
            }
            else if (locateable is OfflinePlayer { MarketShift: { } shift })
            {
                yield return shift.Stall;
            }
            else
            {
                // Everyone else moves on.
            }
        }
    }

    /// <summary>
    /// Gets the sellers which get a stall. If there are too many, the ones who listed an item most recently get it.
    /// </summary>
    private async ValueTask<IReadOnlyDictionary<Guid, Seller>> GetSellersAsync()
    {
        if (this._gameContext.FeaturePlugIns.GetPlugIn<MarketFeaturePlugIn>() is not { } market
            || MarketFeaturePlugIn.GetConfiguration(this._gameContext) is not { MaximumStalls: > 0 } configuration)
        {
            return new Dictionary<Guid, Seller>();
        }

        var listings = await market.Catalog.GetListingsAsync(this._gameContext).ConfigureAwait(false);
        return listings
            .GroupBy(listing => listing.CharacterId)
            .Select(group => (CharacterId: group.Key, Seller: new Seller(group.Count(), group.Max(listing => listing.CreatedAt))))
            .OrderByDescending(entry => entry.Seller.NewestListingAt)
            .Take(configuration.MaximumStalls)
            .ToDictionary(entry => entry.CharacterId, entry => entry.Seller);
    }

    /// <summary>
    /// Loads the sellers without a stall, and the ones who listed an item since they were loaded: the character was saved
    /// then, so the database has its current equipment.
    /// </summary>
    private async ValueTask<IReadOnlyDictionary<Guid, Character>> LoadChangedSellersAsync(IReadOnlyDictionary<Guid, Seller> sellers)
    {
        var ids = sellers
            .Where(entry => !this._stalls.TryGetValue(entry.Key, out var stall) || stall.NewestListingAt < entry.Value.NewestListingAt)
            .Select(entry => entry.Key)
            .ToList();
        if (ids.Count == 0)
        {
            return new Dictionary<Guid, Character>();
        }

        using var context = this._gameContext.PersistenceContextProvider.CreateNewPlayerContext(this._gameContext.Configuration);
        return await context.GetMarketSellersAsync(ids).ConfigureAwait(false);
    }

    private async ValueTask AddStallAsync(GameMap map, Guid characterId, Seller seller, Character character)
    {
        if (map.Definition.ExitGates.FirstOrDefault(gate => gate.IsSpawnGate) is not { } gate
            || FindPlace(map, gate) is not { } position)
        {
            // The map is full, so it's tried again with the next update.
            return;
        }

        var stall = new MarketStall(character, characterId, map, position)
        {
            ItemCount = seller.ItemCount,
            NewestListingAt = seller.NewestListingAt,
        };
        await map.AddAsync(stall).ConfigureAwait(false);
        this._stalls.Add(characterId, stall);
    }

    /// <summary>
    /// A character with items which can be bought.
    /// </summary>
    /// <param name="ItemCount">The number of items.</param>
    /// <param name="NewestListingAt">The time at which the newest item was listed.</param>
    private readonly record struct Seller(int ItemCount, DateTime NewestListingAt);
}
