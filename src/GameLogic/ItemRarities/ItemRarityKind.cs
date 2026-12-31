// <copyright file="ItemRarityKind.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

/// <summary>
/// The kinds of rarities which a Jewel of Mystery can add to an item. The value is the number of the item option,
/// which is stored in the database and sent to the game client, so it must never change.
/// </summary>
public enum ItemRarityKind
{
    /// <summary>
    /// Bless chance: +X% success of the Jewel of Bless on this item.
    /// </summary>
    BlessChance = 1,

    /// <summary>
    /// Soul chance: +X% success of the Jewel of Soul on this item.
    /// </summary>
    SoulChance = 2,

    /// <summary>
    /// Life chance: +X% success of the Jewel of Life on this item.
    /// </summary>
    LifeChance = 3,

    /// <summary>
    /// Harmony chance: +X% success of the Jewel of Harmony on this item.
    /// </summary>
    HarmonyChance = 4,

    /// <summary>
    /// Alchemist: +X% success of all jewels on this item.
    /// </summary>
    Alchemist = 5,

    /// <summary>
    /// Jewel echo: X% chance not to consume the Bless or Soul used.
    /// </summary>
    JewelEcho = 6,

    /// <summary>
    /// Second chance: If a Jewel of Soul fails, X% chance to keep the level.
    /// </summary>
    SecondChance = 7,

    /// <summary>
    /// Skill swell life: Grants the skill Swell Life.
    /// </summary>
    SkillSwellLife = 8,

    /// <summary>
    /// Skill soul barrier: Grants the skill Soul Barrier.
    /// </summary>
    SkillSoulBarrier = 9,

    /// <summary>
    /// Skill greater damage: Grants the skill Greater Damage.
    /// </summary>
    SkillGreaterDamage = 10,

    /// <summary>
    /// Skill greater defense: Grants the skill Greater Defense.
    /// </summary>
    SkillGreaterDefense = 11,

    /// <summary>
    /// Buff health: Grants the effect Increase Health.
    /// </summary>
    BuffHealth = 12,

    /// <summary>
    /// Buff critical damage: Grants the effect Increase Critical Damage.
    /// </summary>
    BuffCriticalDamage = 13,

    /// <summary>
    /// Buff ignore defense: Grants the effect Ignore Defense.
    /// </summary>
    BuffIgnoreDefense = 14,

    /// <summary>
    /// Buff block: Grants the effect Increase Block.
    /// </summary>
    BuffBlock = 15,

    /// <summary>
    /// Skill heal: Grants the skill Heal.
    /// </summary>
    SkillHeal = 16,

    /// <summary>
    /// Buff berserker: Grants the effect Berserker: more damage, less defense.
    /// </summary>
    BuffBerserker = 17,

    /// <summary>
    /// Awakening: The weapon gains its own skill.
    /// </summary>
    Awakening = 18,

    /// <summary>
    /// Eagle eye: +X% critical chance and +5% excellent chance.
    /// </summary>
    EagleEye = 19,

    /// <summary>
    /// Frost: X% chance to chill on hit (3 s).
    /// </summary>
    Frost = 20,

    /// <summary>
    /// Deep ice: X% chance to fully freeze on hit (2 s).
    /// </summary>
    DeepIce = 21,

    /// <summary>
    /// Stun: X% chance to stun on hit (1.5 s).
    /// </summary>
    Stun = 22,

    /// <summary>
    /// Poison: X% chance to poison on hit (5 s).
    /// </summary>
    Poison = 23,

    /// <summary>
    /// Sleep: X% chance to put to sleep on hit (3 s).
    /// </summary>
    Sleep = 24,

    /// <summary>
    /// Crack: X% chance of -20% defense on hit (5 s).
    /// </summary>
    Crack = 25,

    /// <summary>
    /// Mana burn: X% chance to burn 5% of the mana on hit.
    /// </summary>
    ManaBurn = 26,

    /// <summary>
    /// Shield break: X% chance to break 5% of the SD on hit.
    /// </summary>
    ShieldBreak = 27,

    /// <summary>
    /// Execution: X% chance of x3 damage on targets below 20% HP.
    /// </summary>
    Execution = 28,

    /// <summary>
    /// Critical edge: +X% critical damage chance.
    /// </summary>
    CriticalEdge = 29,

    /// <summary>
    /// Excellent edge: +X% excellent damage chance.
    /// </summary>
    ExcellentEdge = 30,

    /// <summary>
    /// Double hit: +X% double damage chance.
    /// </summary>
    DoubleHit = 31,

    /// <summary>
    /// Pierce: +X% chance to ignore defense.
    /// </summary>
    Pierce = 32,

