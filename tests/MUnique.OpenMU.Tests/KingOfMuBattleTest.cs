// <copyright file="KingOfMuBattleTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using MUnique.OpenMU.GameLogic.KingOfMu;

/// <summary>
/// Tests for the scores of the <see cref="KingOfMuBattle"/>.
/// </summary>
[TestFixture]
public class KingOfMuBattleTest
{
    private static readonly DateTime Start = new(2026, 12, 30, 22, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Tests that the longest total time wins, not the last capture.
    /// </summary>
    [Test]
    public void LongestTotalTimeWins()
    {
        var battle = CreateBattle();
        Hold(battle, 1, "A", 0, 2);
        Hold(battle, 2, "B", 2, 5);
        Hold(battle, 1, "C", 5, 7);
        var last = CreateReign(2, "B", 9.5);
        Assert.That(battle.TryStartReign(last), Is.True);

        Assert.That(battle.TryFinish(Start.AddMinutes(10)), Is.True);

        var winner = battle.GetLeadingGuild(Start.AddMinutes(10));
        Assert.That(winner?.GuildId, Is.EqualTo(1));
        Assert.That(winner?.HoldingTime, Is.EqualTo(TimeSpan.FromMinutes(4)));
        Assert.That(battle.GetTopKings(2).Select(king => king.CharacterName), Is.EqualTo(new[] { "B", "A" }));
    }

    /// <summary>
    /// Tests that the current reign counts up to the end of the battle, but not longer.
    /// </summary>
    [Test]
    public void ReignIsLimitedToTheEndOfTheBattle()
    {
        var battle = CreateBattle();
        battle.TryStartReign(CreateReign(1, "A", 8));

        Assert.That(battle.GetLeadingGuild(Start.AddMinutes(9))?.HoldingTime, Is.EqualTo(TimeSpan.FromMinutes(1)));
        battle.TryFinish(Start.AddHours(1));
        Assert.That(battle.GetLeadingGuild(Start.AddHours(1))?.HoldingTime, Is.EqualTo(TimeSpan.FromMinutes(2)));
    }

    /// <summary>
    /// Tests that an occupied throne can't be taken, and that only the current reign can end.
    /// </summary>
    [Test]
    public void OnlyFreeThroneCanBeTaken()
    {
        var battle = CreateBattle();
        var first = CreateReign(1, "A", 0);
        var second = CreateReign(2, "B", 1);

        Assert.That(battle.TryStartReign(first), Is.True);
        Assert.That(battle.TryStartReign(second), Is.False);
        Assert.That(battle.TryEndReign(first, Start.AddMinutes(1)), Is.True);
        Assert.That(battle.TryStartReign(second), Is.True);
        Assert.That(battle.TryEndReign(first, Start.AddMinutes(2)), Is.False);
        Assert.That(battle.CurrentReign, Is.SameAs(second));
    }

    /// <summary>
    /// Tests that a battle finishes only once, and can't be continued afterwards.
    /// </summary>
    [Test]
    public void FinishesOnlyOnce()
    {
        var battle = CreateBattle();

        Assert.That(battle.TryFinish(Start.AddMinutes(5)), Is.True);
        Assert.That(battle.TryFinish(Start.AddMinutes(5)), Is.False);
        Assert.That(battle.TryStartReign(CreateReign(1, "A", 6)), Is.False);
        Assert.That(battle.GetLeadingGuild(Start.AddMinutes(10)), Is.Null);
    }

    /// <summary>
    /// Tests that the participation is counted per guild, so that changing the guild starts it again.
    /// </summary>
    [Test]
    public void ParticipationCountsPerGuild()
    {
        var battle = CreateBattle();
        var characterId = Guid.NewGuid();

        battle.AddParticipation([(1, characterId)], Start.AddMinutes(1));
        battle.AddParticipation([], Start.AddMinutes(2));
        battle.AddParticipation([(1, characterId)], Start.AddMinutes(3));
        battle.AddParticipation([(2, characterId)], Start.AddMinutes(4));

        Assert.That(battle.GetParticipation(1, characterId), Is.EqualTo(TimeSpan.FromMinutes(2)));
        Assert.That(battle.GetParticipation(2, characterId), Is.EqualTo(TimeSpan.FromMinutes(1)));
    }

    private static KingOfMuBattle CreateBattle() => new(Start, Start.AddMinutes(10));

    private static KingOfMuReign CreateReign(uint guildId, string name, double startMinute)
    {
        // The character id is derived from the name, so that the same king can hold the throne several times.
        var characterId = new Guid(name[0], 0, 0, new byte[8]);
        return new KingOfMuReign(null!, characterId, name, guildId, $"Guild{guildId}", Start.AddMinutes(startMinute));
    }

    private static void Hold(KingOfMuBattle battle, uint guildId, string name, double from, double to)
    {
        var reign = CreateReign(guildId, name, from);
        battle.TryStartReign(reign);
        battle.TryEndReign(reign, Start.AddMinutes(to));
    }
}
