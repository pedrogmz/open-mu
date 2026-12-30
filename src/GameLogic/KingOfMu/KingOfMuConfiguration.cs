// <copyright file="KingOfMuConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.KingOfMu;

using MUnique.OpenMU.GameLogic.PlugIns.PeriodicTasks;

/// <summary>
/// The configuration of the King of MU event.
/// </summary>
/// <remarks>
/// The times of the timetable are the ones of the first announcement.
/// The battle starts after the <see cref="PeriodicTaskConfiguration.PreStartMessageDelay"/>.
/// </remarks>
public class KingOfMuConfiguration : PeriodicTaskConfiguration
{
    /// <summary>
    /// Gets the default configuration: a battle at 22:00 for the throne in the church of Devias.
    /// </summary>
    public static KingOfMuConfiguration Default => new()
    {
        PreStartMessageDelay = TimeSpan.FromMinutes(5),
        TaskDuration = TimeSpan.FromMinutes(10),
        Timetable = [new TimeOnly(21, 55)],
        AllowedServerIds = [0],
    };

    /// <summary>
    /// Gets or sets the number of the map with the throne.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_MapNumber_Name), Order = 100)]
    public short MapNumber { get; set; } = 2;

    /// <summary>
    /// Gets or sets the x-coordinate of the throne.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_ThroneX_Name), Order = 101)]
    public byte ThroneX { get; set; } = 226;

    /// <summary>
    /// Gets or sets the y-coordinate of the throne.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_ThroneY_Name), Order = 102)]
    public byte ThroneY { get; set; } = 237;

    /// <summary>
    /// Gets or sets the distance to the throne in which a player can take and hold it.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_ThroneRange_Name), Description = nameof(PlugInResources.KingOfMuConfiguration_ThroneRange_Description), Order = 103)]
    public byte ThroneRange { get; set; } = 2;

    /// <summary>
    /// Gets or sets the distance to the throne in which the guilds fight each other without a player killer penalty.
    /// </summary>
    /// <remarks>The default covers the hall of the throne, so that nobody else on the map gets involved.</remarks>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_BattleRange_Name), Description = nameof(PlugInResources.KingOfMuConfiguration_BattleRange_Description), Order = 104)]
    public byte BattleRange { get; set; } = 15;

    /// <summary>
    /// Gets or sets the number of guild members which have to be online on the server to take the throne.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_MinimumGuildMembers_Name), Description = nameof(PlugInResources.KingOfMuConfiguration_MinimumGuildMembers_Description), Order = 105)]
    public int MinimumGuildMembers { get; set; } = 3;

    /// <summary>
    /// Gets or sets a value indicating whether the assistant master can take the throne, too.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_AssistantCanTakeThrone_Name), Order = 106)]
    public bool AssistantCanTakeThrone { get; set; } = true;

    /// <summary>
    /// Gets or sets the time which a member of the winning guild has to spend around the throne to get the guild reward.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_MinimumParticipation_Name), Description = nameof(PlugInResources.KingOfMuConfiguration_MinimumParticipation_Description), Order = 107)]
    public TimeSpan MinimumParticipation { get; set; } = TimeSpan.FromMinutes(2);

    /// <summary>
    /// Gets or sets the type of the rewarded coins.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_CoinType_Name), Order = 108)]
    public CashShopCoinType CoinType { get; set; } = CashShopCoinType.WCoinC;

    /// <summary>
    /// Gets or sets the coins for each participating member of the winning guild.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_GuildReward_Name), Order = 109)]
    public int GuildReward { get; set; } = 10;

    /// <summary>
    /// Gets or sets the coins for each of the kings which held the throne the longest.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_KingReward_Name), Order = 110)]
    public int KingReward { get; set; } = 5;

    /// <summary>
    /// Gets or sets the number of kings which are announced and rewarded.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.KingOfMuConfiguration_RewardedKings_Name), Order = 111)]
    public int RewardedKings { get; set; } = 3;
}
