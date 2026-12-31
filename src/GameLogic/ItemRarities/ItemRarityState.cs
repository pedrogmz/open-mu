// <copyright file="ItemRarityState.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

using System.Runtime.CompilerServices;
using System.Threading;
using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.GameLogic.Attributes;

/// <summary>
/// The rarities of the equipped items of a player, and what they have to remember during a fight.
/// </summary>
public sealed class ItemRarityState
{
    private static readonly int KindCount = ItemRarityCatalog.All.Max(definition => (int)definition.Kind) + 1;

    private static readonly float[] MaskSkins = [2, 7, 8, 9, 14, 41, 372, 373, 374, 477, 503, 548];

    private static readonly ItemIdentifier[] Mounts = [ItemConstants.Uniria, ItemConstants.Dinorant, ItemConstants.DarkHorse, ItemConstants.Fenrir];

    private readonly Player _player;
    private readonly Lock _syncRoot = new();
    private readonly long[] _readyAt = new long[KindCount];
    private readonly Dictionary<string, long> _bountyVictims = [];

    private ConditionalWeakTable<IAttackable, HitMark> _hitTargets = new();
    private float[]? _values;
    private PowerUpWrapper? _mask;
    private WeakReference<IAttackable>? _lastTarget;
    private int _consecutiveHits;
    private int _killStreak;
    private long _hardenedUntil;
    private long _immuneUntil;

    /// <summary>
    /// Initializes a new instance of the <see cref="ItemRarityState"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public ItemRarityState(Player player)
    {
        this._player = player;
    }

    /// <summary>
    /// Gets a value indicating whether any rarity is worn.
    /// </summary>
    public bool HasAny => this._values is not null;

