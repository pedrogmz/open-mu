// <copyright file="CircleShieldPlugInTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.PlugIns;

/// <summary>
/// Tests the <see cref="CircleShieldPlugIn"/>.
/// </summary>
[TestFixture]
public class CircleShieldPlugInTest
{
    private const short CircleShieldEffectNumber = CircleShieldPlugInConfiguration.DefaultMagicEffectNumber;

    /// <summary>
    /// A player who hits a player with the buff loses the configured AG.
    /// </summary>
    [Test]
    public async ValueTask AttackerLosesAbilityAsync()
    {
        await using var defender = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        await using var effect = CreateEffect(CircleShieldEffectNumber);
        await defender.MagicEffectList.AddEffectAsync(effect).ConfigureAwait(false);
        await using var attacker = await CreateAttackerAsync(defender, 20).ConfigureAwait(false);

        await CreatePlugIn().AttackableGotHitAsync(defender, attacker, new HitInfo(10, 0, DamageAttributes.Undefined)).ConfigureAwait(false);

        await WaitForAbilityAsync(attacker, 10).ConfigureAwait(false);
        Assert.That(attacker.Attributes![Stats.CurrentAbility], Is.EqualTo(10));
    }

    /// <summary>
    /// The AG of the attacker doesn't go below zero.
    /// </summary>
    [Test]
    public async ValueTask AbilityDoesNotGoBelowZeroAsync()
    {
        await using var defender = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        await using var effect = CreateEffect(CircleShieldEffectNumber);
        await defender.MagicEffectList.AddEffectAsync(effect).ConfigureAwait(false);
        await using var attacker = await CreateAttackerAsync(defender, 4).ConfigureAwait(false);

        await CreatePlugIn().AttackableGotHitAsync(defender, attacker, new HitInfo(10, 0, DamageAttributes.Undefined)).ConfigureAwait(false);

        await WaitForAbilityAsync(attacker, 0).ConfigureAwait(false);
        Assert.That(attacker.Attributes![Stats.CurrentAbility], Is.Zero);
    }

    /// <summary>
    /// Without the buff, the attacker keeps its AG.
    /// </summary>
    [Test]
    public async ValueTask NoLossWithoutBuffAsync()
    {
        await using var defender = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        await using var otherEffect = CreateEffect(1);
        await defender.MagicEffectList.AddEffectAsync(otherEffect).ConfigureAwait(false);
        await using var attacker = await CreateAttackerAsync(defender, 20).ConfigureAwait(false);

        await CreatePlugIn().AttackableGotHitAsync(defender, attacker, new HitInfo(10, 0, DamageAttributes.Undefined)).ConfigureAwait(false);

        await Task.Delay(50).ConfigureAwait(false);
        Assert.That(attacker.Attributes![Stats.CurrentAbility], Is.EqualTo(20));
    }

    /// <summary>
    /// Reflected damage isn't a hit of the attacker, so it doesn't let the attacker lose AG.
    /// </summary>
    [Test]
    public async ValueTask NoLossByReflectedDamageAsync()
    {
        await using var defender = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        await using var effect = CreateEffect(CircleShieldEffectNumber);
        await defender.MagicEffectList.AddEffectAsync(effect).ConfigureAwait(false);
        await using var attacker = await CreateAttackerAsync(defender, 20).ConfigureAwait(false);

        await CreatePlugIn().AttackableGotHitAsync(defender, attacker, new HitInfo(10, 0, DamageAttributes.Reflected)).ConfigureAwait(false);

        await Task.Delay(50).ConfigureAwait(false);
        Assert.That(attacker.Attributes![Stats.CurrentAbility], Is.EqualTo(20));
    }

    private static async ValueTask<Player> CreateAttackerAsync(Player defender, float ability)
    {
        // The characters of the test players have no current AG, and entering the world sets it to a fraction of the maximum.
        var attacker = await PlayerTestHelper.CreatePlayerAsync(
            defender.GameContext,
            character => character.Attributes.Add(new StatAttribute(Stats.CurrentAbility, 0))).ConfigureAwait(false);
        attacker.Attributes![Stats.CurrentAbility] = ability;
        return attacker;
    }

    private static CircleShieldPlugIn CreatePlugIn()
    {
        return new CircleShieldPlugIn { Configuration = new CircleShieldPlugInConfiguration { ChancePercent = 100 } };
    }

    private static MagicEffect CreateEffect(short number)
    {
        var definition = new Persistence.BasicModel.MagicEffectDefinition { Number = number };
        return new MagicEffect(TimeSpan.FromSeconds(30), definition);
    }

    private static async Task WaitForAbilityAsync(Player player, float expected)
    {
        for (var i = 0; i < 100 && player.Attributes![Stats.CurrentAbility] != expected; i++)
        {
            await Task.Delay(10).ConfigureAwait(false);
        }
    }
}
