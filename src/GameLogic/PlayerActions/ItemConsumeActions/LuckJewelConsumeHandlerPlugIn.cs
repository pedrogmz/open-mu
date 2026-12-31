// <copyright file="LuckJewelConsumeHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Consume handler for the jewel of luck, which adds the luck option.
/// </summary>
[Guid("0D6B7F0E-7C1B-4E0E-9D8B-6D0B2A4F1C11")]
[PlugIn]
[Display(Name = nameof(PlugInResources.LuckJewelConsumeHandlerPlugIn_Name), Description = nameof(PlugInResources.LuckJewelConsumeHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
public class LuckJewelConsumeHandlerPlugIn : EquipmentJewelConsumeHandlerPlugIn<EquipmentJewelConfiguration>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LuckJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    public LuckJewelConsumeHandlerPlugIn()
        : this(Rand.GetRandomizer())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LuckJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    /// <param name="randomizer">The randomizer.</param>
    internal LuckJewelConsumeHandlerPlugIn(IRandomizer randomizer)
        : base(randomizer)
    {
    }

    /// <inheritdoc />
    public override ItemIdentifier Key => ItemConstants.JewelOfLuck;

    /// <inheritdoc />
    public override object CreateDefaultConfig() => new EquipmentJewelConfiguration();

    /// <inheritdoc />
    protected override bool CanBeUsedOn(Item item, EquipmentJewelConfiguration configuration)
        => GetLuckOption(item) is not null && item.ItemOptions.All(link => link.ItemOption?.OptionType != ItemOptionTypes.Luck);

    /// <inheritdoc />
    protected override bool Apply(Player player, Item item, EquipmentJewelConfiguration configuration)
    {
        var link = player.PersistenceContext.CreateNew<ItemOptionLink>();
        link.ItemOption = GetLuckOption(item);
        item.ItemOptions.Add(link);
        return true;
    }

    private static IncreasableItemOption? GetLuckOption(Item item)
        => item.Definition!.PossibleItemOptions.SelectMany(definition => definition.PossibleOptions).FirstOrDefault(option => option.OptionType == ItemOptionTypes.Luck);
}
