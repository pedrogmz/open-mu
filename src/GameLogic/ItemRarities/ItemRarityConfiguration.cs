// <copyright file="ItemRarityConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

/// <summary>
/// The configuration of the effects of the item rarities.
/// </summary>
public class ItemRarityConfiguration
{
    private Tuple<string, HashSet<int>>? _parsedBossNumbers;

    /// <summary>
    /// Gets or sets the highest chance, in percent, which the same rarity can reach by wearing it on several items.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_MaximumChancePercentage_Name), Description = nameof(PlugInResources.ItemRarityConfiguration_MaximumChancePercentage_Description))]
    public int MaximumChancePercentage { get; set; } = 30;

    /// <summary>
    /// Gets or sets the time which has to pass until the same rarity can trigger again against monsters.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_MonsterCooldown_Name))]
    public TimeSpan MonsterCooldown { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Gets or sets the time which has to pass until the same rarity can trigger again against players.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_PlayerCooldown_Name))]
    public TimeSpan PlayerCooldown { get; set; } = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Gets or sets how long freezing, stunning, sleeping and similar effects last on players, in percent of the usual duration.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_PlayerEffectDurationPercentage_Name), Description = nameof(PlugInResources.ItemRarityConfiguration_PlayerEffectDurationPercentage_Description))]
    public int PlayerEffectDurationPercentage { get; set; } = 60;

    /// <summary>
    /// Gets or sets the cooldown of the Phoenix rarity.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_PhoenixCooldown_Name))]
    public TimeSpan PhoenixCooldown { get; set; } = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Gets or sets the cooldown of the Sudden Berserk rarity.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_SuddenBerserkCooldown_Name))]
    public TimeSpan SuddenBerserkCooldown { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Gets or sets the numbers of the monsters which count as bosses. They can't be killed at once, frozen, stunned or put to sleep.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_BossNumbers_Name), Description = nameof(PlugInResources.ItemRarityConfiguration_BossNumbers_Description))]
    public string BossNumbers { get; set; } = "18,25,38,43,44,49,53,54,59,66,67,77,78,79,80,81,82,83,135,161,181,189,197,267,275,295,309,338,340,349,361,362,363,364,459,493,494,495,496,497,498,499,500,501,502,504,505,506,507,508,509,561";

    /// <summary>
    /// Gets or sets the number of the arena map.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_ArenaMapNumber_Name))]
    public short ArenaMapNumber { get; set; } = 6;

    /// <summary>
    /// Gets or sets the group of the box which the Bounty Hunter rarity drops.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_BountyItemGroup_Name))]
    public byte BountyItemGroup { get; set; } = 14;

    /// <summary>
    /// Gets or sets the number of the box which the Bounty Hunter rarity drops.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_BountyItemNumber_Name))]
    public short BountyItemNumber { get; set; } = 11;

    /// <summary>
    /// Gets or sets the level of the box which the Bounty Hunter rarity drops.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_BountyItemLevel_Name))]
    public byte BountyItemLevel { get; set; }

    /// <summary>
    /// Gets or sets the time which has to pass until the same victim can drop a box again.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.ItemRarityConfiguration_BountyVictimCooldown_Name))]
    public TimeSpan BountyVictimCooldown { get; set; } = TimeSpan.FromMinutes(30);

    /// <summary>
    /// Determines whether the monster with the number is a boss.
    /// </summary>
    /// <param name="monsterNumber">The number of the monster.</param>
    /// <returns><see langword="true"/> when it is a boss.</returns>
    public bool IsBoss(int monsterNumber)
    {
        var text = this.BossNumbers ?? string.Empty;
        var parsed = this._parsedBossNumbers;
        if (parsed is null || parsed.Item1 != text)
        {
            var numbers = new HashSet<int>();
            foreach (var part in text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(part, out var number))
                {
                    numbers.Add(number);
                }
            }

            parsed = Tuple.Create(text, numbers);
            this._parsedBossNumbers = parsed;
        }

        return parsed.Item2.Contains(monsterNumber);
    }
}
