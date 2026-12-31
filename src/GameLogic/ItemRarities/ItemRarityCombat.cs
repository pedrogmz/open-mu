// <copyright file="ItemRarityCombat.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.GuildWar;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.Pathfinding;

/// <summary>
/// The effects of the item rarities in a fight.
/// </summary>
internal static class ItemRarityCombat
{
    private const short PoisonedEffectNumber = 0x37;
    private const short IcedEffectNumber = 0x38;
    private const short FrozenEffectNumber = 0x39;
    private const short StunnedEffectNumber = 0x3D;
    private const short AsleepEffectNumber = 0x48;

    private const byte NearbyRange = 4;
    private const byte ChainRange = 5;
    private const byte PartyRange = 8;
    private const float ImmuneResistance = 255;

    /// <summary>
    /// Changes the defense of the defender by the rarities of both opponents.
    /// </summary>
    /// <param name="defender">The defender.</param>
    /// <param name="defense">The defense.</param>
    /// <returns>The changed defense.</returns>
    public static int ModifyDefense(IAttackable defender, int defense)
    {
        var percent = 0f;
        if (defender is Player { Attributes: { } attributes } player && player.ItemRarities is { HasAny: true } rarities)
        {
            if (rarities[ItemRarityKind.Temperance] > 0 && GetHealthFraction(attributes) < 0.3f)
            {
                percent += rarities[ItemRarityKind.Temperance];
            }

            if (rarities[ItemRarityKind.RoyalGuard] > 0 && IsInArena(player))
            {
                percent += rarities[ItemRarityKind.RoyalGuard];
            }

            if (rarities[ItemRarityKind.Rider] > 0 && rarities.IsRiding)
            {
                percent += rarities[ItemRarityKind.Rider];
            }
        }

        if (TargetCurses.Has(defender, TargetCurses.Kind.Cracked))
        {
            percent -= 20;
        }

        return percent == 0 ? defense : (int)(defense * (1 + (percent / 100)));
    }

    /// <summary>
    /// Changes the damage of an attack by the rarities of both opponents.
    /// </summary>
    /// <param name="attacker">The attacker.</param>
    /// <param name="defender">The defender.</param>
    /// <param name="skill">The used skill.</param>
    /// <param name="damage">The damage.</param>
    /// <returns>The changed damage; 0, when the attack was avoided.</returns>
    public static int ModifyDamage(IAttacker attacker, IAttackable defender, SkillEntry? skill, int damage)
    {
        double result = damage;
        if (attacker is Player { Attributes: { } attackerAttributes } attackingPlayer && attackingPlayer.ItemRarities is { HasAny: true } attackerRarities)
        {
            result = GetAttackDamage(attackingPlayer, attackerAttributes, attackerRarities, defender, skill, result);
        }

        if (TargetCurses.Has(attacker, TargetCurses.Kind.Cursed))
        {
            result *= 0.8;
        }

        if (TargetCurses.Has(defender, TargetCurses.Kind.Marked))
        {
            result *= 1.1;
        }

        if (defender is Player { Attributes: { } defenderAttributes } defendingPlayer && defendingPlayer.ItemRarities is { HasAny: true } defenderRarities)
        {
            if (defenderRarities.IsImmune
                || defenderRarities.Roll(ItemRarityKind.Dodge)
                || (defenderAttributes[Stats.IsShieldEquipped] > 0 && defenderRarities.Roll(ItemRarityKind.Block)))
            {
                return 0;
            }

            if (defenderRarities[ItemRarityKind.WarHorse] > 0 && defenderAttributes[Stats.IsHorseEquipped] > 0)
            {
                result *= 1 - (defenderRarities[ItemRarityKind.WarHorse] / 100);
            }

            if (defenderRarities[ItemRarityKind.CursedBerserker] > 0)
            {
                result *= 1.15;
            }

            if (defenderRarities.IsHardened)
            {
                result *= 0.5;
            }
        }

        return damage > 0 ? (int)Math.Clamp(result, 1, int.MaxValue) : 0;
    }

