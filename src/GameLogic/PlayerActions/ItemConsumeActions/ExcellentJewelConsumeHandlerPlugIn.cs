// <copyright file="ExcellentJewelConsumeHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Consume handler for the jewel of excellent, which adds a missing excellent option. On wings, it adds a missing wing option.
/// </summary>
[Guid("1E7C8A1F-8D2C-4F1F-8E9C-7E1C3B5A2D22")]
[PlugIn]
[Display(Name = nameof(PlugInResources.ExcellentJewelConsumeHandlerPlugIn_Name), Description = nameof(PlugInResources.ExcellentJewelConsumeHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
public class ExcellentJewelConsumeHandlerPlugIn : EquipmentJewelConsumeHandlerPlugIn<EquipmentJewelWithLimitConfiguration>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExcellentJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    public ExcellentJewelConsumeHandlerPlugIn()
        : this(Rand.GetRandomizer())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExcellentJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    /// <param name="randomizer">The randomizer.</param>
    internal ExcellentJewelConsumeHandlerPlugIn(IRandomizer randomizer)
        : base(randomizer)
    {
    }

    /// <inheritdoc />
    public override ItemIdentifier Key => ItemConstants.JewelOfExcellent;

    /// <inheritdoc />
    public override object CreateDefaultConfig() => new EquipmentJewelWithLimitConfiguration { MaximumCount = 6 };

    /// <inheritdoc />
    protected override bool CanBeUsedOn(Item item, EquipmentJewelWithLimitConfiguration configuration)
        => item.ItemOptions.Count(link => IsExcellentOption(link.ItemOption)) < configuration.MaximumCount && GetMissingOptions(item).Any();

    /// <inheritdoc />
    protected override bool Apply(Player player, Item item, EquipmentJewelWithLimitConfiguration configuration)
    {
        var missingOptions = GetMissingOptions(item).ToList();
        var link = player.PersistenceContext.CreateNew<ItemOptionLink>();
        link.ItemOption = missingOptions[this.Randomizer.NextInt(0, missingOptions.Count)];
        item.ItemOptions.Add(link);
        return true;
    }

    private static bool IsExcellentOption(ItemOption? option)
        => option?.OptionType == ItemOptionTypes.Excellent || option?.OptionType == ItemOptionTypes.Wing;

    private static IEnumerable<IncreasableItemOption> GetMissingOptions(Item item)
        => item.Definition!.PossibleItemOptions
            .SelectMany(definition => definition.PossibleOptions)
            .Where(option => IsExcellentOption(option) && item.ItemOptions.All(link => link.ItemOption != option));
}
