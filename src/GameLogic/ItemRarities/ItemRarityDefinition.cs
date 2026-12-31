// <copyright file="ItemRarityDefinition.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

/// <summary>
/// The definition of a rarity.
/// </summary>
/// <param name="Kind">The kind of the rarity.</param>
/// <param name="MinimumTenths">The lowest value, in tenths. It's 0 together with the maximum when the rarity has no value.</param>
/// <param name="MaximumTenths">The highest value, in tenths.</param>
/// <param name="Weight">The default weight for the random selection.</param>
/// <param name="Targets">The kinds of items which can get the rarity.</param>
public sealed record ItemRarityDefinition(ItemRarityKind Kind, int MinimumTenths, int MaximumTenths, byte Weight, ItemRarityTargets Targets)
{
    /// <summary>
    /// The lowest roll.
    /// </summary>
    public const int MinimumRoll = 1;

    /// <summary>
    /// The highest roll.
    /// </summary>
    public const int MaximumRoll = 100;

    /// <summary>
    /// Gets a value indicating whether this rarity has no value which could be better or worse.
    /// </summary>
    public bool IsFixed => this.MaximumTenths == 0;

    /// <summary>
    /// Gets the value for the specified roll.
    /// The game client calculates the same, so both have to be changed together.
    /// </summary>
    /// <param name="roll">The roll, from <see cref="MinimumRoll"/> to <see cref="MaximumRoll"/>.</param>
    /// <returns>The value, or 1 when the rarity has no value.</returns>
    public float GetValue(int roll)
    {
        if (this.IsFixed)
        {
            return 1;
        }

        var position = Math.Clamp(roll, MinimumRoll, MaximumRoll) - MinimumRoll;
        var tenths = this.MinimumTenths + ((((this.MaximumTenths - this.MinimumTenths) * position) + 49) / (MaximumRoll - MinimumRoll));
        return tenths / 10f;
    }
}
