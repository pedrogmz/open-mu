// <copyright file="MarketStall.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

using MUnique.OpenMU.Pathfinding;
using Nito.AsyncEx;

/// <summary>
/// The image of a character on the market map, which shows that it has items on the market. The seller may be offline.
/// </summary>
/// <remarks>
/// It's no <see cref="Player"/>: it has no inventory, and it can't be attacked, traded with or invited.
/// </remarks>
public sealed class MarketStall : ILocateable, IObservable, IHasBucketInformation, ISupportIdUpdate
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarketStall"/> class.
    /// </summary>
    /// <param name="character">The character of the seller.</param>
    /// <param name="characterId">The identifier of the character.</param>
    /// <param name="map">The map of the stall.</param>
    /// <param name="position">The position of the stall.</param>
    internal MarketStall(Character character, Guid characterId, GameMap map, Point position)
    {
        this.CharacterId = characterId;
        this.CurrentMap = map;
        this.Position = position;
        this.SellerName = character.Name;
        this.Appearance = new MarketStallAppearance(character);
    }

    /// <summary>
    /// Gets the identifier of the character which sells the items.
    /// </summary>
    public Guid CharacterId { get; }

    /// <summary>
    /// Gets the name of the seller.
    /// </summary>
    public string SellerName { get; private set; }

    /// <summary>
    /// Gets the appearance of the seller.
    /// </summary>
    public IAppearanceData Appearance { get; private set; }

    /// <summary>
    /// Gets the direction in which the seller looks.
    /// </summary>
    public Direction Rotation => Direction.South;

    /// <summary>
    /// Gets the number of items which can be bought.
    /// </summary>
    public int ItemCount { get; internal set; }

    /// <inheritdoc cref="ISupportIdUpdate.Id" />
    public ushort Id { get; set; }

    /// <inheritdoc />
    public GameMap? CurrentMap { get; private set; }

    /// <inheritdoc />
    public Point Position { get; set; }

    /// <inheritdoc />
    public Bucket<ILocateable>? NewBucket { get; set; }

    /// <inheritdoc />
    public Bucket<ILocateable>? OldBucket { get; set; }

    /// <inheritdoc />
    public ISet<IWorldObserver> Observers { get; } = new HashSet<IWorldObserver>();

    /// <inheritdoc />
    public AsyncReaderWriterLock ObserverLock { get; } = new();

    /// <summary>
    /// Gets or sets the time at which the newest item was listed. The seller is loaded again when it changes.
    /// </summary>
    internal DateTime NewestListingAt { get; set; }

    /// <inheritdoc />
    public async ValueTask AddObserverAsync(IWorldObserver observer)
    {
        using var writerLock = await this.ObserverLock.WriterLockAsync().ConfigureAwait(false);
        this.Observers.Add(observer);
    }

    /// <inheritdoc />
    public async ValueTask RemoveObserverAsync(IWorldObserver observer)
    {
        using var writerLock = await this.ObserverLock.WriterLockAsync().ConfigureAwait(false);
        this.Observers.Remove(observer);
    }

    /// <inheritdoc />
    public override string ToString() => $"Market stall of {this.SellerName}";

    /// <summary>
    /// Takes over the current name and equipment of the seller.
    /// </summary>
    /// <param name="character">The character of the seller.</param>
    internal void Update(Character character)
    {
        this.SellerName = character.Name;
        this.Appearance = new MarketStallAppearance(character);
    }

    /// <summary>
    /// Removes the stall from its map, so that nobody can buy there anymore.
    /// </summary>
    /// <returns>The task.</returns>
    internal async ValueTask RemoveAsync()
    {
        if (this.CurrentMap is { } map)
        {
            this.CurrentMap = null;
            await map.RemoveAsync(this).ConfigureAwait(false);
        }
    }
}
