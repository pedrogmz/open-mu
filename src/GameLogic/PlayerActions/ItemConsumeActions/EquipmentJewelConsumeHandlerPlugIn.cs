// <copyright file="EquipmentJewelConsumeHandlerPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;

using MUnique.OpenMU.GameLogic.ItemRarities;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Base class for the jewels which are used on a piece of equipment and either work or not.
/// </summary>
/// <typeparam name="TConfig">The type of the configuration.</typeparam>
public abstract class EquipmentJewelConsumeHandlerPlugIn<TConfig> : ItemModifyConsumeHandlerPlugIn, ISupportCustomConfiguration<TConfig>, ISupportDefaultCustomConfiguration
    where TConfig : EquipmentJewelConfiguration
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EquipmentJewelConsumeHandlerPlugIn{TConfig}"/> class.
    /// </summary>
    /// <param name="randomizer">The randomizer.</param>
    protected EquipmentJewelConsumeHandlerPlugIn(IRandomizer randomizer)
    {
        this.Randomizer = randomizer;
    }

    /// <inheritdoc />
    public TConfig? Configuration { get; set; }

    /// <summary>
    /// Gets the randomizer.
    /// </summary>
    protected IRandomizer Randomizer { get; }

    /// <inheritdoc />
    public abstract object CreateDefaultConfig();

    /// <inheritdoc />
    protected override bool ModifyItem(Player player, Item item)
    {
        this.Configuration ??= (TConfig)this.CreateDefaultConfig();
        if (item.GetRarityTarget() == ItemRarityTargets.None || !this.CanBeUsedOn(item, this.Configuration))
        {
            return false;
        }

        if (this.Randomizer.NextRandomBool(Math.Min(100, this.Configuration.SuccessRatePercentage + this.GetRarityChanceBonus(item))))
        {
            return this.Apply(player, item, this.Configuration);
        }

        // It failed, but the jewel is used up.
        return true;
    }

    /// <inheritdoc />
    protected sealed override bool ModifyItem(Item item, IContext persistenceContext)
        => throw new NotSupportedException("The jewel can only be used by a player.");

    /// <summary>
    /// Determines whether the jewel can be used on the item.
    /// </summary>
    /// <param name="item">The piece of equipment.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns><see langword="true"/> when it can be used.</returns>
    protected abstract bool CanBeUsedOn(Item item, TConfig configuration);

    /// <summary>
    /// Applies the jewel to the item.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="item">The piece of equipment.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns><see langword="true"/> when the item was changed; <see langword="false"/> when the jewel isn't used up.</returns>
    protected abstract bool Apply(Player player, Item item, TConfig configuration);
}