    /// <summary>
    /// Blood: X% chance to heal 10% of the damage dealt.
    /// </summary>
    Blood = 33,

    /// <summary>
    /// Mana thirst: X% chance to steal mana equal to 5% of the damage.
    /// </summary>
    ManaThirst = 34,

    /// <summary>
    /// Chain lightning: X% chance that the hit jumps to a nearby enemy at 50%.
    /// </summary>
    ChainLightning = 35,

    /// <summary>
    /// Explosion: X% chance of area damage at 30%.
    /// </summary>
    Explosion = 36,

    /// <summary>
    /// Coup de grace: X% chance to instantly kill monsters (no bosses).
    /// </summary>
    CoupDeGrace = 37,

    /// <summary>
    /// Mark: X% chance to mark: the target takes +10% damage (5 s).
    /// </summary>
    Mark = 38,

    /// <summary>
    /// Numb: X% chance of -20 enemy attack speed (4 s).
    /// </summary>
    Numb = 39,

    /// <summary>
    /// Lingering frost: X% chance of slowing ice for 6 s.
    /// </summary>
    LingeringFrost = 40,

    /// <summary>
    /// Curse: X% chance of -20% enemy damage (5 s).
    /// </summary>
    Curse = 41,

    /// <summary>
    /// Rebound: X% chance to repeat the hit at 50%.
    /// </summary>
    Rebound = 42,

    /// <summary>
    /// Roulette: X% chance of x5 damage.
    /// </summary>
    Roulette = 43,

    /// <summary>
    /// Against giants: X% chance of +50% damage to higher level monsters.
    /// </summary>
    AgainstGiants = 44,

    /// <summary>
    /// Against players: X% chance of +50% damage, only against players.
    /// </summary>
    AgainstPlayers = 45,

    /// <summary>
    /// Boss hunter: X% chance of x2 damage to bosses.
    /// </summary>
    BossHunter = 46,

    /// <summary>
    /// Healing strike: X% chance to heal 5% HP of the nearby party.
    /// </summary>
    HealingStrike = 47,

    /// <summary>
    /// Gust: X% chance of +30 attack speed (2 s).
    /// </summary>
    Gust = 48,

    /// <summary>
    /// Battle thirst: Each kill heals X% HP.
    /// </summary>
    BattleThirst = 49,

    /// <summary>
    /// Reflect: X% chance to reflect 100% of the hit.
    /// </summary>
    Reflect = 50,

    /// <summary>
    /// Thorns: X% chance to reflect 30% of the hit.
    /// </summary>
    Thorns = 51,

    /// <summary>
    /// Defensive frost: X% chance to freeze the attacker (2 s).
    /// </summary>
    DefensiveFrost = 52,

    /// <summary>
    /// Stun attacker: X% chance to stun the attacker.
    /// </summary>
    StunAttacker = 53,

    /// <summary>
    /// Poison attacker: X% chance to poison the attacker.
    /// </summary>
    PoisonAttacker = 54,

    /// <summary>
    /// Sleep attacker: X% chance to put the attacker to sleep.
    /// </summary>
    SleepAttacker = 55,

    /// <summary>
    /// Emergency shield: X% chance to recover 20% SD when hit.
    /// </summary>
    EmergencyShield = 56,

    /// <summary>
    /// Instinct: X% chance to heal 10% HP when hit.
    /// </summary>
    Instinct = 57,

    /// <summary>
    /// Emergency mana: X% chance to recover 20% mana when hit.
    /// </summary>
    EmergencyMana = 58,

    /// <summary>
    /// Harden: X% chance to take 50% less damage (3 s).
    /// </summary>
    Harden = 59,

    /// <summary>
    /// Immunity: X% chance to be immune for 1 s when hit.
    /// </summary>
    Immunity = 60,

    /// <summary>
    /// Counter attack: X% chance to hit the attacker automatically.
    /// </summary>
    CounterAttack = 61,

    /// <summary>
    /// Phoenix: On death, X% chance to revive on the spot with 30% HP (every 10 min).
    /// </summary>
    Phoenix = 62,

    /// <summary>
    /// Final bomb: On death you explode: X% of your maximum HP as area damage.
    /// </summary>
    FinalBomb = 63,

    /// <summary>
    /// Block: X% chance to block the hit with the shield equipped.
    /// </summary>
    Block = 64,

    /// <summary>
    /// Dodge: X% chance to dodge completely.
    /// </summary>
    Dodge = 65,

    /// <summary>
    /// Reverse leech: X% chance to steal 5% HP from the attacker.
    /// </summary>
    ReverseLeech = 66,

