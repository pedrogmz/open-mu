// <copyright file="SelectableSkin.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.Shared.Components;

/// <summary>
/// A skin which can be selected in the <see cref="ThemeSelector"/>.
/// </summary>
/// <param name="Id">The id of the skin.</param>
/// <param name="Name">The display name of the skin.</param>
public sealed record SelectableSkin(string Id, string Name);
