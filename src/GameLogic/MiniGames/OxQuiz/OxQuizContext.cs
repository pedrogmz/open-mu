// <copyright file="OxQuizContext.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using System.Collections.Concurrent;
using System.Threading;
using MUnique.OpenMU.GameLogic.Offline;
using MUnique.OpenMU.GameLogic.PlayerActions;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Pathfinding;

/// <summary>
/// The context of the OX event.
/// </summary>
/// <remarks>
/// A statement is shown to all players. Who thinks it's true goes to the O field, the others to the X field.
/// When the time is over, everyone on the wrong field - or on none - is out and watches from outside of the fence.
/// The last one wins, or everyone who is left after the last question. If all fail together, nobody wins.
/// </remarks>
public sealed class OxQuizContext : MiniGameContext
{
    private const TerrainAttributeType GateTerrainAttribute = TerrainAttributeType.Blocked;

    private const int MaximumNamedWinners = 5;

    private static readonly TimeSpan IntroductionTime = TimeSpan.FromSeconds(5);

    private readonly OxQuizStartPlugIn? _startPlugIn;
    private readonly OxQuizStartConfiguration _configuration;
    private readonly IReadOnlyList<Point> _spectatorPoints;

    // The key is the player object: Who loses the connection comes back with a new one, and is therefore out.
    private readonly ConcurrentDictionary<Player, bool> _contestants = new();

    private readonly Guid _eventId = Guid.NewGuid();
    private readonly Lazy<ExitGate?> _exitGate;

    private volatile int _startedCount;
    private volatile bool _areRoundsOver;

    private volatile bool _isGateClosed;
    private volatile IReadOnlyCollection<Player> _winners = [];
    private OxQuizStatus? _status;
    private DateTime _phaseEndsAtUtc;

    /// <summary>
    /// Initializes a new instance of the <see cref="OxQuizContext"/> class.
    /// </summary>
    /// <param name="key">The key of this context.</param>
    /// <param name="definition">The definition of the mini game.</param>
    /// <param name="gameContext">The game context, to which this game belongs.</param>
    /// <param name="mapInitializer">The map initializer, which is used when the event starts.</param>
    public OxQuizContext(MiniGameMapKey key, MiniGameDefinition definition, IGameContext gameContext, IMapInitializer mapInitializer)
        : base(key, definition, gameContext, mapInitializer)
    {
        this._startPlugIn = OxQuizStartPlugIn.GetActive(gameContext);
        this._configuration = this._startPlugIn?.Configuration ?? OxQuizStartConfiguration.Default;
        this._spectatorPoints = OxQuizArena.GetSpectatorPoints(this.Map.Terrain);
        this._exitGate = new Lazy<ExitGate?>(() => OxQuizArena.GetRegistrationMap(gameContext.Configuration)?.GetSafezoneGate());
    }

    /// <summary>
    /// Gets the players which are still in the game.
    /// </summary>
    internal ICollection<Player> Contestants => this._contestants.Keys;

    /// <summary>
    /// Gets the winners of the event.
    /// </summary>
    internal IReadOnlyCollection<Player> Winners => this._winners;

    /// <summary>
    /// Gets the number of players who came to compete. It doesn't include the game masters who only watch.
    /// </summary>
    internal int RegisteredPlayerCount => this.Map.GetPlayers().Count(this.CanCompete);

    /// <inheritdoc />
    protected override Player? Winner => this._winners.Count == 1 ? this._winners.First() : null;

    /// <inheritdoc />
    protected override int StartingPlayerCount => this.RegisteredPlayerCount;

    private bool IsTestRun => this.Definition is GameMasterTestRunDefinition;

    /// <inheritdoc />
    public override bool IsSkillAllowed(Skill skill, Player attacker, IAttackable target) => false;

    /// <inheritdoc />
    /// <remarks>Otherwise, they would go to the public part of the arena.</remarks>
    internal override ExitGate? GetExitGate(Player player) => this._exitGate.Value;

    /// <inheritdoc />
    protected override Point GetRejoinPosition(Point previousPosition)
        => this._isGateClosed && this.GetRandomSpectatorPoint() is { } point ? point : previousPosition;

    /// <inheritdoc />
    protected override bool IsWinner(Player player) => this._winners.Contains(player);

    /// <inheritdoc />
    protected override bool IsInWinningParty(Player player) => false;

    /// <inheritdoc />
    protected override async ValueTask OnGameStartAsync(ICollection<Player> players)
    {
        await base.OnGameStartAsync(players).ConfigureAwait(false);
        await this.SetGateAsync(true).ConfigureAwait(false);

        foreach (var player in players)
        {
            var isOnBoard = OxQuizArena.IsOnBoard(player.Position);
            if (this.CanCompete(player))
            {
                this._contestants.TryAdd(player, true);
                if (!isOnBoard)
                {
                    await this.MoveSafelyAsync(player, OxQuizArena.GetRandomStartPoint()).ConfigureAwait(false);
                }
            }
            else if (isOnBoard && player is OfflinePlayer && this.GetRandomSpectatorPoint() is { } point)
            {
                // The bots which followed the leader of their party would only confuse the others there.
                await this.MoveSafelyAsync(player, point).ConfigureAwait(false);
            }
            else
            {
                // It's a game master, who may stand everywhere, or a player who is still loading the map.
            }
        }

        // A player may have left while the contestants were collected.
        foreach (var player in this._contestants.Keys.Where(player => player.CurrentMap != this.Map))
        {
            this._contestants.TryRemove(player, out _);
        }

        var cancellationToken = this.GameEndedToken;
        _ = Task.Run(() => this.RunQuizAsync(cancellationToken), cancellationToken);
    }