    /// <summary>
    /// Gets a value indicating whether every worn weapon and armor is excellent.
    /// </summary>
    public bool IsFullyExcellent { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a complete ancient set is worn.
    /// </summary>
    public bool HasCompleteAncientSet { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the player rides a mount.
    /// </summary>
    public bool IsRiding { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the player takes less damage for a short time.
    /// </summary>
    public bool IsHardened => Environment.TickCount64 < Volatile.Read(ref this._hardenedUntil);

    /// <summary>
    /// Gets a value indicating whether the player takes no damage for a short time.
    /// </summary>
    public bool IsImmune => Environment.TickCount64 < Volatile.Read(ref this._immuneUntil);

    /// <summary>
    /// Gets the number of kills since the player was hit the last time.
    /// </summary>
    public int KillStreak => Volatile.Read(ref this._killStreak);

    /// <summary>
    /// Gets or sets the identification of the last killer of the player.
    /// </summary>
    public string? LastKiller { get; set; }

    private ItemRarityConfiguration Configuration => ItemRarityFeaturePlugIn.GetConfiguration(this._player.GameContext);

    /// <summary>
    /// Gets the summed up value of a rarity of all worn items.
    /// </summary>
    /// <param name="kind">The kind of the rarity.</param>
    /// <returns>The value, or 0 when no worn item has it.</returns>
    public float this[ItemRarityKind kind] => this._values?[(int)kind] ?? 0;

    /// <summary>
    /// Forgets everything, because another character is played.
    /// </summary>
    public void Reset()
    {
        lock (this._syncRoot)
        {
            Array.Clear(this._readyAt);
            this._bountyVictims.Clear();
            this._hitTargets = new();
            this._lastTarget = null;
            this._consecutiveHits = 0;
            this._killStreak = 0;
            this._hardenedUntil = 0;
            this._immuneUntil = 0;
            this.LastKiller = null;
            this._mask?.Dispose();
            this._mask = null;
        }
    }

    /// <summary>
    /// Updates the rarities after the equipment changed.
    /// </summary>
    /// <param name="equippedItems">The equipped items.</param>
    public void Update(IEnumerable<Item> equippedItems)
    {
        var now = DateTime.UtcNow;
        var items = equippedItems.Where(item => item.Definition is not null && item.HasEffect(now)).ToList();
        float[]? values = null;
        float? maskSkin = null;
        foreach (var item in items)
        {
            foreach (var link in item.GetRarities())
            {
                if (link.GetRarityDefinition() is not { } definition)
                {
                    continue;
                }

                values ??= new float[KindCount];
                values[(int)definition.Kind] += definition.GetValue(link.Level);
                if (definition.Kind == ItemRarityKind.Mask)
                {
                    maskSkin ??= MaskSkins[Math.Max(0, link.Level - 1) % MaskSkins.Length];
                }
            }
        }

        this._values = values;
        var combatItems = items.Where(item => item.ItemSlot <= InventoryConstants.BootsSlot && !item.Definition!.IsAmmunition && !item.IsTrainablePet()).ToList();
        this.IsFullyExcellent = combatItems.Any(item => item.ItemSlot <= InventoryConstants.RightHandSlot)
                                && combatItems.Count(item => item.ItemSlot >= InventoryConstants.HelmSlot) >= 4
                                && combatItems.All(item => item.IsExcellent());
        this.HasCompleteAncientSet = items
            .SelectMany(item => item.ItemSetGroups.Where(set => set.AncientSetDiscriminator != 0).Select(set => (Group: set.ItemSetGroup, item.Definition)))
            .GroupBy(set => set.Group)
            .Any(sets => sets.Key is { Items.Count: > 0 } group && sets.Select(set => set.Definition).Distinct().Count() >= group.Items.Count);
        this.IsRiding = items.Any(item => item.ItemSlot == InventoryConstants.PetSlot && Mounts.Contains(new ItemIdentifier(item.Definition!.Number, item.Definition.Group)));
        this.UpdateMask(items.Any(item => item.IsTransformationRing()) ? null : maskSkin);
    }

    /// <summary>
    /// Determines whether an equipped item grants the skill by its rarity, so that its requirements don't matter.
    /// </summary>
    /// <param name="skillNumber">The number of the skill.</param>
    /// <returns><see langword="true"/> when it's granted.</returns>
    public bool GrantsSkill(short skillNumber) => this.HasAny && ItemRarityPowerUps.GetGrantingRarity(skillNumber) is { } kind && this[kind] > 0;

    /// <summary>
    /// Tries to trigger a rarity. When it triggers, it can't trigger again until its cooldown is over.
    /// </summary>
    /// <param name="kind">The kind of the rarity.</param>
    /// <param name="againstPlayer">If set to <see langword="true"/>, the opponent is a player.</param>
    /// <returns><see langword="true"/> when the rarity triggers.</returns>
    public bool TryTrigger(ItemRarityKind kind, bool againstPlayer)
    {
        if (this[kind] <= 0)
        {
            return false;
        }

        var configuration = this.Configuration;
        return this.TryTrigger(kind, againstPlayer ? configuration.PlayerCooldown : configuration.MonsterCooldown);
    }

    /// <summary>
    /// Tries to trigger a rarity. When it triggers, it can't trigger again until its cooldown is over.
    /// </summary>
    /// <param name="kind">The kind of the rarity.</param>
    /// <param name="cooldown">The cooldown.</param>
    /// <returns><see langword="true"/> when the rarity triggers.</returns>
    public bool TryTrigger(ItemRarityKind kind, TimeSpan cooldown)
        => this.IsReady(kind) && this.Roll(kind) && this.TryStartCooldown(kind, cooldown);

    /// <summary>
    /// Rolls the chance of a rarity.
    /// </summary>
    /// <param name="kind">The kind of the rarity, whose value is a chance in percent.</param>
    /// <returns><see langword="true"/> when the player was lucky.</returns>
    public bool Roll(ItemRarityKind kind)
    {
        var chance = Math.Min(this[kind], this.Configuration.MaximumChancePercentage);
        return chance > 0 && Rand.NextRandomBool(chance / 100.0);
    }

    /// <summary>
    /// Starts the cooldown of a rarity, if it isn't running.
    /// </summary>
    /// <param name="kind">The kind of the rarity.</param>
    /// <param name="cooldown">The cooldown.</param>
    /// <returns><see langword="true"/> when the cooldown was started; <see langword="false"/> when it was running already.</returns>
    public bool TryStartCooldown(ItemRarityKind kind, TimeSpan cooldown)
    {
        lock (this._syncRoot)
        {
            var now = Environment.TickCount64;
            if (now < this._readyAt[(int)kind])
            {
                return false;
            }

            this._readyAt[(int)kind] = now + (long)cooldown.TotalMilliseconds;
            return true;
        }
    }

    /// <summary>
    /// Makes the player take less damage for a time.
    /// </summary>
    /// <param name="duration">The duration.</param>
    public void Harden(TimeSpan duration) => Volatile.Write(ref this._hardenedUntil, Environment.TickCount64 + (long)duration.TotalMilliseconds);

    /// <summary>
    /// Makes the player take no damage for a time.
    /// </summary>
    /// <param name="duration">The duration.</param>
    public void MakeImmune(TimeSpan duration) => Volatile.Write(ref this._immuneUntil, Environment.TickCount64 + (long)duration.TotalMilliseconds);

    /// <summary>
    /// Determines whether the player didn't hit the target yet in its current life.
    /// </summary>
    /// <param name="target">The target.</param>
    /// <returns><see langword="true"/> when the next hit is the first one.</returns>
    public bool IsFirstHit(IAttackable target) => !this._hitTargets.TryGetValue(target, out var mark) || !Equals(mark.PreviousDeath, target.LastDeath);

    /// <summary>
    /// Gets the number of the consecutive hits on the target.
    /// </summary>
    /// <param name="target">The target.</param>
    /// <returns>The number of hits.</returns>
    public int GetConsecutiveHits(IAttackable target)
    {
        lock (this._syncRoot)
        {
            return this._lastTarget?.TryGetTarget(out var last) is true && last == target ? this._consecutiveHits : 0;
        }
    }

    /// <summary>
    /// Registers a hit on a target.
    /// </summary>
    /// <param name="target">The target.</param>
    public void RegisterHit(IAttackable target)
    {
        this._hitTargets.AddOrUpdate(target, new HitMark(target.LastDeath));
        lock (this._syncRoot)
        {
            if (this._lastTarget?.TryGetTarget(out var last) is true && last == target)
            {
                this._consecutiveHits++;
            }
            else
            {
                this._lastTarget = new WeakReference<IAttackable>(target);
                this._consecutiveHits = 1;
            }
        }
    }

    /// <summary>
    /// Registers that the player killed the target.
    /// </summary>
    /// <param name="target">The target.</param>
    public void RegisterKill(IAttackable target)
    {
        Interlocked.Increment(ref this._killStreak);
        this._hitTargets.Remove(target);
        lock (this._syncRoot)
        {
            this._lastTarget = null;
            this._consecutiveHits = 0;
        }
    }

    /// <summary>
    /// Ends the streak of kills, because the player was hit.
    /// </summary>
    public void EndKillStreak() => Volatile.Write(ref this._killStreak, 0);

    /// <summary>
    /// Tries to use a victim for a bounty.
    /// </summary>
    /// <param name="victimName">The name of the victim.</param>
    /// <returns><see langword="true"/> when the victim didn't give a bounty recently.</returns>
    public bool TryUseBountyVictim(string victimName)
    {
        var cooldown = (long)this.Configuration.BountyVictimCooldown.TotalMilliseconds;
        lock (this._syncRoot)
        {
            var now = Environment.TickCount64;
            if (this._bountyVictims.TryGetValue(victimName, out var readyAt) && now < readyAt)
            {
                return false;
            }

            this._bountyVictims[victimName] = now + cooldown;
            return true;
        }
    }

    private bool IsReady(ItemRarityKind kind) => Environment.TickCount64 >= Volatile.Read(ref this._readyAt[(int)kind]);

    private void UpdateMask(float? skin)
    {
        if (this._mask?.Value == skin)
        {
            return;
        }

        this._mask?.Dispose();
        this._mask = skin is { } value && this._player.Attributes is { } attributes
            ? new PowerUpWrapper(new SimpleElement(value, AggregateType.AddRaw), Stats.TransformationSkin, attributes)
            : null;
    }

    /// <summary>
    /// Remembers in which life a target was hit. Monsters respawn as the same object.
    /// </summary>
    /// <param name="PreviousDeath">The last death of the target before the hit.</param>
    private sealed record HitMark(DeathInformation? PreviousDeath);
}
