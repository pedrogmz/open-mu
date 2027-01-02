// <copyright file="AlignItemNamesWithClientPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.Updates;

using System.Linq.Expressions;
using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.Items;
using MUnique.OpenMU.Persistence.Initialization.Properties;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// This update gives the armor sets of the summoner, the rage fighter and the set 51 of the dark lord, and three weapons,
/// the English names of the game client.
/// </summary>
/// <remarks>
/// The sets were initialized with other names, e.g. "Mistery" instead of "Violent Wind" for the set 39.
/// The update also renames the defense bonuses of these sets, which are named after them.
/// The resource keys keep the previous names, because configurations store them as the source of a name.
/// Names which were changed in the configuration are kept.
/// </remarks>
[PlugIn]
[Display(Name = nameof(PlugInResources.AlignItemNamesWithClientPlugIn_Name), Description = nameof(PlugInResources.AlignItemNamesWithClientPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("7CA5F4A8-0FB4-4B2E-9ACC-23CF336EEBE2")]
public class AlignItemNamesWithClientPlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Align Item Names with the Client";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Gives the armor sets 39, 42, 43, 44 (Summoner), 51 (Dark Lord) and 59, 60, 61 (Rage Fighter), their set bonuses, and the Mystery Stick, the Book of Samut and the Holy Storm Claws the English names of the game client. Names which were changed in the configuration are kept.";

    /// <summary>
    /// The items with the neutral names they were initialized with, and the sources of their names.
    /// </summary>
    internal static readonly IReadOnlyList<(byte Group, short Number, string PreviousName, Expression<Func<string>> Name)> RenamedItems =
    [
        ((byte)ItemGroups.Helm, 39, "Mistery Helm", () => ItemNames.MisteryHelm),
        ((byte)ItemGroups.Armor, 39, "Mistery Armor", () => ItemNames.MisteryArmor),
        ((byte)ItemGroups.Pants, 39, "Mistery Pants", () => ItemNames.MisteryPants),
        ((byte)ItemGroups.Gloves, 39, "Mistery Gloves", () => ItemNames.MisteryGloves),
        ((byte)ItemGroups.Boots, 39, "Mistery Boots", () => ItemNames.MisteryBoots),
        ((byte)ItemGroups.Helm, 42, "Black Rose Helm", () => ItemNames.BlackRoseHelm),
        ((byte)ItemGroups.Armor, 42, "Black Rose Armor", () => ItemNames.BlackRoseArmor),
        ((byte)ItemGroups.Pants, 42, "Black Rose Pants", () => ItemNames.BlackRosePants),
        ((byte)ItemGroups.Gloves, 42, "Black Rose Gloves", () => ItemNames.BlackRoseGloves),
        ((byte)ItemGroups.Boots, 42, "Black Rose Boots", () => ItemNames.BlackRoseBoots),
        ((byte)ItemGroups.Helm, 43, "Aura Helm", () => ItemNames.AuraHelm),
        ((byte)ItemGroups.Armor, 43, "Aura Armor", () => ItemNames.AuraArmor),
        ((byte)ItemGroups.Pants, 43, "Aura Pants", () => ItemNames.AuraPants),
        ((byte)ItemGroups.Gloves, 43, "Aura Gloves", () => ItemNames.AuraGloves),
        ((byte)ItemGroups.Boots, 43, "Aura Boots", () => ItemNames.AuraBoots),
        ((byte)ItemGroups.Helm, 44, "Lilium Helm", () => ItemNames.LiliumHelm),
        ((byte)ItemGroups.Armor, 44, "Lilium Armor", () => ItemNames.LiliumArmor),
        ((byte)ItemGroups.Pants, 44, "Lilium Pants", () => ItemNames.LiliumPants),
        ((byte)ItemGroups.Gloves, 44, "Lilium Gloves", () => ItemNames.LiliumGloves),
        ((byte)ItemGroups.Boots, 44, "Lilium Boots", () => ItemNames.LiliumBoots),
        ((byte)ItemGroups.Helm, 51, "Paewang Mask", () => ItemNames.PaewangMask),
        ((byte)ItemGroups.Armor, 51, "Paewang Armor", () => ItemNames.PaewangArmor),
        ((byte)ItemGroups.Pants, 51, "Paewang Pants", () => ItemNames.PaewangPants),
        ((byte)ItemGroups.Gloves, 51, "Paewang Gloves", () => ItemNames.PaewangGloves),
        ((byte)ItemGroups.Boots, 51, "Phaewang Boots", () => ItemNames.PhaewangBoots),
        ((byte)ItemGroups.Helm, 59, "Sacred Helm", () => ItemNames.SacredHelm),
        ((byte)ItemGroups.Armor, 59, "Sacred Armor", () => ItemNames.SacredArmor),
        ((byte)ItemGroups.Pants, 59, "Sacred Pants", () => ItemNames.SacredPants),
        ((byte)ItemGroups.Boots, 59, "Sacred Boots", () => ItemNames.SacredBoots),
        ((byte)ItemGroups.Helm, 60, "Storm Hard Helm", () => ItemNames.StormHardHelm),
        ((byte)ItemGroups.Armor, 60, "Storm Hard Armor", () => ItemNames.StormHardArmor),
        ((byte)ItemGroups.Pants, 60, "Storm Hard Pants", () => ItemNames.StormHardPants),
        ((byte)ItemGroups.Boots, 60, "Storm Hard Boots", () => ItemNames.StormHardBoots),
        ((byte)ItemGroups.Helm, 61, "Piercing Helm", () => ItemNames.PiercingHelm),
        ((byte)ItemGroups.Armor, 61, "Piercing Armor", () => ItemNames.PiercingArmor),
        ((byte)ItemGroups.Pants, 61, "Piercing Pants", () => ItemNames.PiercingPants),
        ((byte)ItemGroups.Boots, 61, "Piercing Boots", () => ItemNames.PiercingBoots),
        ((byte)ItemGroups.Swords, 33, "Storm Hard Glove", () => ItemNames.StormHardGlove),
        ((byte)ItemGroups.Staff, 14, "Mistery Stick", () => ItemNames.MisteryStick),
        ((byte)ItemGroups.Staff, 21, "Book of Sahamutt", () => ItemNames.BookOfSahamutt),
    ];

    /// <summary>
    /// The first word of the previous set names by set number, which the names of the set bonuses started with.
    /// </summary>
    internal static readonly IReadOnlyDictionary<short, string> PreviousSetBonusPrefixes = new Dictionary<short, string>
    {
        [39] = "Mistery",
        [42] = "Black",
        [43] = "Aura",
        [44] = "Lilium",
        [51] = "Paewang",
        [59] = "Sacred",
        [60] = "Storm",
        [61] = "Piercing",
    };

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => false;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2027, 1, 2, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        foreach (var renamed in RenamedItems)
        {
            if (gameConfiguration.Items.FirstOrDefault(item => item.Group == renamed.Group && item.Number == renamed.Number) is { } item
                && item.Name.ValueInNeutralLanguage == renamed.PreviousName)
            {
                item.Name = LocalizedString.FromResource(renamed.Name);
            }
        }

        foreach (var set in gameConfiguration.ItemSetGroups)
        {
            RenameSetBonus(set);
        }

        return ValueTask.CompletedTask;
    }

    private static void RenameSetBonus(ItemSetGroup set)
    {
        var pieces = set.Items
            .Select(item => item.ItemDefinition)
            .OfType<ItemDefinition>()
            .OrderBy(item => item.Group)
            .ToList();
        if (pieces.Count == 0
            || !PreviousSetBonusPrefixes.TryGetValue(pieces[0].Number, out var previousPrefix)
            || pieces.Any(item => item.Number != pieces[0].Number || item.Group is < (byte)ItemGroups.Helm or > (byte)ItemGroups.Boots))
        {
            return;
        }

        byte? level = set.SetLevel > 0 ? (byte)set.SetLevel : null;
        var previousName = level is { } setLevel
            ? $"{previousPrefix} Defense Bonus (Level {setLevel})"
            : previousPrefix + " Defense Rate Bonus";
        if (set.Name.ValueInNeutralLanguage == previousName)
        {
            set.Name = ArmorInitializerBase.GetSetName(pieces, level);
        }
    }
}
