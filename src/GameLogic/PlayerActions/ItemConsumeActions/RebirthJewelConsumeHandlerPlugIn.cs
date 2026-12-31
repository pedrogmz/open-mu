// <copyright file="RebirthJewelConsumeHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

using System.Runtime.InteropServices;
using MUnique.OpenMU.GameLogic.ItemRarities;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Consume handler for the jewel of rebirth, which rolls the value of the worst rarity again.
/// </summary>
[Guid("51B2CD53-C160-4D53-A2D0-B25071F9E166")]
[PlugIn]
[Display(Name = nameof(PlugInResources.RebirthJewelConsumeHandlerPlugIn_Name), Description = nameof(PlugInResources.RebirthJewelConsumeHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
public class RebirthJewelConsumeHandlerPlugIn : EquipmentJewelConsumeHandlerPlugIn<EquipmentJewelConfiguration>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RebirthJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    public RebirthJewelConsumeHandlerPlugIn()
        : this(Rand.GetRandomizer())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RebirthJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    /// <param name="randomizer">The randomizer.</param>
    internal RebirthJewelConsumeHandlerPlugIn(IRandomizer randomizer)
        : base(randomizer)
    {
    }

    /// <inheritdoc />
    public override ItemIdentifier Key => ItemConstants.JewelOfRebirth;

    /// <inheritdoc />
    public override object CreateDefaultConfig() => new EquipmentJewelConfiguration();

    /// <inheritdoc />
    protected override bool CanBeUsedOn(Item item, EquipmentJewelConfiguration configuration)
        => item.GetRarities().Any(link => link.GetRarityDefinition() is { IsFixed: false });

    /// <inheritdoc />
    protected override bool Apply(Player player, Item item, EquipmentJewelConfiguration configuration) => item.TryRerollWorstRarity(this.Randomizer);
}
