// <copyright file="KingOfMuPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.KingOfMu;

using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.CashShop;
using MUnique.OpenMU.GameLogic.Offline;
using MUnique.OpenMU.GameLogic.PlayerShopCurrencies;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The King of MU event: the guilds fight for a throne, and the guild which holds it the longest wins.
/// </summary>
/// <remarks>
/// This event is not part of the original game. It's known from private servers as "Rei do MU".
/// A guild master takes the free throne with a chat command, and loses it by dying or leaving it.
/// </remarks>
[PlugIn]
[Display(Name = nameof(PlugInResources.KingOfMuPlugIn_Name), Description = nameof(PlugInResources.KingOfMuPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("8813541C-15DA-4253-B932-169CE244A8AB")]
public class KingOfMuPlugIn : PeriodicTaskBasePlugIn<KingOfMuConfiguration, KingOfMuGameServerState>, ISupportDefaultCustomConfiguration, IAttackableGotKilledPlugIn, IPlayerKillPenaltyExemptionPlugIn, IDisabledByDefault
{
    /// <summary>
    /// The remaining time at which the players are reminded of the start and the end of the battle.
    /// </summary>
    private static readonly TimeSpan ReminderTime = TimeSpan.FromMinutes(1);

    /// <inheritdoc />
    public object CreateDefaultConfig() => KingOfMuConfiguration.Default;

    /// <inheritdoc />
    public override async ValueTask ExecuteTaskAsync(GameContext gameContext)
    {
        await this.UpdateAsync(this.GetStateByGameContext(gameContext), DateTime.UtcNow).ConfigureAwait(false);
        await base.ExecuteTaskAsync(gameContext).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask AttackableGotKilledAsync(IAttackable killed, IAttacker? killer)
    {
        if (killed is Player player
            && this.Configuration is { } configuration
            && this.GetStateByGameContext(player.GameContext).Battle is { } battle
            && battle.CurrentReign is { } reign
            && reign.King == player)
        {
            await EndReignAsync(player.GameContext, battle, reign, configuration, DateTime.UtcNow).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public void CheckExemption(Player attacker, Player defender, PlayerKillPenaltyExemptionArgs eventArgs)
    {
        if (this.Configuration is { } configuration
            && this.GetStateByGameContext(attacker.GameContext).Battle is not null
            && attacker.GuildStatus is { } attackerGuild
            && defender.GuildStatus is { } defenderGuild
            && attackerGuild.GuildId != defenderGuild.GuildId
            && IsAroundThrone(attacker, configuration, configuration.BattleRange)
            && IsAroundThrone(defender, configuration, configuration.BattleRange))
        {
            eventArgs.IsExempted = true;
            eventArgs.IsAreaSkillTarget = true;
        }
    }

    /// <summary>
    /// Lets the player take the throne for its guild, if it's allowed to. Otherwise, the player gets a message with the reason.
    /// </summary>
    /// <param name="player">The player.</param>
    public async ValueTask TakeThroneAsync(Player player)
    {
        if (this.Configuration is not { } configuration
            || player.GameContext is not IGameServerContext gameContext
            || this.GetStateByGameContext(gameContext).Battle is not { } battle)
        {
            await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.KingOfMuNotActive)).ConfigureAwait(false);
            return;
        }

        if (player.SelectedCharacter is not { } character
            || !player.IsAlive
            || !IsAroundThrone(player, configuration, configuration.ThroneRange))
        {
            await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.KingOfMuNotAtThroneFormat), configuration.ThroneX, configuration.ThroneY).ConfigureAwait(false);
            return;
        }

        if (player.GuildStatus is not { } guildStatus || !CanTakeThrone(guildStatus.Position, configuration))
        {
            await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.KingOfMuGuildMasterOnly)).ConfigureAwait(false);
            return;
        }

        if (battle.CurrentReign is { } currentReign)
        {
            await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.KingOfMuThroneOccupiedFormat), currentReign.CharacterName, currentReign.GuildName).ConfigureAwait(false);
            return;
        }

        if ((await GetGuildPlayersAsync(gameContext, guildStatus.GuildId).ConfigureAwait(false)).Count < configuration.MinimumGuildMembers)
        {
            await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.KingOfMuNotEnoughMembersFormat), configuration.MinimumGuildMembers).ConfigureAwait(false);
            return;
        }

        var guildName = (await gameContext.GuildServer.GetGuildAsync(guildStatus.GuildId).ConfigureAwait(false))?.Name ?? string.Empty;
        var reign = new KingOfMuReign(player, character.Id, character.Name, guildStatus.GuildId, guildName, DateTime.UtcNow);
        if (!battle.TryStartReign(reign))
        {
            // Another player was faster, or the battle just ended.
            await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.KingOfMuThroneNotFree)).ConfigureAwait(false);
            return;
        }

        await ShowToAllAsync(gameContext, nameof(PlayerMessage.KingOfMuThroneTakenFormat), character.Name, guildName).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the state of the event on the game server.
    /// </summary>
    /// <param name="gameContext">The game context of the server.</param>
    /// <returns>The state.</returns>
    internal KingOfMuGameServerState GetState(IGameContext gameContext) => this.GetStateByGameContext(gameContext);

    /// <summary>
    /// Updates the event between its start and end: the king has to stay at the throne, and the participation of the players is counted.
    /// </summary>
    /// <param name="state">The state of the event.</param>
    /// <param name="utcNow">The current time.</param>
    internal async ValueTask UpdateAsync(KingOfMuGameServerState state, DateTime utcNow)
    {
        if (this.Configuration is not { } configuration)
        {
            return;
        }

        if (state.State == PeriodicTaskState.Prepared)
        {
            if (state.IsReminderPending && state.NextRunUtc - utcNow <= ReminderTime)
            {
                state.IsReminderPending = false;
                await ShowToAllAsync(state.Context, nameof(PlayerMessage.KingOfMuStartsInOneMinute)).ConfigureAwait(false);
            }

            return;
        }

        if (state.Battle is not { } battle)
        {
            return;
        }

        var players = await state.Context.GetPlayersAsync().ConfigureAwait(false);
        battle.AddParticipation(
            players
                .Where(player => player is not OfflinePlayer && IsAroundThrone(player, configuration, configuration.BattleRange))
                .Where(player => player is { GuildStatus: not null, SelectedCharacter: not null })
                .Select(player => (player.GuildStatus!.GuildId, player.SelectedCharacter!.Id))
                .ToList(),
            utcNow);

        if (battle.CurrentReign is { } reign && !IsStillKing(reign, configuration))
        {
            await EndReignAsync(state.Context, battle, reign, configuration, utcNow).ConfigureAwait(false);
        }

        if (state.IsReminderPending && battle.EndsAtUtc - utcNow <= ReminderTime)
        {
            state.IsReminderPending = false;
            if (battle.GetLeadingGuild(utcNow) is { } leader)
            {
                await ShowToAllAsync(state.Context, nameof(PlayerMessage.KingOfMuEndsInOneMinuteFormat), leader.GuildName).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Finishes the battle, announces the result and gives the rewards.
    /// </summary>
    /// <param name="state">The state of the event.</param>
    /// <param name="utcNow">The current time.</param>
    internal async ValueTask FinishAsync(KingOfMuGameServerState state, DateTime utcNow)
    {
        if (this.Configuration is not { } configuration
            || state.Battle is not { } battle
            || !battle.TryFinish(utcNow))
        {
            return;
        }

        state.Battle = null;
        await SendConfiguredMessageAsync(state.Context, configuration.EndMessage).ConfigureAwait(false);
        if (battle.GetLeadingGuild(utcNow) is not { } winner)
        {
            await ShowToAllAsync(state.Context, nameof(PlayerMessage.KingOfMuNoWinner)).ConfigureAwait(false);
            return;
        }

        await ShowToAllAsync(state.Context, nameof(PlayerMessage.KingOfMuWinnerFormat), winner.GuildName, Format(winner.HoldingTime)).ConfigureAwait(false);
        var kings = battle.GetTopKings(configuration.RewardedKings);
        for (var i = 0; i < kings.Count; i++)
        {
            await ShowToAllAsync(state.Context, nameof(PlayerMessage.KingOfMuTopKingFormat), i + 1, kings[i].CharacterName, kings[i].GuildName, Format(kings[i].HoldingTime)).ConfigureAwait(false);
        }

        await GiveGuildRewardAsync(state.Context, battle, winner, configuration).ConfigureAwait(false);
        foreach (var king in kings)
        {
            if (state.Context.GetPlayerByCharacterName(king.CharacterName) is { } player)
            {
                await GiveRewardAsync(player, configuration.CoinType, configuration.KingReward).ConfigureAwait(false);
            }
        }
    }

    /// <inheritdoc />
    protected override KingOfMuGameServerState CreateState(IGameContext gameContext) => new(gameContext);

    /// <inheritdoc />
    protected override ValueTask OnPrepareEventAsync(KingOfMuGameServerState state)
    {
        state.IsReminderPending = state.NextRunUtc - DateTime.UtcNow > ReminderTime;
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    protected override async ValueTask OnPreparedAsync(KingOfMuGameServerState state)
    {
        var delay = this.Configuration?.PreStartMessageDelay ?? TimeSpan.Zero;
        if (delay >= ReminderTime)
        {
            await ShowToAllAsync(state.Context, nameof(PlayerMessage.KingOfMuStartsInMinutesFormat), (int)Math.Round(delay.TotalMinutes)).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    protected override async ValueTask OnStartedAsync(KingOfMuGameServerState state)
    {
        var now = DateTime.UtcNow;
        state.IsReminderPending = state.NextRunUtc - now > ReminderTime;
        state.Battle = new KingOfMuBattle(now, state.NextRunUtc);
        await SendConfiguredMessageAsync(state.Context, this.Configuration?.StartMessage ?? default).ConfigureAwait(false);
        await ShowToAllAsync(state.Context, nameof(PlayerMessage.KingOfMuStarted)).ConfigureAwait(false);
    }

    /// <inheritdoc />
    protected override ValueTask OnFinishedAsync(KingOfMuGameServerState state) => this.FinishAsync(state, DateTime.UtcNow);

    private static bool CanTakeThrone(GuildPosition position, KingOfMuConfiguration configuration)
    {
        return position == GuildPosition.GuildMaster
               || (position == GuildPosition.AssistantMaster && configuration.AssistantCanTakeThrone);
    }

    private static bool IsAroundThrone(Player player, KingOfMuConfiguration configuration, byte range)
    {
        return player.CurrentMap?.Definition.Number == configuration.MapNumber
               && player.IsInRange(new Point(configuration.ThroneX, configuration.ThroneY), range);
    }

    private static bool IsStillKing(KingOfMuReign reign, KingOfMuConfiguration configuration)
    {
        var king = reign.King;
        return king.IsAlive
               && !king.PlayerState.CurrentState.IsDisconnectedOrFinished()
               && king.SelectedCharacter?.Id == reign.CharacterId
               && king.GuildStatus?.GuildId == reign.GuildId
               && IsAroundThrone(king, configuration, configuration.ThroneRange);
    }

    /// <summary>
    /// Gets the members of the guild which are really playing on this server, so no offline players or bots.
    /// </summary>
    private static async ValueTask<IReadOnlyCollection<Player>> GetGuildPlayersAsync(IGameServerContext gameContext, uint guildId)
    {
        var players = new ConcurrentBag<Player>();
        await gameContext.ForEachGuildPlayerAsync(guildId, player =>
        {
            if (player is not OfflinePlayer)
            {
                players.Add(player);
            }

            return Task.CompletedTask;
        }).ConfigureAwait(false);
        return players;
    }

    private static async ValueTask GiveGuildRewardAsync(IGameContext gameContext, KingOfMuBattle battle, KingOfMuGuildScore winner, KingOfMuConfiguration configuration)
    {
        if (gameContext is not IGameServerContext serverContext)
        {
            return;
        }

        foreach (var member in await GetGuildPlayersAsync(serverContext, winner.GuildId).ConfigureAwait(false))
        {
            if (member.SelectedCharacter is not { } character)
            {
                continue;
            }

            if (battle.GetParticipation(winner.GuildId, character.Id) >= configuration.MinimumParticipation)
            {
                await GiveRewardAsync(member, configuration.CoinType, configuration.GuildReward).ConfigureAwait(false);
            }
            else
            {
                await member.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.KingOfMuNotEnoughParticipationFormat), Format(configuration.MinimumParticipation)).ConfigureAwait(false);
            }
        }
    }

    private static async ValueTask GiveRewardAsync(Player player, CashShopCoinType coinType, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        try
        {
            if (await player.TryAddCashShopCoinsAsync(coinType, amount).ConfigureAwait(false))
            {
                player.Logger.LogInformation("Player {player} got {amount} {coinType} as reward of the King of MU event.", player, amount, coinType);
                await player.ShowLocalizedBlueMessageAsync(nameof(PlayerMessage.KingOfMuRewardFormat), amount, player.GetCoinName(coinType)).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            // The other players should still get their rewards.
            player.Logger.LogError(ex, "Error when giving the King of MU reward to player {player}.", player);
        }
    }

    private static ValueTask ShowToAllAsync(IGameContext gameContext, string messageKey, params object?[] arguments)
    {
        return gameContext.ShowGlobalLocalizedMessageAsync(MessageType.GoldenCenter, messageKey, arguments);
    }

    private static async ValueTask SendConfiguredMessageAsync(IGameContext gameContext, LocalizedString message)
    {
        if (!string.IsNullOrWhiteSpace(message.Value))
        {
            await gameContext.SendGlobalNotificationAsync(message).ConfigureAwait(false);
        }
    }

    private static string Format(TimeSpan time) => $"{(int)time.TotalMinutes}:{time.Seconds:00}";

    private static async ValueTask EndReignAsync(IGameContext gameContext, KingOfMuBattle battle, KingOfMuReign reign, KingOfMuConfiguration configuration, DateTime utcNow)
    {
        if (!battle.TryEndReign(reign, utcNow))
        {
            return;
        }

        foreach (var player in await gameContext.GetPlayersAsync().ConfigureAwait(false))
        {
            if (IsAroundThrone(player, configuration, configuration.BattleRange))
            {
                await player.ShowLocalizedGoldenMessageAsync(nameof(PlayerMessage.KingOfMuThroneLostFormat), reign.CharacterName).ConfigureAwait(false);
            }
        }
    }
}
