// <copyright file="MysteryJewelConsumeHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic.ItemRarities;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Consume handler for the jewel of mystery, which adds a random rarity to an item which has less than two.
/// </summary>
[Guid("40A1BC42-B05F-4C42-91CF-A14F6E8D5055")]
[PlugIn]
[Display(Name = nameof(PlugInResources.MysteryJewelConsumeHandlerPlugIn_Name), Description = nameof(PlugInResources.MysteryJewelConsumeHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
public class MysteryJewelConsumeHandlerPlugIn : EquipmentJewelConsumeHandlerPlugIn<EquipmentJewelConfiguration>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MysteryJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    public MysteryJewelConsumeHandlerPlugIn()
        : this(Rand.GetRandomizer())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MysteryJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    /// <param name="randomizer">The randomizer.</param>
    internal MysteryJewelConsumeHandlerPlugIn(IRandomizer randomizer)
        : base(randomizer)
    {
    }

    /// <inheritdoc />
    public override ItemIdentifier Key => ItemConstants.JewelOfMystery;

    /// <inheritdoc />
    public override object CreateDefaultConfig() => new EquipmentJewelConfiguration();

    /// <inheritdoc />
    protected override bool CanBeUsedOn(Item item, EquipmentJewelConfiguration configuration)
        => item.GetRarities().Count < ItemRarityExtensions.MaximumRarities;

    /// <inheritdoc />
    protected override bool Apply(Player player, Item item, EquipmentJewelConfiguration configuration)
    {
        var options = player.GameContext.Configuration.ItemOptions
            .SelectMany(definition => definition.PossibleOptions)
            .Where(option => option.OptionType == ItemOptionTypes.Rarity);
        return item.TryAddRandomRarity(options, player.PersistenceContext, this.Randomizer);
    }
}
