// <copyright file="AdminPanelSkin.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Skins;

/// <summary>
/// A skin of the admin panel.
/// </summary>
/// <param name="Id">The id of the skin, which is stored in the cookie and rendered as <c>data-skin</c> attribute.</param>
/// <param name="Name">The display name.</param>
/// <param name="Description">The optional description.</param>
/// <param name="Author">The optional author.</param>
/// <param name="Stylesheets">
/// The urls of the stylesheets, relative to the base path of the panel.
/// They are loaded after all other stylesheets of the panel, in this order.
/// </param>
/// <param name="IsBuiltIn">If set to <c>true</c>, the skin is part of the admin panel; otherwise it was loaded from the skins directory.</param>
public sealed record AdminPanelSkin(
    string Id,
    string Name,
    string? Description,
    string? Author,
    IReadOnlyList<string> Stylesheets,
    bool IsBuiltIn);
