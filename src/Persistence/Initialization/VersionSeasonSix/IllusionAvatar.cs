// <copyright file="IllusionAvatar.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;

using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.Skills;

/// <summary>
/// The copy of the player which the Illusion Avatar skill summons, as in season 22.
/// </summary>
internal static class IllusionAvatar
{
    /// <summary>
    /// The number of the monster.
    /// </summary>
    public const short MonsterNumber = 918;

    /// <summary>
    /// The additional attack range by the level of the master skill: one tile at the last level.
    /// </summary>
    public const string AttackRangeFormula = "level / 10";

    /// <summary>
    /// Creates the monster. Its damage and its life come from the player.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration, which already contains the skills.</param>
    public static void CreateMonster(IContext context, GameConfiguration gameConfiguration)
    {
        var monster = context.CreateNew<MonsterDefinition>();
        gameConfiguration.Monsters.Add(monster);
        monster.Number = MonsterNumber;
        monster.Designation = LocalizedString.FromResource(() => MonsterNames.IllusionAvatar);
        monster.MoveRange = 8;
        monster.AttackRange = 6;
        monster.ViewRange = 8;
        monster.MoveDelay = TimeSpan.FromMilliseconds(100);

        // The attack speed in season 22 is 150 ms, but its monsters act only every 500 ms.
        monster.AttackDelay = TimeSpan.FromMilliseconds(500);
        monster.RespawnDelay = TimeSpan.FromSeconds(100);
        monster.Attribute = 2;
        monster.AttackSkill = gameConfiguration.Skills.FirstOrDefault(skill => skill.Number == (short)SkillNumber.ChargeSlash);
        var attributes = new Dictionary<AttributeDefinition, float>
        {
            { Stats.Level, 1 },
            { Stats.MaximumHealth, 60000 },
            { Stats.DefenseBase, 1000 },
            { Stats.AttackRatePvm, 5000 },
            { Stats.DefenseRatePvm, 1000 },
            { Stats.PoisonResistance, 6 },
            { Stats.LightningResistance, 6 },
            { Stats.FireResistance, 6 },
        };

        monster.AddAttributes(attributes, context, gameConfiguration);
        monster.SetGuid(monster.Number);
    }
}
