// <copyright file="UseOfficialItemNamesUpdatePlugIn.cs" company="MUnique">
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
/// This update gives items the names of the official season 22 client, where the configuration had others.
/// </summary>
/// <remarks>
/// The third cloak of the illusion knight (12,176) had the same name as the Cloak of Death (12,262), which is another item.
/// The resource keys keep the previous names, because configurations store them as the source of a name;
/// only the third cloak got a key of its own.
/// Names which were changed in the configuration are kept.
/// </remarks>
[PlugIn]
[Display(Name = nameof(PlugInResources.UseOfficialItemNamesUpdatePlugIn_Name), Description = nameof(PlugInResources.UseOfficialItemNamesUpdatePlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("B0C0F1D3-5B0E-4E0B-9C43-6C1E5C2B7A19")]
public class UseOfficialItemNamesUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The plug in name.
    /// </summary>
    internal const string PlugInName = "Use the Official Item Names";

    /// <summary>
    /// The plug in description.
    /// </summary>
    internal const string PlugInDescription = "Gives items and armor sets whose names differ from the official game client their official English names, e.g. Steel Cloak, Pitch Black Cloak and Cloak of Sacrifice for the cloaks of the Illusion Knight. Names which were changed in the configuration are kept.";

    /// <summary>
    /// The items with the neutral names they were initialized with, and the sources of their names.
    /// </summary>
    internal static readonly IReadOnlyList<(byte Group, short Number, string PreviousName, Expression<Func<string>> Name)> RenamedItems =
    [
        ((byte)ItemGroups.Swords, 3, "Katache", () => ItemNames.Katache),
        ((byte)ItemGroups.Swords, 14, "Lighting Sword", () => ItemNames.LightingSword),
        ((byte)ItemGroups.Swords, 26, "Flamberge", () => ItemNames.Flamberge),
        ((byte)ItemGroups.Swords, 28, "Imperial Sword", () => ItemNames.ImperialSword),
        ((byte)ItemGroups.Swords, 102, "Xeno Blade", () => ItemNames.XenoBlade),
        ((byte)ItemGroups.Axes, 6, "Nikkea Axe", () => ItemNames.NikkeaAxe),
        ((byte)ItemGroups.Scepters, 29, "El Hazard Mace", () => ItemNames.ElHazardMace),
        ((byte)ItemGroups.Scepters, 31, "Light Road Runic Mace", () => ItemNames.LightRoadRunicMace),
        ((byte)ItemGroups.Bows, 23, "Stinger Bow", () => ItemNames.StingerBow),
        ((byte)ItemGroups.Staff, 13, "Platina Staff", () => ItemNames.PlatinaStaff),
        ((byte)ItemGroups.Staff, 33, "Chromatic Staff", () => ItemNames.ChromaticStaff),
        ((byte)ItemGroups.Shields, 10, "Big Round Shield", () => ItemNames.BigRoundShield),
        ((byte)ItemGroups.Shields, 42, "El Hazard Shield", () => ItemNames.ElHazardShield),
        ((byte)ItemGroups.Helm, 19, "Divine Helm", () => ItemNames.DivineHelm),
        ((byte)ItemGroups.Armor, 19, "Divine Armor", () => ItemNames.DivineArmor),
        ((byte)ItemGroups.Pants, 19, "Divine Pants", () => ItemNames.DivinePants),
        ((byte)ItemGroups.Gloves, 19, "Divine Gloves", () => ItemNames.DivineGloves),
        ((byte)ItemGroups.Boots, 19, "Divine Boots", () => ItemNames.DivineBoots),
        ((byte)ItemGroups.Armor, 24, "Red Sprit Armor", () => ItemNames.RedSpritArmor),
        ((byte)ItemGroups.Helm, 50, "Faith Helm", () => ItemNames.FaithHelm),
        ((byte)ItemGroups.Armor, 50, "Faith Armor", () => ItemNames.FaithArmor),
        ((byte)ItemGroups.Pants, 50, "Faith Pants", () => ItemNames.FaithPants),
        ((byte)ItemGroups.Gloves, 50, "Faith Gloves", () => ItemNames.FaithGloves),
        ((byte)ItemGroups.Boots, 50, "Faith Boots", () => ItemNames.FaithBoots),
        ((byte)ItemGroups.Helm, 117, "Rune Spink Mask", () => ItemNames.RuneSpinkMask),
        ((byte)ItemGroups.Armor, 117, "Rune Spink Armor", () => ItemNames.RuneSpinkArmor),
        ((byte)ItemGroups.Pants, 117, "Rune Spink Pants", () => ItemNames.RuneSpinkPants),
        ((byte)ItemGroups.Gloves, 117, "Rune Spink Gloves", () => ItemNames.RuneSpinkGloves),
        ((byte)ItemGroups.Boots, 117, "Rune Spink Boots", () => ItemNames.RuneSpinkBoots),
        ((byte)ItemGroups.Helm, 119, "Kanaz Hood", () => ItemNames.KanazHood),
        ((byte)ItemGroups.Armor, 119, "Kanaz Armor", () => ItemNames.KanazArmor),
        ((byte)ItemGroups.Pants, 119, "Kanaz Pants", () => ItemNames.KanazPants),
        ((byte)ItemGroups.Gloves, 119, "Kanaz Gloves", () => ItemNames.KanazGloves),
        ((byte)ItemGroups.Boots, 119, "Kanaz Boots", () => ItemNames.KanazBoots),
        ((byte)ItemGroups.Helm, 121, "Rune Light Helmet", () => ItemNames.RuneLightHelmet),
        ((byte)ItemGroups.Armor, 121, "Rune Light Armor", () => ItemNames.RuneLightArmor),
        ((byte)ItemGroups.Pants, 121, "Rune Light Pants", () => ItemNames.RuneLightPants),
        ((byte)ItemGroups.Gloves, 121, "Rune Light Gloves", () => ItemNames.RuneLightGloves),
        ((byte)ItemGroups.Boots, 121, "Rune Light Boots", () => ItemNames.RuneLightBoots),
        ((byte)ItemGroups.Orbs, 173, "Iron Cloak", () => ItemNames.IronCloak),
        ((byte)ItemGroups.Orbs, 174, "Black Cloak", () => ItemNames.BlackCloak),
        ((byte)ItemGroups.Orbs, 176, "Cloak of Death", () => ItemNames.CloakOfSacrifice),
        ((byte)ItemGroups.Misc1, 12, "Pendant of Lighting", () => ItemNames.PendantOfLighting),
        ((byte)ItemGroups.Misc1, 67, "Pet Rudolf", () => ItemNames.PetRudolf),
    ];

    /// <summary>
    /// The additional options of the cloaks with the neutral names they were initialized with, and the sources of their names.
    /// </summary>
    internal static readonly IReadOnlyList<(short Number, string PreviousName, Expression<Func<string>> Name)> RenamedCloakOptions =
    [
        (173, "Iron Cloak Options", () => ItemOptionNames.IronCloakOptions),
        (174, "Black Cloak Options", () => ItemOptionNames.BlackCloakOptions),
        (176, "Cloak of Death Options", () => ItemOptionNames.CloakOfSacrificeOptions),
    ];

    /// <summary>
    /// The first word of the previous set names by set number, which the names of the set bonuses started with.
    /// </summary>
    internal static readonly IReadOnlyDictionary<short, string> PreviousSetBonusPrefixes = new Dictionary<short, string>
    {
        [19] = "Divine",
        [50] = "Faith",
        [119] = "Kanaz",
        [121] = "Rune",
    };

    private const byte WingsGroup = 12;

    /// <inheritdoc />
    public override string Name => PlugInName;

    /// <inheritdoc />
    public override string Description => PlugInDescription;

    /// <inheritdoc />
    public override string DataInitializationKey => VersionSeasonSix.DataInitialization.Id;

    /// <inheritdoc />
    public override bool IsMandatory => false;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2027, 1, 2, 14, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        foreach (var renamed in RenamedItems)
        {
            if (FindItem(gameConfiguration, renamed.Group, renamed.Number) is { } item
                && item.Name.ValueInNeutralLanguage == renamed.PreviousName)
            {
                item.Name = LocalizedString.FromResource(renamed.Name);
            }
        }

        foreach (var renamed in RenamedCloakOptions)
        {
            if (FindItem(gameConfiguration, WingsGroup, renamed.Number)?.PossibleItemOptions
                    .FirstOrDefault(option => option.Name.ValueInNeutralLanguage == renamed.PreviousName) is { } options)
            {
                options.Name = LocalizedString.FromResource(renamed.Name);
            }
        }

        foreach (var set in gameConfiguration.ItemSetGroups)
        {
            RenameSetBonus(set);
        }

        return ValueTask.CompletedTask;
    }

    private static ItemDefinition? FindItem(GameConfiguration gameConfiguration, byte group, short number)
    {
        return gameConfiguration.Items.FirstOrDefault(item => item.Group == group && item.Number == number);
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