    /// <summary>
    /// Applies the rarities of an attacker after a hit.
    /// </summary>
    /// <param name="player">The attacker.</param>
    /// <param name="target">The target.</param>
    /// <param name="hitInfo">The hit.</param>
    public static async ValueTask OnHitAsync(Player player, IAttackable target, HitInfo hitInfo)
    {
        if (player.ItemRarities is not { HasAny: true } rarities || player.Attributes is not { } attributes)
        {
            return;
        }

        if (target.IsAlive)
        {
            rarities.RegisterHit(target);
        }

        var damage = hitInfo.TotalDamage;
        var isPvp = target is Player;
        bool Triggers(ItemRarityKind kind) => rarities.TryTrigger(kind, isPvp);

        if (rarities[ItemRarityKind.BloodSword] > 0)
        {
            var toll = Math.Min(attributes[Stats.MaximumHealth] * 0.02f, attributes[Stats.CurrentHealth] - 1);
            if (toll > 0)
            {
                await player.ReduceAsync(Stats.CurrentHealth, toll).ConfigureAwait(false);
            }
        }

        if (rarities[ItemRarityKind.Vampire] > 0)
        {
            await player.RestoreAsync(Stats.CurrentHealth, damage * rarities[ItemRarityKind.Vampire] / 100).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.Blood))
        {
            await player.RestoreAsync(Stats.CurrentHealth, damage * 0.1).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.ManaThirst))
        {
            await player.RestoreAsync(Stats.CurrentMana, damage * 0.05).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.HealingStrike))
        {
            await HealPartyAsync(player).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.Gust))
        {
            AddTemporaryAttackSpeed(player, 30, TimeSpan.FromSeconds(2));
        }

        await ApplyHitEffectsOnTargetAsync(player, rarities, target).ConfigureAwait(false);

        if (Triggers(ItemRarityKind.Rebound))
        {
            await DamageAsync(player, target, damage * 0.5).ConfigureAwait(false);
        }

        if (rarities[ItemRarityKind.ChainLightning] > 0
            && GetEnemiesInRange(player, target.Position, ChainRange, target).MinBy(enemy => enemy.GetDistanceTo(target)) is { } next
            && Triggers(ItemRarityKind.ChainLightning))
        {
            await DamageAsync(player, next, damage * 0.5).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.Explosion))
        {
            await DamageAllAsync(player, GetEnemiesInRange(player, target.Position, NearbyRange, target), damage * 0.3).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Applies the rarities of a player who was hit.
    /// </summary>
    /// <param name="player">The player who was hit.</param>
    /// <param name="attacker">The attacker.</param>
    /// <param name="hitInfo">The hit.</param>
    public static async ValueTask OnGotHitAsync(Player player, IAttacker attacker, HitInfo hitInfo)
    {
        if (player.ItemRarities is not { HasAny: true } rarities || player.Attributes is not { } attributes)
        {
            return;
        }

        rarities.EndKillStreak();
        if (!player.IsAlive || attributes[Stats.CurrentHealth] < 1)
        {
            return;
        }

        var opponent = attacker as IAttackable ?? attacker.GetResponsiblePlayer();
        var isPvp = opponent is Player;
        bool Triggers(ItemRarityKind kind) => rarities.TryTrigger(kind, isPvp);

        if (rarities[ItemRarityKind.SuddenBerserk] > 0
            && GetHealthFraction(attributes) < 0.2f
            && rarities.TryStartCooldown(ItemRarityKind.SuddenBerserk, GetConfiguration(player).SuddenBerserkCooldown))
        {
            AddTemporaryAttackSpeed(player, rarities[ItemRarityKind.SuddenBerserk], TimeSpan.FromSeconds(5));
        }

        if (Triggers(ItemRarityKind.EmergencyShield))
        {
            await player.RestoreAsync(Stats.CurrentShield, attributes[Stats.MaximumShield] * 0.2).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.Instinct))
        {
            await player.RestoreAsync(Stats.CurrentHealth, attributes[Stats.MaximumHealth] * 0.1).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.EmergencyMana))
        {
            await player.RestoreAsync(Stats.CurrentMana, attributes[Stats.MaximumMana] * 0.2).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.Harden))
        {
            rarities.Harden(TimeSpan.FromSeconds(3));
        }

        if (Triggers(ItemRarityKind.Immunity))
        {
            rarities.MakeImmune(TimeSpan.FromSeconds(1));
        }

        if (Triggers(ItemRarityKind.ArcticCold))
        {
            foreach (var enemy in GetEnemiesInRange(player, player.Position, NearbyRange))
            {
                await ApplyEffectAsync(player, enemy, FrozenEffectNumber, Stats.IsFrozen, 2).ConfigureAwait(false);
            }
        }

        if (Triggers(ItemRarityKind.Storm))
        {
            await DamageAllAsync(player, GetEnemiesInRange(player, player.Position, NearbyRange), GetTypicalDamage(attributes) * 0.3).ConfigureAwait(false);
        }

        if (opponent is null || opponent == player || !opponent.IsAlive)
        {
            return;
        }

        if (Triggers(ItemRarityKind.Reflect))
        {
            HitReflector.ReflectAfterDelay(player, opponent, hitInfo.TotalDamage);
        }

        if (Triggers(ItemRarityKind.Thorns))
        {
            HitReflector.ReflectAfterDelay(player, opponent, hitInfo.TotalDamage * 0.3f);
        }

        if (Triggers(ItemRarityKind.DefensiveFrost))
        {
            await ApplyEffectAsync(player, opponent, FrozenEffectNumber, Stats.IsFrozen, 2).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.StunAttacker))
        {
            await ApplyEffectAsync(player, opponent, StunnedEffectNumber, Stats.IsStunned, 1.5).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.PoisonAttacker))
        {
            await ApplyEffectAsync(player, opponent, PoisonedEffectNumber, Stats.IsPoisoned, 5).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.SleepAttacker))
        {
            await ApplyEffectAsync(player, opponent, AsleepEffectNumber, Stats.IsAsleep, 3).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.ReverseLeech) && !IsBoss(player, opponent))
        {
            var amount = opponent.Attributes[Stats.CurrentHealth] * 0.05;
            await DamageAsync(player, opponent, amount).ConfigureAwait(false);
            await player.RestoreAsync(Stats.CurrentHealth, amount).ConfigureAwait(false);
        }

        if (opponent.IsAlive && opponent.IsInRange(player.Position, NearbyRange) && Triggers(ItemRarityKind.CounterAttack))
        {
            // The cooldown is already running, so that two players with this rarity don't answer each other endlessly.
            await opponent.AttackByAsync(player, null, false).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Applies the rarities which matter when somebody is killed.
    /// </summary>
    /// <param name="killed">The killed object.</param>
    /// <param name="killer">The killer.</param>
    public static async ValueTask OnKilledAsync(IAttackable killed, IAttacker? killer)
    {
        TargetCurses.Clear(killed);
        if (killed is Player victim)
        {
            await OnPlayerKilledAsync(victim, killer).ConfigureAwait(false);
        }

        if (killer.GetResponsiblePlayer() is not { } player
            || player == killed
            || player.ItemRarities is not { HasAny: true } rarities
            || player.Attributes is not { } attributes
            || killed.IsSummonedMonster)
        {
            return;
        }

        rarities.RegisterKill(killed);
        if (rarities[ItemRarityKind.BattleThirst] > 0)
        {
            await player.RestoreAsync(Stats.CurrentHealth, attributes[Stats.MaximumHealth] * rarities[ItemRarityKind.BattleThirst] / 100).ConfigureAwait(false);
        }

        if (killed is Monster monster && rarities.TryTrigger(ItemRarityKind.MidasTouch, false))
        {
            await DropExtraMoneyAsync(player, monster).ConfigureAwait(false);
        }

        if (killed is Player killedPlayer
            && IsInArena(player)
            && rarities.Roll(ItemRarityKind.BountyHunter)
            && rarities.TryUseBountyVictim(killedPlayer.Name))
        {
            await DropBountyAsync(player, killedPlayer).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Tries to revive a player at once after a deadly hit.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="vitals">The vitals of the player.</param>
    /// <returns><see langword="true"/> when the player lives on.</returns>
    public static async ValueTask<bool> TryReviveAsync(Player player, PlayerVitals vitals)
    {
        if (player.ItemRarities is not { HasAny: true } rarities
            || !rarities.TryTrigger(ItemRarityKind.Phoenix, GetConfiguration(player).PhoenixCooldown))
        {
            return false;
        }

        if (!vitals.TryReviveInPlace(0.3f, out var changes))
        {
            return false;
        }

        await player.PublishStatChangesAsync(changes).ConfigureAwait(false);
        return true;
    }

    /// <summary>
    /// Determines whether the monster misses its turn to attack, because it was numbed.
    /// </summary>
    /// <param name="monster">The monster.</param>
    /// <returns><see langword="true"/> when it can't attack now.</returns>
    public static bool MissesAttackTurn(Monster monster) => TargetCurses.Has(monster, TargetCurses.Kind.Numbed) && Rand.NextRandomBool(0.35);

    private static ItemRarityConfiguration GetConfiguration(Player player) => ItemRarityFeaturePlugIn.GetConfiguration(player.GameContext);

    private static double GetAttackDamage(Player player, IAttributeSystem attributes, ItemRarityState rarities, IAttackable defender, SkillEntry? skill, double damage)
    {
        var isPvp = defender is Player;
        damage += GetElementalDamage(rarities, defender);
        damage *= Math.Max(0.1, 1 + (GetDamageBonusPercent(player, attributes, rarities, defender, skill) / 100.0));

        var defenderHealthFraction = GetHealthFraction(defender.Attributes);
        if (defenderHealthFraction < 0.2f && rarities.TryTrigger(ItemRarityKind.Execution, isPvp))
        {
            damage *= 3;
        }

        if (rarities.TryTrigger(ItemRarityKind.Roulette, isPvp))
        {
            damage *= 5;
        }

        if (isPvp)
        {
            if (rarities.TryTrigger(ItemRarityKind.AgainstPlayers, true))
            {
                damage *= 1.5;
            }

            return damage;
        }

        var isBoss = IsBoss(player, defender);
        if (defender.Attributes[Stats.Level] > attributes[Stats.TotalLevel] && rarities.TryTrigger(ItemRarityKind.AgainstGiants, false))
        {
            damage *= 1.5;
        }

        if (isBoss && rarities.TryTrigger(ItemRarityKind.BossHunter, false))
        {
            damage *= 2;
        }

        if (!isBoss
            && defender is Monster { SummonedBy: null } monster
            && monster.Definition.ObjectKind == NpcObjectKind.Monster
            && rarities.TryTrigger(ItemRarityKind.CoupDeGrace, false))
        {
            damage = Math.Max(damage, defender.Attributes[Stats.CurrentHealth]);
        }

        return damage;
    }

    private static float GetDamageBonusPercent(Player player, IAttributeSystem attributes, ItemRarityState rarities, IAttackable defender, SkillEntry? skill)
    {
        var isPvp = defender is Player;
        var sum = rarities[ItemRarityKind.BloodSword]
                  + rarities[ItemRarityKind.Glass]
                  + rarities[ItemRarityKind.CursedBerserker]
                  + rarities[ItemRarityKind.Brittle];

        void AddIf(ItemRarityKind kind, bool condition)
        {
            if (condition)
            {
                sum += rarities[kind];
            }
        }

        void AddFixed(ItemRarityKind kind, float percent)
        {
            if (rarities[kind] > 0)
            {
                sum += percent;
            }
        }

        AddFixed(ItemRarityKind.BuffBerserker, 20);
        AddFixed(ItemRarityKind.Greed, -10);
        AddFixed(ItemRarityKind.Phantom, -30);
        AddIf(ItemRarityKind.Fury, GetHealthFraction(attributes) < 0.3f);
        AddIf(ItemRarityKind.FreeHand, attributes[Stats.IsShieldEquipped] <= 0);
        AddIf(ItemRarityKind.Gladiator, IsInArena(player));
        AddIf(ItemRarityKind.Loner, player.Party is null);
        AddIf(ItemRarityKind.Elite, rarities.IsFullyExcellent);
        AddIf(ItemRarityKind.Ancestral, rarities.HasCompleteAncientSet);
        AddIf(ItemRarityKind.Executioner, GetHealthFraction(defender.Attributes) < 0.25f);
        AddIf(ItemRarityKind.FirstBlood, rarities.IsFirstHit(defender));
        AddIf(ItemRarityKind.Avenger, rarities.LastKiller is { } lastKiller && lastKiller == GetIdentification(defender));
        AddIf(ItemRarityKind.AlphaWolf, skill?.Skill?.DamageType == DamageType.Fenrir);
        AddIf(ItemRarityKind.Overload, skill is not null);
        AddIf(ItemRarityKind.Pact, skill is not null);
        sum += Math.Min(rarities[ItemRarityKind.Persistence], rarities.GetConsecutiveHits(defender));
        sum += Math.Min(rarities[ItemRarityKind.Streak], rarities.KillStreak);

        if (rarities[ItemRarityKind.NightHunter] + rarities[ItemRarityKind.EarlyBird] + rarities[ItemRarityKind.Eclipse] > 0)
        {
            var hour = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, player.GameContext.ServerTimeZone).Hour;
            var isNight = hour is >= 20 or < 6;
            AddIf(ItemRarityKind.NightHunter, isNight);
            AddIf(ItemRarityKind.EarlyBird, hour is >= 6 and < 12);
            if (isNight)
            {
                sum += rarities[ItemRarityKind.Eclipse];
            }
            else
            {
                AddFixed(ItemRarityKind.Eclipse, -20);
            }
        }

        if (isPvp)
        {
            sum += rarities[ItemRarityKind.Bully];
            AddFixed(ItemRarityKind.Coward, -30);
            AddIf(ItemRarityKind.Duelist, defender.Attributes[Stats.Resets] > attributes[Stats.Resets]);
        }
        else
        {
            sum += rarities[ItemRarityKind.Coward];
            AddFixed(ItemRarityKind.Bully, -30);
            AddIf(ItemRarityKind.BossChaser, IsBoss(player, defender));
            AddIf(ItemRarityKind.Exterminator, defender.Attributes[Stats.Level] > attributes[Stats.TotalLevel]);
            AddIf(ItemRarityKind.Farmer, defender.Attributes[Stats.Level] < attributes[Stats.TotalLevel]);
        }

        return sum;
    }

    private static float GetElementalDamage(ItemRarityState rarities, IAttackable defender)
    {
        var sum = 0f;
        void Add(ItemRarityKind kind, AttributeDefinition resistance)
        {
            if (rarities[kind] > 0 && defender.Attributes[resistance] < ImmuneResistance)
            {
                sum += rarities[kind];
            }
        }

        Add(ItemRarityKind.FireWeapon, Stats.FireResistance);
        Add(ItemRarityKind.IceWeapon, Stats.IceResistance);
        Add(ItemRarityKind.LightningWeapon, Stats.LightningResistance);
        Add(ItemRarityKind.PoisonWeapon, Stats.PoisonResistance);
        Add(ItemRarityKind.WaterWeapon, Stats.WaterResistance);
        return sum;
    }

    private static async ValueTask ApplyHitEffectsOnTargetAsync(Player player, ItemRarityState rarities, IAttackable target)
    {
        if (!target.IsAlive)
        {
            return;
        }

        var isPvp = target is Player;
        bool Triggers(ItemRarityKind kind) => rarities.TryTrigger(kind, isPvp);

        if (Triggers(ItemRarityKind.Frost))
        {
            await ApplyEffectAsync(player, target, IcedEffectNumber, Stats.IsIced, 3).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.LingeringFrost))
        {
            await ApplyEffectAsync(player, target, IcedEffectNumber, Stats.IsIced, 6).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.DeepIce))
        {
            await ApplyEffectAsync(player, target, FrozenEffectNumber, Stats.IsFrozen, 2).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.Stun))
        {
            await ApplyEffectAsync(player, target, StunnedEffectNumber, Stats.IsStunned, 1.5).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.Poison))
        {
            await ApplyEffectAsync(player, target, PoisonedEffectNumber, Stats.IsPoisoned, 5).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.Sleep))
        {
            await ApplyEffectAsync(player, target, AsleepEffectNumber, Stats.IsAsleep, 3).ConfigureAwait(false);
        }

        if (Triggers(ItemRarityKind.Crack))
        {
            TargetCurses.TryAdd(target, TargetCurses.Kind.Cracked, GetEffectDuration(player, target, 5));
        }

        if (Triggers(ItemRarityKind.Mark))
        {
            TargetCurses.TryAdd(target, TargetCurses.Kind.Marked, GetEffectDuration(player, target, 5));
        }

        if (Triggers(ItemRarityKind.Curse))
        {
            TargetCurses.TryAdd(target, TargetCurses.Kind.Cursed, GetEffectDuration(player, target, 5));
        }

        if (Triggers(ItemRarityKind.Numb))
        {
            var duration = GetEffectDuration(player, target, 4);
            if (TargetCurses.TryAdd(target, TargetCurses.Kind.Numbed, duration) && target is Player numbedPlayer)
            {
                AddTemporaryAttackSpeed(numbedPlayer, -20, duration);
            }
        }

        if (target is Player { Attributes: { } targetAttributes } targetPlayer)
        {
            if (Triggers(ItemRarityKind.ManaBurn))
            {
                await targetPlayer.ReduceAsync(Stats.CurrentMana, targetAttributes[Stats.MaximumMana] * 0.05).ConfigureAwait(false);
            }

            if (Triggers(ItemRarityKind.ShieldBreak))
            {
                await targetPlayer.ReduceAsync(Stats.CurrentShield, targetAttributes[Stats.MaximumShield] * 0.05).ConfigureAwait(false);
            }
        }
    }

    private static async ValueTask OnPlayerKilledAsync(Player victim, IAttacker? killer)
    {
        if (victim.ItemRarities is not { } rarities)
        {
            return;
        }

        rarities.EndKillStreak();
        IAttackable? opponent = killer.GetResponsiblePlayer() ?? killer as IAttackable;
        if (opponent is not null && opponent != victim)
        {
            rarities.LastKiller = GetIdentification(opponent);
        }

        if (rarities[ItemRarityKind.FinalBomb] <= 0
            || victim.Attributes is not { } attributes
            || victim.GuildWarContext is { State: GuildWarState.Started }
            || (opponent is Player enemy && victim.IsAreaSkillEnemy(enemy)))
        {
            // It would decide battles about guilds, e.g. a guild war or the event King of MU.
            return;
        }

        var damage = attributes[Stats.MaximumHealth] * Math.Min(rarities[ItemRarityKind.FinalBomb], 100) / 100;
        var targets = GetEnemiesInRange(victim, victim.Position, NearbyRange).ToList();
        if (opponent is Player { IsAlive: true } && opponent != victim && !targets.Contains(opponent) && opponent.IsInRange(victim.Position, NearbyRange) && !opponent.IsAtSafezone())
        {
            targets.Add(opponent);
        }

        await DamageAllAsync(victim, targets, damage).ConfigureAwait(false);
    }

    private static async ValueTask DropExtraMoneyAsync(Player player, Monster monster)
    {
        if (monster.CurrentMap is not { } map)
        {
            return;
        }

        var level = monster.Attributes[Stats.Level];
        var amount = (uint)Math.Clamp((level + 25) * level / 3 * Math.Max(1, player.GameContext.ExperienceRate), 1, 1_000_000);
        if (!player.GameContext.Configuration.ShouldDropMoney)
        {
            _ = MoneyDistribution.TryPay(player, amount);
            return;
        }

        var point = map.Terrain.GetRandomCoordinate(monster.Position, 1);
        await map.AddAsync(new DroppedMoney(amount, point, map, [new MoneyShare(player, amount)])).ConfigureAwait(false);
    }

    private static async ValueTask DropBountyAsync(Player player, Player victim)
    {
        var configuration = GetConfiguration(player);
        if (victim.CurrentMap is not { } map
            || player.GameContext.Configuration.Items.FirstOrDefault(item => item.IsActive && item.Group == configuration.BountyItemGroup && item.Number == configuration.BountyItemNumber) is not { } definition)
        {
            return;
        }

        var item = new TemporaryItem { Definition = definition, Durability = 1, Level = configuration.BountyItemLevel };
        await map.AddAsync(new DroppedItem(item, victim.Position, map, null, player.GetAsEnumerable())).ConfigureAwait(false);
    }

    private static async ValueTask HealPartyAsync(Player player)
    {
        var members = player.Party?.PartyList.OfType<Player>().Where(member => member.CurrentMap == player.CurrentMap && member.IsInRange(player.Position, PartyRange)).ToList() ?? [player];
        foreach (var member in members)
        {
            if (member.Attributes is { } attributes)
            {
                await member.RestoreAsync(Stats.CurrentHealth, attributes[Stats.MaximumHealth] * 0.05).ConfigureAwait(false);
            }
        }
    }

    private static async ValueTask DamageAllAsync(Player player, IEnumerable<IAttackable> targets, double damage)
    {
        foreach (var target in targets)
        {
            await DamageAsync(player, target, damage).ConfigureAwait(false);
        }
    }

    private static async ValueTask DamageAsync(Player player, IAttackable target, double damage)
    {
        if (damage >= 1 && target.IsAlive)
        {
            // It counts as reflected damage, so that it doesn't trigger other rarities again.
            await target.ReflectDamageAsync(player, (uint)Math.Min(damage, int.MaxValue)).ConfigureAwait(false);
        }
    }

    private static async ValueTask ApplyEffectAsync(Player source, IAttackable target, short effectNumber, AttributeDefinition attribute, double seconds)
    {
        if (!target.IsAlive || target.MagicEffectList.ContainsEffect(effectNumber))
        {
            return;
        }

        var isControl = effectNumber is FrozenEffectNumber or StunnedEffectNumber or AsleepEffectNumber;
        if (isControl && IsBoss(source, target))
        {
            return;
        }

        if ((effectNumber is IcedEffectNumber or FrozenEffectNumber && target.Attributes[Stats.IceResistance] >= ImmuneResistance)
            || (effectNumber == PoisonedEffectNumber && target.Attributes[Stats.PoisonResistance] >= ImmuneResistance))
        {
            return;
        }

        var definition = source.GameContext.Configuration.MagicEffects
            .FirstOrDefault(effect => effect.Number == effectNumber && effect.PowerUpDefinitions.Any(powerUp => powerUp.TargetAttribute == attribute));
        if (definition is null)
        {
            source.Logger.LogWarning("The magic effect {Number} is missing in the configuration, so a rarity of an item has no effect.", effectNumber);
            return;
        }

        List<(AttributeDefinition Target, IElement Boost)> powerUps = [(attribute, new SimpleElement(1, AggregateType.AddRaw))];
        powerUps.AddRange(definition.PowerUpDefinitions
            .Where(powerUp => powerUp.TargetAttribute is { } powerUpTarget && powerUpTarget != attribute && powerUpTarget != Stats.MasteryStunChance && powerUp.Boost is not null)
            .Select(powerUp => (powerUp.TargetAttribute!, (IElement)new SimpleElement(powerUp.Boost!.ConstantValue.Value, powerUp.Boost.ConstantValue.AggregateType))));
        if (attribute == Stats.IsStunned)
        {
            // The chance was already checked.
            powerUps.Add((Stats.MasteryStunChance, new SimpleElement(1, AggregateType.AddRaw)));
        }

        var duration = Math.Max(1, GetEffectDuration(source, target, seconds).TotalSeconds);
        if (definition.DurationDependsOnTargetLevel)
        {
            // The duration of a rarity is fixed, so the part which is subtracted for the level is added before.
            var divisor = target is Player ? definition.PlayerTargetLevelDivisor : definition.MonsterTargetLevelDivisor;
            duration += divisor == 0 ? 0 : target.Attributes[Stats.Level] / divisor;
        }

        await target.ApplyMagicEffectAsync(source, definition, new SimpleElement((float)duration + 0.01f, AggregateType.AddRaw), null, [.. powerUps]).ConfigureAwait(false);
    }

    private static TimeSpan GetEffectDuration(Player source, IAttackable target, double seconds)
        => TimeSpan.FromSeconds(target is Player ? seconds * Math.Clamp(GetConfiguration(source).PlayerEffectDurationPercentage, 0, 100) / 100 : seconds);

    private static void AddTemporaryAttackSpeed(Player player, float amount, TimeSpan duration)
    {
        if (player.Attributes is not { } attributes)
        {
            return;
        }

        var boost = new PowerUpWrapper(new SimpleElement(amount, AggregateType.AddRaw), Stats.AttackSpeedAny, attributes);
        _ = RemoveAfterDelayAsync(player, boost, duration);
    }

    private static async Task RemoveAfterDelayAsync(Player player, PowerUpWrapper boost, TimeSpan duration)
    {
        try
        {
            await Task.Delay(duration).ConfigureAwait(false);
            boost.Dispose();
        }
        catch (Exception ex)
        {
            player.Logger.LogError(ex, "Error while removing the temporary attack speed of {Player}.", player);
        }
    }

    private static List<IAttackable> GetEnemiesInRange(Player player, Point center, byte range, IAttackable? except = null)
    {
        if (player.CurrentMap is not { } map)
        {
            return [];
        }

        return map.GetAttackablesInRange(center, range)
            .Where(target => target != player && target != except && target.IsAlive && !target.IsAtSafezone() && IsEnemy(player, target))
            .ToList();
    }

    private static bool IsEnemy(Player player, IAttackable target)
    {
        return target switch
        {
            // Other players are only hit when they're already opponents, so that nobody becomes a murderer by luck.
            Player other => (player.Party is null || player.Party != other.Party) && (player.IsDuelOpponent(other) || player.IsAreaSkillEnemy(other)),
            Monster { SummonedBy: null } monster => monster.Definition.ObjectKind == NpcObjectKind.Monster,
            _ => false,
        };
    }

    private static bool IsBoss(Player player, IAttackable target)
        => target is NonPlayerCharacter npc && GetConfiguration(player).IsBoss(npc.Definition.Number);

    private static bool IsInArena(Player player) => player.CurrentMap?.Definition.Number == GetConfiguration(player).ArenaMapNumber;

    private static float GetHealthFraction(IAttributeSystem attributes)
    {
        var maximum = attributes[Stats.MaximumHealth];
        return maximum > 0 ? attributes[Stats.CurrentHealth] / maximum : 1;
    }

    private static float GetTypicalDamage(IAttributeSystem attributes)
        => Math.Max(attributes[Stats.MaximumPhysBaseDmg], Math.Max(attributes[Stats.MaximumWizBaseDmg], attributes[Stats.MaximumCurseBaseDmg])) * attributes[Stats.AttackDamageIncrease];

    private static string? GetIdentification(IAttackable attackable)
    {
        return attackable switch
        {
            Player player => player.Name,
            NonPlayerCharacter npc => "#" + npc.Definition.Number,
            _ => null,
        };
    }
}