    /// <summary>
    /// Arctic cold: X% chance to freeze all nearby enemies.
    /// </summary>
    ArcticCold = 67,

    /// <summary>
    /// Storm: X% chance of lightning on nearby enemies (30% of your damage).
    /// </summary>
    Storm = 68,

    /// <summary>
    /// Sudden berserk: Below 20% HP, +X attack speed for 5 s (every 60 s).
    /// </summary>
    SuddenBerserk = 69,

    /// <summary>
    /// Fury: +X% damage below 30% HP.
    /// </summary>
    Fury = 70,

    /// <summary>
    /// Temperance: +X% defense below 30% HP.
    /// </summary>
    Temperance = 71,

    /// <summary>
    /// Free hand: +X% damage without a shield.
    /// </summary>
    FreeHand = 72,

    /// <summary>
    /// Gladiator: +X% damage in the Arena.
    /// </summary>
    Gladiator = 73,

    /// <summary>
    /// Royal guard: +X% defense in the Arena.
    /// </summary>
    RoyalGuard = 74,

    /// <summary>
    /// Night hunter: +X% damage from 20:00 to 06:00.
    /// </summary>
    NightHunter = 75,

    /// <summary>
    /// Early bird: +X% damage from 06:00 to 12:00.
    /// </summary>
    EarlyBird = 76,

    /// <summary>
    /// Loner: +X% damage without a party.
    /// </summary>
    Loner = 77,

    /// <summary>
    /// Rider: +X% defense while mounted.
    /// </summary>
    Rider = 78,

    /// <summary>
    /// Boss chaser: +X% damage to bosses.
    /// </summary>
    BossChaser = 79,

    /// <summary>
    /// Exterminator: +X% damage to higher level monsters.
    /// </summary>
    Exterminator = 80,

    /// <summary>
    /// Farmer: +X% damage to lower level monsters.
    /// </summary>
    Farmer = 81,

    /// <summary>
    /// Duelist: +X% damage to players with more resets than you.
    /// </summary>
    Duelist = 82,

    /// <summary>
    /// Executioner: +X% damage to targets below 25% HP.
    /// </summary>
    Executioner = 83,

    /// <summary>
    /// First blood: +X% damage on the first hit to each target.
    /// </summary>
    FirstBlood = 84,

    /// <summary>
    /// Persistence: +1% damage per consecutive hit on the same target, max. X%.
    /// </summary>
    Persistence = 85,

    /// <summary>
    /// Streak: +1% damage per consecutive kill, max. X% (lost when hit).
    /// </summary>
    Streak = 86,

    /// <summary>
    /// Avenger: +X% damage against your last killer.
    /// </summary>
    Avenger = 87,

    /// <summary>
    /// Elite: +X% damage with a full excellent equipment.
    /// </summary>
    Elite = 88,

    /// <summary>
    /// Ancestral: +X% damage with a complete ancient set.
    /// </summary>
    Ancestral = 89,

    /// <summary>
    /// Overload: +X% skill damage, +10% mana cost.
    /// </summary>
    Overload = 90,

    /// <summary>
    /// Midas: +X% zen from monsters.
    /// </summary>
    Midas = 91,

    /// <summary>
    /// Harvest: +X% experience.
    /// </summary>
    Harvest = 92,

    /// <summary>
    /// Merchant: +X% when selling to NPCs.
    /// </summary>
    Merchant = 93,

    /// <summary>
    /// Friendly smith: X% chance to repair this item for free.
    /// </summary>
    FriendlySmith = 94,

    /// <summary>
    /// Globetrotter: -X% warp cost.
    /// </summary>
    Globetrotter = 95,

    /// <summary>
    /// Potion saver: X% chance not to consume the potion.
    /// </summary>
    PotionSaver = 96,

    /// <summary>
    /// Bounty hunter: X% chance that a player killed in the Arena drops a box for you.
    /// </summary>
    BountyHunter = 97,

    /// <summary>
    /// Midas touch: X% chance that a monster drops an extra pile of zen.
    /// </summary>
    MidasTouch = 98,

    /// <summary>
    /// Blood sword: +X% damage; each hit costs you 2% HP.
    /// </summary>
    BloodSword = 99,

    /// <summary>
    /// Glass: +X% damage; -20% defense.
    /// </summary>
    Glass = 100,

    /// <summary>
    /// Gluttony: +X% maximum HP; -20 attack speed.
    /// </summary>
    Gluttony = 101,

    /// <summary>
    /// Greed: +X% zen; -10% damage.
    /// </summary>
    Greed = 102,

