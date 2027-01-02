// <copyright file="ItemFeature.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Components.ItemDefinitions;

using MUnique.OpenMU.DataModel.Configuration.Items;

/// <summary>
/// A feature of an <see cref="ItemDefinition"/> by which the list can be filtered.
/// </summary>
public enum ItemFeature
{
    /// <summary>
    /// The item can have sockets.
    /// </summary>
    Sockets,

    /// <summary>
    /// The item is part of an ancient set.
    /// </summary>
    Ancient,

    /// <summary>
    /// The item has or teaches a skill.
    /// </summary>
    Skill,

    /// <summary>
    /// The item is ammunition.
    /// </summary>
    Ammunition,
}
