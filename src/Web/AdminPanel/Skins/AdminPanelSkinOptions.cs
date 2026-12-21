// <copyright file="AdminPanelSkinOptions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Skins;

/// <summary>
/// The configuration of the skins of the admin panel.
/// </summary>
/// <remarks>
/// A skin changes the look of the panel (shapes, spacing, colors), independent of the light, dark or automatic color mode.
/// </remarks>
public class AdminPanelSkinOptions
{
    /// <summary>
    /// Gets the name of the configuration section.
    /// </summary>
    public static string SectionName => "AdminPanel:Skins";

    /// <summary>
    /// Gets or sets the id of the skin which is used when the user didn't select one.
    /// </summary>
    public string Default { get; set; } = AdminPanelSkinProvider.DefaultSkinId;

    /// <summary>
    /// Gets or sets a value indicating whether each user can select another skin for itself.
    /// </summary>
    public bool AllowUserSelection { get; set; } = true;

    /// <summary>
    /// Gets or sets the directory which contains additional skins, one sub directory per skin.
    /// A relative path is relative to the working directory of the server.
    /// </summary>
    public string Directory { get; set; } = "skins";
}