    /// <summary>
    /// Pact: +X% skill damage; -30% mana regeneration.
    /// </summary>
    Pact = 103,

    /// <summary>
    /// Cursed berserker: +X% damage; you take 15% more damage.
    /// </summary>
    CursedBerserker = 104,

    /// <summary>
    /// Brittle: +X% damage and +20% defense; the durability drops x3.
    /// </summary>
    Brittle = 105,

    /// <summary>
    /// Phantom: +X% defense rate; -30% damage.
    /// </summary>
    Phantom = 106,

    /// <summary>
    /// Dead weight: +X% defense; -30% movement speed.
    /// </summary>
    DeadWeight = 107,

    /// <summary>
    /// Vampire: You steal X% life per hit; no natural regeneration.
    /// </summary>
    Vampire = 108,

    /// <summary>
    /// Coward: +X% damage to monsters; -30% to players.
    /// </summary>
    Coward = 109,

    /// <summary>
    /// Bully: +X% damage to players; -30% to monsters.
    /// </summary>
    Bully = 110,

    /// <summary>
    /// Eclipse: +X% damage at night; -20% by day.
    /// </summary>
    Eclipse = 111,

    /// <summary>
    /// Fire weapon: +X fire damage.
    /// </summary>
    FireWeapon = 112,

    /// <summary>
    /// Ice weapon: +X ice damage.
    /// </summary>
    IceWeapon = 113,

    /// <summary>
    /// Lightning weapon: +X lightning damage.
    /// </summary>
    LightningWeapon = 114,

    /// <summary>
    /// Poison weapon: +X poison damage.
    /// </summary>
    PoisonWeapon = 115,

    /// <summary>
    /// Water weapon: +X water damage.
    /// </summary>
    WaterWeapon = 116,

    /// <summary>
    /// Fire mantle: +X fire resistance.
    /// </summary>
    FireMantle = 117,

    /// <summary>
    /// Ice mantle: +X ice resistance.
    /// </summary>
    IceMantle = 118,

    /// <summary>
    /// Lightning mantle: +X lightning resistance.
    /// </summary>
    LightningMantle = 119,

    /// <summary>
    /// Poison mantle: +X poison resistance.
    /// </summary>
    PoisonMantle = 120,

    /// <summary>
    /// Water mantle: +X water resistance.
    /// </summary>
    WaterMantle = 121,

    /// <summary>
    /// Fire falcon: The Raven gains +X% critical chance.
    /// </summary>
    FireFalcon = 122,

    /// <summary>
    /// Long lived: The pet lasts X% longer.
    /// </summary>
    LongLived = 123,

    /// <summary>
    /// War horse: The Dark Horse absorbs X% more damage.
    /// </summary>
    WarHorse = 124,

    /// <summary>
    /// Tamer: Summons with +X% HP and +25% defense.
    /// </summary>
    Tamer = 125,

    /// <summary>
    /// Alpha wolf: The Fenrir hits X% harder.
    /// </summary>
    AlphaWolf = 126,

    /// <summary>
    /// Mask: Transforms you into a monster while worn.
    /// </summary>
    Mask = 127,

    /// <summary>
    /// Chromatic: The item is dyed with a special color.
    /// </summary>
    Chromatic = 128,

    /// <summary>
    /// Iron skin: +X% defense.
    /// </summary>
    IronSkin = 129,

    /// <summary>
    /// Reflexes: +X% PvP defense rate.
    /// </summary>
    Reflexes = 130,

    /// <summary>
    /// Heart: +X% maximum HP.
    /// </summary>
    Heart = 131,

    /// <summary>
    /// Mind: +X% maximum mana.
    /// </summary>
    Mind = 132,

    /// <summary>
    /// Endurance: +X% maximum SD.
    /// </summary>
    Endurance = 133,

    /// <summary>
    /// Regeneration: +X% HP regeneration.
    /// </summary>
    Regeneration = 134,

    /// <summary>
    /// Flow: +X% mana regeneration.
    /// </summary>
    Flow = 135,

    /// <summary>
    /// Thrift: -X% mana cost.
    /// </summary>
    Thrift = 136,

    /// <summary>
    /// Breath: -X% AG cost.
    /// </summary>
    Breath = 137,

    /// <summary>
    /// Lightness: -X required strength.
    /// </summary>
    Lightness = 138,

    /// <summary>
    /// Dexterity: -X required agility.
    /// </summary>
    Dexterity = 139,

    /// <summary>
    /// Antidote: -X% poison damage taken.
    /// </summary>
    Antidote = 140,

    /// <summary>
    /// Sprinter: +X attack speed.
    /// </summary>
    Sprinter = 141,
}
