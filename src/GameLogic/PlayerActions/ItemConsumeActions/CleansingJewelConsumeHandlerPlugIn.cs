// <copyright file="CleansingJewelConsumeHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.ItemRarities;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Consume handler for the jewel of cleansing, which removes the worst rarity.
/// </summary>
[Guid("62C3DE64-D271-4E64-B3E1-C36182A0F277")]
[PlugIn]
[Display(Name = nameof(PlugInResources.CleansingJewelConsumeHandlerPlugIn_Name), Description = nameof(PlugInResources.CleansingJewelConsumeHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
public class CleansingJewelConsumeHandlerPlugIn : EquipmentJewelConsumeHandlerPlugIn<EquipmentJewelConfiguration>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CleansingJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    public CleansingJewelConsumeHandlerPlugIn()
        : this(Rand.GetRandomizer())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CleansingJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    /// <param name="randomizer">The randomizer.</param>
    internal CleansingJewelConsumeHandlerPlugIn(IRandomizer randomizer)
        : base(randomizer)
    {
    }

    /// <inheritdoc />
    public override ItemIdentifier Key => ItemConstants.JewelOfCleansing;

    /// <inheritdoc />
    public override object CreateDefaultConfig() => new EquipmentJewelConfiguration();

    /// <inheritdoc />
    public override async ValueTask<bool> ConsumeItemAsync(Player player, Item item, Item? targetItem, FruitUsage fruitUsage)
    {
        var previousRarities = targetItem?.GetRarities() ?? [];
        var success = await base.ConsumeItemAsync(player, item, targetItem, fruitUsage).ConfigureAwait(false);
        foreach (var removed in previousRarities.Where(link => !targetItem!.ItemOptions.Contains(link)))
        {
            await player.PersistenceContext.DeleteAsync(removed).ConfigureAwait(false);
        }

        return success;
    }

    /// <inheritdoc />
    protected override bool CanBeUsedOn(Item item, EquipmentJewelConfiguration configuration) => item.GetRarities().Count > 0;

    /// <inheritdoc />
    protected override bool Apply(Player player, Item item, EquipmentJewelConfiguration configuration) => item.TryRemoveWorstRarity();
}
