// <copyright file="DevilSquareContext.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames;

using System.Collections.Concurrent;
using System.Threading;
using MUnique.OpenMU.GameLogic.NPC;
using Nito.Disposables.Internals;

/// <summary>
/// The context of a devil square game.
/// </summary>
public sealed class DevilSquareContext : MiniGameContext
{
    private static readonly TimeSpan StateUpdateInterval = TimeSpan.FromSeconds(1);

    private readonly ConcurrentDictionary<string, PlayerGameState> _gameStates = new();

    /// <summary>
    /// The number of killed monsters which don't respawn, by the number of their wave.
    /// </summary>
    private readonly ConcurrentDictionary<byte, int> _killedBosses = new();

    private IReadOnlyCollection<(string Name, int Score, int BonusExp, int BonusMoney)>? _highScoreTable;

    /// <summary>
    /// Initializes a new instance of the <see cref="DevilSquareContext"/> class.
    /// </summary>
    /// <param name="key">The key of this context.</param>
    /// <param name="definition">The definition of the mini game.</param>
    /// <param name="gameContext">The game context, to which this game belongs.</param>
    /// <param name="mapInitializer">The map initializer, which is used when the event starts.</param>
    public DevilSquareContext(MiniGameMapKey key, MiniGameDefinition definition, IGameContext gameContext, IMapInitializer mapInitializer)
        : base(key, definition, gameContext, mapInitializer)
    {
    }

    /// <inheritdoc />
    protected override void OnMonsterDied(object? sender, DeathInformation e)
    {
        base.OnMonsterDied(sender, e);

        if (sender is AttackableNpcBase { SpawnArea: { SpawnTrigger: SpawnTrigger.OnceAtWaveStart } spawnArea })
        {
            this._killedBosses.AddOrUpdate(spawnArea.WaveNumber, 1, (_, count) => count + 1);
        }

        if (this._gameStates.TryGetValue(e.KillerName, out var state))
        {
            state.AddScore(this.Definition.GameLevel);

            // todo add money? -> in the original servers, in DS drops no money!
        }
    }

    /// <inheritdoc />
    protected override async ValueTask OnGameStartAsync(ICollection<Player> players)
    {
        foreach (var player in players)
        {
            this._gameStates.TryAdd(player.Name, new PlayerGameState(player));
        }

        await base.OnGameStartAsync(players).ConfigureAwait(false);

        var gameEndedToken = this.GameEndedToken;
        _ = Task.Run(() => this.RunStateUpdatesAsync(gameEndedToken));
    }

    /// <inheritdoc />
    protected override async ValueTask GameEndedAsync(ICollection<Player> finishers)
    {
        var sortedFinishers = finishers
            .Select(this.GetGameStateOfFinisher)
            .WhereNotNull()
            .OrderByDescending(state => state.Score)
            .ToList();

        var scoreList = new List<(string Name, int Score, int BonusExp, int BonusMoney)>();
        int rank = 0;
        foreach (var state in sortedFinishers)
        {
            rank++;
            state.Rank = rank;
            var (bonusScore, givenMoney) = await this.GiveRewardsAndGetBonusScoreAsync(state.Player, rank, sortedFinishers.Count).ConfigureAwait(false);
            state.AddScore(bonusScore);
            scoreList.Add((
                state.Player.Name,
                state.Score,
                this.Definition.Rewards.FirstOrDefault(r => r.RewardType == MiniGameRewardType.Experience && r.IsApplicableToRank(rank, sortedFinishers.Count))?.RewardAmount ?? 0,
                givenMoney));
        }

        this._highScoreTable = scoreList.AsReadOnly();

        await this.SaveRankingAsync(sortedFinishers.Select(state => (state.Rank, state.Player.SelectedCharacter!, state.Score))).ConfigureAwait(false);
        await base.GameEndedAsync(finishers).ConfigureAwait(false);
    }

    /// <inheritdoc />
    protected override async ValueTask ShowScoreAsync(Player player)
    {
        if (this._highScoreTable is { } table
            && this._gameStates.TryGetValue(player.Name, out var state))
        {
            await player.InvokeViewPlugInAsync<IMiniGameScoreTableViewPlugin>(p => p.ShowScoreTableAsync((byte)state.Rank, table)).ConfigureAwait(false);
        }
    }