    /// <inheritdoc />
    protected override async ValueTask OnObjectAddedToMapAsync((GameMap Map, ILocateable Object) args)
    {
        await base.OnObjectAddedToMapAsync(args).ConfigureAwait(false);
        if (args.Object is not Player player)
        {
            return;
        }

        if (this._isGateClosed)
        {
            await player.InvokeViewPlugInAsync<IChangeTerrainAttributesViewPlugin>(p =>
                p.ChangeAttributesAsync(GateTerrainAttribute, true, [OxQuizArena.Gate])).ConfigureAwait(false);
        }

        if (this._status is { } status)
        {
            await this.SendStatusAsync(player, status with { RemainingTime = (this._phaseEndsAtUtc - DateTime.UtcNow).AtLeast(TimeSpan.Zero) }).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    protected override async ValueTask OnObjectRemovedFromMapAsync((GameMap Map, ILocateable Object) args)
    {
        if (args.Object is Player player
            && this._contestants.TryRemove(player, out _)
            && this._startedCount > 0
            && !this._areRoundsOver
            && this.IsDecided())
        {
            // The last one shouldn't have to wait until the time is over.
            this.SkipCurrentWait();
        }

        await base.OnObjectRemovedFromMapAsync(args).ConfigureAwait(false);
    }

    /// <inheritdoc />
    protected override async ValueTask GameEndedAsync(ICollection<Player> finishers)
    {
        await this.SetGateAsync(false).ConfigureAwait(false);
        await this.ShowStatusAsync(new OxQuizStatus(OxQuizPhase.Ended, this._status?.Round ?? 0, this._status?.RoundCount ?? 0, this._winners.Count, TimeSpan.Zero, default, null)).ConfigureAwait(false);
        await this.AnnounceWinnersAsync().ConfigureAwait(false);

        foreach (var winner in this._winners.Where(winner => winner.SelectedCharacter?.CharacterStatus is not CharacterStatus.GameMaster))
        {
            var rewardNumber = 0;
            foreach (var reward in this._configuration.Rewards)
            {
                rewardNumber++;
                await OxQuizRewardDelivery.GiveAsync(winner, reward, $"ox/{this._eventId:N}/{rewardNumber}/{winner.SelectedCharacter?.Id:N}").ConfigureAwait(false);
            }
        }

        await base.GameEndedAsync(finishers).ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether the player takes part. Game masters only watch, except in their own test runs.
    /// </summary>
    private bool CanCompete(Player player)
        => player is not OfflinePlayer
           && player.CurrentMap == this.Map
           && (this.IsTestRun || player.SelectedCharacter?.CharacterStatus is not CharacterStatus.GameMaster);

    private async Task RunQuizAsync(CancellationToken cancellationToken)
    {
        try
        {
            await this.PlayRoundsAsync(cancellationToken).ConfigureAwait(false);
            this._areRoundsOver = true;
            this._winners = this._contestants.Keys.ToList();
        }
        catch (OperationCanceledException)
        {
            // The game ended from outside, e.g. because everyone left.
            return;
        }
        catch (Exception ex)
        {
            this.Logger.LogError(ex, "{context}: Unexpected error during the quiz.", this);
        }

        if (!cancellationToken.IsCancellationRequested)
        {
            this.FinishEvent();
        }
    }

    private async Task PlayRoundsAsync(CancellationToken cancellationToken)
    {
        this._startedCount = this._contestants.Count;
        var questions = this._startPlugIn?.DrawQuestions(this.GameContext, this._configuration)
            ?? new OxQuizQuestionDeck().Draw(this._configuration.Questions, this._configuration.MaximumQuestions);
        if (this._startedCount == 0 || questions.Count == 0)
        {
            this.Logger.LogWarning("{context}: The quiz can't be played with {players} contestants and {questions} questions.", this, this._startedCount, questions.Count);
            this._contestants.Clear();
            return;
        }

        this.Logger.LogInformation("{context}: The quiz starts with {players} contestants.", this, this._startedCount);
        await this.ShowStatusAsync(new OxQuizStatus(OxQuizPhase.Starting, 0, questions.Count, this._startedCount, IntroductionTime, default, null)).ConfigureAwait(false);
        await this.DelayWithSkipAsync(IntroductionTime, cancellationToken).ConfigureAwait(false);

        for (var round = 1; round <= questions.Count && !this.IsDecided(); round++)
        {
            var question = questions[round - 1];
            await this.AskAsync(question, round, questions.Count, cancellationToken).ConfigureAwait(false);
            if (this.IsDecided())
            {
                // The others left during the question.
                return;
            }

            await this.RevealAnswerAsync(question, round, questions.Count).ConfigureAwait(false);
            if (round < questions.Count && !this.IsDecided())
            {
                await this.DelayWithSkipAsync(this._configuration.ResultTime, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Determines whether the winner is certain. Who starts alone, e.g. in a test run, has to answer all questions.
    /// </summary>
    private bool IsDecided() => this._contestants.Count <= (this._startedCount > 1 ? 1 : 0);

    private async ValueTask AskAsync(OxQuizQuestion question, int round, int roundCount, CancellationToken cancellationToken)
    {
        await this.ShowStatusAsync(new OxQuizStatus(OxQuizPhase.Question, round, roundCount, this._contestants.Count, this._configuration.AnswerTime, question.Text, null)).ConfigureAwait(false);
        await this.DelayWithSkipAsync(this._configuration.AnswerTime, cancellationToken).ConfigureAwait(false);
    }

    private async ValueTask RevealAnswerAsync(OxQuizQuestion question, int round, int roundCount)
    {
        var eliminated = this._contestants.Keys
            .Where(player => OxQuizArena.GetAnswer(player.Position) != question.IsTrue)
            .ToList();
        eliminated.ForEach(player => this._contestants.TryRemove(player, out _));

        this.Logger.LogInformation("{context}: Question {round} eliminated {eliminated} contestants, {remaining} remain.", this, round, eliminated.Count, this._contestants.Count);
        await this.ShowStatusAsync(new OxQuizStatus(OxQuizPhase.Answer, round, roundCount, this._contestants.Count, this._configuration.ResultTime, question.Text, question.IsTrue)).ConfigureAwait(false);

        foreach (var player in eliminated)
        {
            if (this.GetRandomSpectatorPoint() is { } point)
            {
                await this.MoveSafelyAsync(player, point).ConfigureAwait(false);
            }

            await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.OxQuizEliminated)).ConfigureAwait(false);
        }
    }

    private async ValueTask AnnounceWinnersAsync()
    {
        var names = this._winners.Select(winner => winner.Name).Order().ToList();
        var (messageKey, argument) = names.Count switch
        {
            0 => (nameof(PlayerMessage.OxQuizNoWinner), null),
            1 => (nameof(PlayerMessage.OxQuizWinnerFormat), names[0]),
            <= MaximumNamedWinners => (nameof(PlayerMessage.OxQuizWinnersFormat), string.Join(", ", names)),
            _ => (nameof(PlayerMessage.OxQuizManyWinnersFormat), (object?)names.Count),
        };

        this.Logger.LogInformation("{context}: Winners: {winners}", this, string.Join(", ", names));
        if (this.IsTestRun)
        {
            await this.ShowGoldenMessageAsync(messageKey, argument).ConfigureAwait(false);
        }
        else
        {
            await this.GameContext.ShowGlobalLocalizedMessageAsync(MessageType.GoldenCenter, messageKey, argument).ConfigureAwait(false);
        }
    }

    private async ValueTask SetGateAsync(bool isClosed)
    {
        this._isGateClosed = isClosed;
        var gate = OxQuizArena.Gate;
        for (var x = gate.StartX; x <= gate.EndX; x++)
        {
            for (var y = gate.StartY; y <= gate.EndY; y++)
            {
                this.Map.Terrain.ApplyTerrainAttribute(x, y, GateTerrainAttribute, isClosed);
            }
        }

        await this.ForEachPlayerAsync(player => player.InvokeViewPlugInAsync<IChangeTerrainAttributesViewPlugin>(p =>
            p.ChangeAttributesAsync(GateTerrainAttribute, isClosed, [gate])).AsTask()).ConfigureAwait(false);
    }

    private async ValueTask ShowStatusAsync(OxQuizStatus status)
    {
        this._phaseEndsAtUtc = DateTime.UtcNow.Add(status.RemainingTime);
        this._status = status;
        await this.ForEachPlayerAsync(player => this.SendStatusAsync(player, status).AsTask()).ConfigureAwait(false);
    }

    private ValueTask SendStatusAsync(Player player, OxQuizStatus status)
        => player.InvokeViewPlugInAsync<IOxQuizViewPlugIn>(p => p.UpdateStatusAsync(status, this._contestants.ContainsKey(player) || this._winners.Contains(player)));

    private Point? GetRandomSpectatorPoint()
        => this._spectatorPoints.Count > 0 ? this._spectatorPoints[Rand.NextInt(0, this._spectatorPoints.Count)] : null;

    /// <summary>
    /// Moves the player on the map. A player with a problem, e.g. a lost connection, must not stop the event of the others.
    /// </summary>
    private async ValueTask MoveSafelyAsync(Player player, Point target)
    {
        if (player.CurrentMap != this.Map)
        {
            return;
        }

        try
        {
            await player.MoveAsync(target).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            this.Logger.LogError(ex, "{context}: Couldn't move player {player}.", this, player);
        }
    }
}
