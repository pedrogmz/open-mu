// <copyright file="KingOfMuBattle.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.KingOfMu;

using System.Threading;

/// <summary>
/// The score of a running battle for the throne.
/// </summary>
/// <remarks>
/// The guild with the longest total holding time wins, not the last one on the throne,
/// so that a last-second capture doesn't decide the battle.
/// </remarks>
public sealed class KingOfMuBattle
{
    private readonly Lock _lock = new();

    private readonly List<KingOfMuGuildScore> _guilds = [];

    private readonly List<KingOfMuKingScore> _kings = [];

    private readonly Dictionary<(uint GuildId, Guid CharacterId), TimeSpan> _participation = [];

    private KingOfMuReign? _reign;

    private DateTime _lastParticipationUpdateUtc;

    private bool _isFinished;

    /// <summary>
    /// Initializes a new instance of the <see cref="KingOfMuBattle"/> class.
    /// </summary>
    /// <param name="startedAtUtc">The time at which the battle started.</param>
    /// <param name="endsAtUtc">The time at which the battle ends. The throne can't be held longer than that.</param>
    public KingOfMuBattle(DateTime startedAtUtc, DateTime endsAtUtc)
    {
        this._lastParticipationUpdateUtc = startedAtUtc;
        this.EndsAtUtc = endsAtUtc;
    }

    /// <summary>
    /// Gets the time at which the battle ends.
    /// </summary>
    public DateTime EndsAtUtc { get; }

    /// <summary>
    /// Gets the current reign, or <see langword="null"/>, if the throne is free.
    /// </summary>
    public KingOfMuReign? CurrentReign
    {
        get
        {
            lock (this._lock)
            {
                return this._reign;
            }
        }
    }

    /// <summary>
    /// Starts a reign, if the throne is free and the battle isn't over.
    /// </summary>
    /// <param name="reign">The new reign.</param>
    /// <returns><c>true</c>, if the throne was taken; otherwise, <c>false</c>.</returns>
    public bool TryStartReign(KingOfMuReign reign)
    {
        lock (this._lock)
        {
            if (this._isFinished || this._reign is not null || reign.StartedAtUtc >= this.EndsAtUtc)
            {
                return false;
            }

            this._reign = reign;
            return true;
        }
    }

    /// <summary>
    /// Ends the reign and adds its time to the scores, if it's still the current one.
    /// </summary>
    /// <param name="reign">The reign which ends.</param>
    /// <param name="utcNow">The current time.</param>
    /// <returns><c>true</c>, if the reign ended by this call; otherwise, <c>false</c>.</returns>
    public bool TryEndReign(KingOfMuReign reign, DateTime utcNow)
    {
        lock (this._lock)
        {
            if (!ReferenceEquals(this._reign, reign))
            {
                return false;
            }

            this.EndCurrentReign(utcNow);
            return true;
        }
    }

    /// <summary>
    /// Finishes the battle, which ends the current reign, too.
    /// </summary>
    /// <param name="utcNow">The current time.</param>
    /// <returns><c>true</c>, if the battle finished by this call; <c>false</c>, if it was finished before, so that nobody is rewarded twice.</returns>
    public bool TryFinish(DateTime utcNow)
    {
        lock (this._lock)
        {
            if (this._isFinished)
            {
                return false;
            }

            this.EndCurrentReign(utcNow);
            this._isFinished = true;
            return true;
        }
    }

    /// <summary>
    /// Adds the time since the last call to the participation of the characters.
    /// </summary>
    /// <param name="participants">The characters which are currently around the throne, with their guilds.</param>
    /// <param name="utcNow">The current time.</param>
    public void AddParticipation(IEnumerable<(uint GuildId, Guid CharacterId)> participants, DateTime utcNow)
    {
        lock (this._lock)
        {
            var elapsed = utcNow - this._lastParticipationUpdateUtc;
            if (this._isFinished || elapsed <= TimeSpan.Zero)
            {
                return;
            }

            this._lastParticipationUpdateUtc = utcNow;
            foreach (var participant in participants)
            {
                this._participation[participant] = this._participation.GetValueOrDefault(participant) + elapsed;
            }
        }
    }

    /// <summary>
    /// Gets the time which a character spent around the throne as a member of the guild.
    /// </summary>
    /// <param name="guildId">The identifier of the guild.</param>
    /// <param name="characterId">The identifier of the character.</param>
    /// <returns>The time.</returns>
    public TimeSpan GetParticipation(uint guildId, Guid characterId)
    {
        lock (this._lock)
        {
            return this._participation.GetValueOrDefault((guildId, characterId));
        }
    }

    /// <summary>
    /// Gets the guild with the longest holding time, including the current reign.
    /// With the same time, the guild which held the throne first is in front.
    /// </summary>
    /// <param name="utcNow">The current time.</param>
    /// <returns>The leading guild, or <see langword="null"/>, if no guild held the throne yet.</returns>
    public KingOfMuGuildScore? GetLeadingGuild(DateTime utcNow)
    {
        lock (this._lock)
        {
            var guilds = this._guilds.ToList();
            if (this._reign is { } reign)
            {
                AddToGuild(guilds, reign, this.GetDuration(reign, utcNow));
            }

            return guilds.Where(guild => guild.HoldingTime > TimeSpan.Zero).MaxBy(guild => guild.HoldingTime);
        }
    }

    /// <summary>
    /// Gets the characters with the longest holding times. The current reign is not included.
    /// </summary>
    /// <param name="count">The maximum number of characters.</param>
    /// <returns>The characters, the one with the longest time first.</returns>
    public IReadOnlyList<KingOfMuKingScore> GetTopKings(int count)
    {
        lock (this._lock)
        {
            return this._kings
                .Where(king => king.HoldingTime > TimeSpan.Zero)
                .OrderByDescending(king => king.HoldingTime)
                .Take(count)
                .ToList();
        }
    }

    private static void AddToGuild(List<KingOfMuGuildScore> guilds, KingOfMuReign reign, TimeSpan duration)
    {
        var index = guilds.FindIndex(guild => guild.GuildId == reign.GuildId);
        if (index < 0)
        {
            guilds.Add(new KingOfMuGuildScore(reign.GuildId, reign.GuildName, duration));
        }
        else
        {
            guilds[index] = guilds[index] with { HoldingTime = guilds[index].HoldingTime + duration };
        }
    }

    private void EndCurrentReign(DateTime utcNow)
    {
        if (this._reign is not { } reign)
        {
            return;
        }

        this._reign = null;
        var duration = this.GetDuration(reign, utcNow);
        AddToGuild(this._guilds, reign, duration);

        var index = this._kings.FindIndex(king => king.CharacterId == reign.CharacterId);
        if (index < 0)
        {
            this._kings.Add(new KingOfMuKingScore(reign.CharacterId, reign.CharacterName, reign.GuildName, duration));
        }
        else
        {
            this._kings[index] = this._kings[index] with { GuildName = reign.GuildName, HoldingTime = this._kings[index].HoldingTime + duration };
        }
    }

    private TimeSpan GetDuration(KingOfMuReign reign, DateTime utcNow)
    {
        var end = utcNow < this.EndsAtUtc ? utcNow : this.EndsAtUtc;
        return end > reign.StartedAtUtc ? end - reign.StartedAtUtc : TimeSpan.Zero;
    }
}
