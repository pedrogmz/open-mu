// <copyright file="SocketJewelConsumeHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

using System.Runtime.InteropServices;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Consume handler for the jewel of socket, which adds an empty socket to any piece of equipment.
/// </summary>
[Guid("2F8D9B20-9E3D-4A20-9FAD-8F2D4C6B3E33")]
[PlugIn]
[Display(Name = nameof(PlugInResources.SocketJewelConsumeHandlerPlugIn_Name), Description = nameof(PlugInResources.SocketJewelConsumeHandlerPlugIn_Description), ResourceType = typeof(PlugInResources))]
public class SocketJewelConsumeHandlerPlugIn : EquipmentJewelConsumeHandlerPlugIn<EquipmentJewelWithLimitConfiguration>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SocketJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    public SocketJewelConsumeHandlerPlugIn()
        : this(Rand.GetRandomizer())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SocketJewelConsumeHandlerPlugIn"/> class.
    /// </summary>
    /// <param name="randomizer">The randomizer.</param>
    internal SocketJewelConsumeHandlerPlugIn(IRandomizer randomizer)
        : base(randomizer)
    {
    }

    /// <inheritdoc />
    public override ItemIdentifier Key => ItemConstants.JewelOfSocket;

    /// <inheritdoc />
    public override object CreateDefaultConfig() => new EquipmentJewelWithLimitConfiguration { MaximumCount = MaximumSockets };

    /// <summary>
    /// The highest number of sockets which the game client supports.
    /// </summary>
    private const int MaximumSockets = 5;

    /// <inheritdoc />
    protected override bool CanBeUsedOn(Item item, EquipmentJewelWithLimitConfiguration configuration)
        => item.SocketCount < Math.Min(MaximumSockets, configuration.MaximumCount);

    /// <inheritdoc />
    protected override bool Apply(Player player, Item item, EquipmentJewelWithLimitConfiguration configuration)
    {
        item.SocketCount++;
        return true;
    }
}
