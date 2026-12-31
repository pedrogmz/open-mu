// <copyright file="ItemRarityTargets.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.ItemRarities;

/// <summary>
/// The kinds of items which can get a rarity.
/// </summary>
[Flags]
public enum ItemRarityTargets
{
    /// <summary>
    /// No item at all.
    /// </summary>
    None = 0,

    /// <summary>
    /// The weapons, without ammunition.
    /// </summary>
    Weapon = 1,

    /// <summary>
    /// Helms, armors, pants, gloves and boots.
    /// </summary>
    Armor = 2,

    /// <summary>
    /// The shields.
    /// </summary>
    Shield = 4,

    /// <summary>
    /// The wings and capes.
    /// </summary>
    Wings = 8,

    /// <summary>
    /// The rings and pendants.
    /// </summary>
    Jewelry = 16,

    /// <summary>
    /// The pets and mounts, including the dark raven.
    /// </summary>
    Pet = 32,

    /// <summary>
    /// Every kind of equipment.
    /// </summary>
    Any = Weapon | Armor | Shield | Wings | Jewelry | Pet,
}
