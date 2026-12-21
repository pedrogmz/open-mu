// <copyright file="SkinController.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Skins;

using System.IO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

/// <summary>
/// A controller which stores the skin selection of the user and serves the files of the skins of the skins directory.
/// </summary>
/// <remarks>
/// Anonymous, because the login page is rendered with the skin, too.
/// </remarks>
[AllowAnonymous]
public class SkinController : Controller
{
    /// <summary>
    /// The name of the cookie which stores the selected skin.
    /// </summary>
    public const string CookieName = "OpenMU.AdminPanel.Skin";

    /// <summary>
    /// The route prefix of the files of the skins of the skins directory.
    /// </summary>
    public const string AssetRoutePrefix = "skins";

    /// <summary>
    /// The file types which a skin may contain: stylesheets, images and fonts.
    /// </summary>
    /// <remarks>
    /// SVG is not included, because a SVG file can contain scripts which would run on the origin of the panel when it's opened directly.
    /// </remarks>
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".css", ".png", ".jpg", ".jpeg", ".gif", ".webp", ".avif", ".woff", ".woff2", ".ttf", ".otf",
    };

    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    private readonly AdminPanelSkinProvider _skinProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="SkinController"/> class.
    /// </summary>
    /// <param name="skinProvider">The skin provider.</param>
    public SkinController(AdminPanelSkinProvider skinProvider)
    {
        this._skinProvider = skinProvider;
    }

    /// <summary>
    /// Stores the selected skin in the cookie and redirects to the specified uri, so the page is loaded with the stylesheets of the skin.
    /// </summary>
    /// <param name="skin">The id of the skin.</param>
    /// <param name="redirectUri">The local URI to redirect to; otherwise the user is sent to the application root.</param>
    /// <returns>A local redirect.</returns>
    [HttpGet("Skin/Set")]
    public IActionResult Set(string? skin, string? redirectUri)
    {
        if (this._skinProvider.IsUserSelectionAllowed
            && AdminPanelSkinProvider.IsValidId(skin)
            && this._skinProvider.GetSkins().Any(s => s.Id == skin))
        {
            this.Response.Cookies.Append(
                CookieName,
                skin!,
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                });
        }

        if (string.IsNullOrEmpty(redirectUri) || !this.Url.IsLocalUrl(redirectUri))
        {
            return this.LocalRedirect("~/");
        }

        return this.LocalRedirect(redirectUri);
    }

    /// <summary>
    /// Serves a file of a skin of the skins directory.
    /// </summary>
    /// <param name="skinId">The id of the skin.</param>
    /// <param name="path">The path of the file, relative to the directory of the skin.</param>
    /// <returns>The file, or not found.</returns>
    [HttpGet(AssetRoutePrefix + "/{skinId}/{**path}")]
    public IActionResult Asset(string skinId, string path)
    {
        if (!AdminPanelSkinProvider.IsValidId(skinId)
            || !AllowedExtensions.Contains(Path.GetExtension(path))
            || !ContentTypeProvider.TryGetContentType(path, out var contentType))
        {
            return this.NotFound();
        }

        var skinDirectory = Path.Combine(this._skinProvider.SkinsDirectory, skinId);
        if (!Directory.Exists(skinDirectory))
        {
            return this.NotFound();
        }

        // The file provider refuses paths which leave its root directory, e.g. with "..".
        using var fileProvider = new PhysicalFileProvider(skinDirectory);
        var file = fileProvider.GetFileInfo(path);
        if (!file.Exists || file.IsDirectory || file.PhysicalPath is null)
        {
            return this.NotFound();
        }

        this.Response.Headers.XContentTypeOptions = "nosniff";
        return this.PhysicalFile(file.PhysicalPath, contentType);
    }
}