    private async Task RunStateUpdatesAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var timer = new PeriodicTimer(StateUpdateInterval);
            do
            {
                await this.UpdateStateForAllAsync(this.CreateStatus()).ConfigureAwait(false);
            }
            while (await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false));
        }
        catch (OperationCanceledException)
        {
            // Expected when the game ends. The players stay on the map for a while, so they need to know about it.
            await this.SendEndedStateAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            this.Logger.LogError(ex, "{context}: Unexpected error during the update of the devil square state.", this);
        }
    }

    private async ValueTask SendEndedStateAsync()
    {
        try
        {
            await this.UpdateStateForAllAsync(this.CreateStatus() with { RemainingTime = TimeSpan.Zero, TimeUntilNextWave = null }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            this.Logger.LogError(ex, "{context}: Unexpected error when sending the end of the devil square.", this);
        }
    }

    private async ValueTask UpdateStateForAllAsync(DevilSquareStatus status)
    {
        await this.ForEachPlayerAsync(player =>
        {
            var score = this._gameStates.TryGetValue(player.Name, out var state) ? state.Score : 0;
            return player.InvokeViewPlugInAsync<IDevilSquareStateViewPlugIn>(p => p.UpdateStateAsync(status with { Score = score })).AsTask();
        }).ConfigureAwait(false);
    }

    private DevilSquareStatus CreateStatus()
    {
        var elapsed = this.ElapsedTime;
        var waves = this.Definition.SpawnWaves.OrderBy(wave => wave.StartTime).ThenBy(wave => wave.WaveNumber).ToList();

        // Waves may overlap. The most recently started one is what the players want to know about.
        var startedCount = waves.Count(wave => wave.StartTime <= elapsed);
        var currentWave = startedCount > 0 ? waves[startedCount - 1] : null;
        TimeSpan? timeUntilNextWave = startedCount < waves.Count ? waves[startedCount].StartTime - elapsed : null;

        var maximumBosses = currentWave is null ? 0 : this.CountBosses(currentWave.WaveNumber);
        var killedBosses = currentWave is null ? 0 : this._killedBosses.GetValueOrDefault(currentWave.WaveNumber);
        var remainingTime = this.Definition.GameDuration.AtLeast(CountdownMessageDuration) - elapsed;

        return new DevilSquareStatus(
            startedCount,
            waves.Count,
            remainingTime.AtLeast(TimeSpan.Zero),
            timeUntilNextWave,
            0,
            Math.Max(0, maximumBosses - killedBosses),
            maximumBosses);
    }

    private int CountBosses(byte waveNumber)
    {
        return this.Map.Definition.MonsterSpawns
            .Where(spawn => spawn.SpawnTrigger == SpawnTrigger.OnceAtWaveStart && spawn.WaveNumber == waveNumber)
            .Where(spawn => spawn.MonsterDefinition is { IsActive: true })
            .Sum(spawn => spawn.Quantity);
    }

    private PlayerGameState? GetGameStateOfFinisher(Player finisher)
    {
        if (!this._gameStates.TryGetValue(finisher.Name, out var state))
        {
            return null;
        }

        // The score is kept by the character name, so it's kept when the player rejoined the game
        // after it lost its connection. The rewards must be given to its current player object, though.
        state.Player = finisher;
        return state;
    }

    private sealed class PlayerGameState
    {
        private int _score;

        public PlayerGameState(Player player)
        {
            if (player.SelectedCharacter?.CharacterClass is null)
            {
                throw new InvalidOperationException($"The player '{player}' is in the wrong state");
            }

            this.Player = player;
        }

        /// <summary>
        /// Gets or sets the player of the character. It's replaced by the new player
        /// object of the same character, when it rejoined the game after it lost its connection.
        /// </summary>
        public Player Player { get; set; }

        public int Score => this._score;

        public int Rank { get; set; }

        public void AddScore(int value)
        {
            Interlocked.Add(ref this._score, value);
        }
    }
}