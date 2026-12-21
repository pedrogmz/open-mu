// <copyright file="AdminPanelSkinProvider.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Skins;

using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MUnique.OpenMU.Web.AdminPanel.Properties;

/// <summary>
/// Provides the skins of the admin panel: the built-in ones and the ones of the skins directory.
/// </summary>
/// <remarks>
/// A skin of the skins directory is a sub directory with a <c>skin.json</c> manifest, e.g.:
/// <code>
/// {
///   "name": "My skin",
///   "description": "Glass, but in blue",
///   "author": "Me",
///   "base": "glass",
///   "stylesheets": [ "skin.css" ]
/// }
/// </code>
/// The name of the directory is the id of the skin. With <c>base</c>, the stylesheets of another skin are loaded first,
/// so a skin can just override a few design tokens of it.
/// The directory is scanned again after a few seconds, so skins can be added or changed without restarting the server.
/// </remarks>
public sealed partial class AdminPanelSkinProvider
{
    /// <summary>
    /// The id of the default skin, which is the plain look of the panel without any additional stylesheet.
    /// </summary>
    public const string DefaultSkinId = "default";

    /// <summary>
    /// The id of the built-in glass skin.
    /// </summary>
    public const string GlassSkinId = "glass";

    /// <summary>
    /// The file name of the manifest of a skin of the skins directory.
    /// </summary>
    public const string ManifestFileName = "skin.json";

    private const int MaxBaseDepth = 8;

    private static readonly TimeSpan RescanInterval = TimeSpan.FromSeconds(5);

    private static readonly string BuiltInPrefix = $"_content/{typeof(AdminPanelSkinProvider).Assembly.GetName().Name}/skins";

    private static readonly JsonSerializerOptions ManifestSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly IOptionsMonitor<AdminPanelSkinOptions> _options;
    private readonly ILogger<AdminPanelSkinProvider> _logger;
    private readonly System.Threading.Lock _scanLock = new();

    /// <summary>
    /// The problems of the skins directory which were already logged, so they are not logged again on each scan.
    /// </summary>
    private readonly HashSet<string> _reportedProblems = [];

    private IReadOnlyList<AdminPanelSkin> _directorySkins = [];
    private DateTime _nextScan = DateTime.MinValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminPanelSkinProvider"/> class.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="logger">The logger.</param>
    public AdminPanelSkinProvider(IOptionsMonitor<AdminPanelSkinOptions> options, ILogger<AdminPanelSkinProvider> logger)
    {
        this._options = options;
        this._logger = logger;
    }

    /// <summary>
    /// Gets a value indicating whether each user can select another skin for itself.
    /// </summary>
    public bool IsUserSelectionAllowed => this._options.CurrentValue.AllowUserSelection;

    /// <summary>
    /// Gets the full path of the skins directory.
    /// </summary>
    public string SkinsDirectory => Path.GetFullPath(this._options.CurrentValue.Directory, Directory.GetCurrentDirectory());

    /// <summary>
    /// Determines whether the specified id is a valid id of a skin.
    /// It's also the rule for the names of the sub directories of the skins directory.
    /// </summary>
    /// <param name="skinId">The skin id.</param>
    /// <returns><c>true</c>, if the id is valid.</returns>
    public static bool IsValidId(string? skinId) => skinId is not null && SkinIdRegex().IsMatch(skinId);

    /// <summary>
    /// Gets all available skins, the built-in ones first.
    /// </summary>
    /// <returns>The available skins.</returns>
    public IReadOnlyList<AdminPanelSkin> GetSkins()
    {
        return [.. GetBuiltInSkins(), .. this.GetDirectorySkins()];
    }

    /// <summary>
    /// Gets the skin which should be used.
    /// </summary>
    /// <param name="userSkinId">The id of the skin which the user selected, e.g. from its cookie.</param>
    /// <returns>
    /// The skin of the user, if user selection is allowed and the skin exists;
    /// otherwise the configured default skin, if it exists; otherwise the plain default skin.
    /// </returns>
    public AdminPanelSkin Resolve(string? userSkinId)
    {
        var skins = this.GetSkins();
        if (this.IsUserSelectionAllowed && Find(skins, userSkinId) is { } userSkin)
        {
            return userSkin;
        }

        return Find(skins, this._options.CurrentValue.Default) ?? Find(skins, DefaultSkinId)!;
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9_-]{0,63}$")]
    private static partial Regex SkinIdRegex();

    [GeneratedRegex(@"^[A-Za-z0-9_-]+(/[A-Za-z0-9_-]+)*\.css$")]
    private static partial Regex StylesheetPathRegex();

    private static AdminPanelSkin? Find(IReadOnlyList<AdminPanelSkin> skins, string? skinId)
    {
        return skinId is null ? null : skins.FirstOrDefault(skin => skin.Id == skinId);
    }

    private static IEnumerable<AdminPanelSkin> GetBuiltInSkins()
    {
        // Created on each call, so the names follow the culture of the current request.
        yield return new AdminPanelSkin(DefaultSkinId, Resources.SkinDefault, Resources.SkinDefaultDescription, null, [], true);
        yield return new AdminPanelSkin(
            GlassSkinId,
            Resources.SkinGlass,
            Resources.SkinGlassDescription,
            null,
            [$"{BuiltInPrefix}/{GlassSkinId}/tokens.css", $"{BuiltInPrefix}/{GlassSkinId}/skin.css"],
            true);
    }

    private IReadOnlyList<AdminPanelSkin> GetDirectorySkins()
    {
        lock (this._scanLock)
        {
            if (DateTime.UtcNow >= this._nextScan)
            {
                this._directorySkins = this.ScanDirectory();
                this._nextScan = DateTime.UtcNow + RescanInterval;
            }

            return this._directorySkins;
        }
    }

    private IReadOnlyList<AdminPanelSkin> ScanDirectory()
    {
        var directory = this.SkinsDirectory;
        if (!Directory.Exists(directory))
        {
            return [];
        }

        var manifests = new Dictionary<string, SkinManifest>();
        try
        {
            foreach (var skinDirectory in Directory.EnumerateDirectories(directory).Order(StringComparer.Ordinal))
            {
                var skinId = Path.GetFileName(skinDirectory);
                if (!IsValidId(skinId) || GetBuiltInSkins().Any(skin => skin.Id == skinId))
                {
                    if (this._reportedProblems.Add($"id:{skinDirectory}"))
                    {
                        this._logger.LogWarning("Skipped skin directory '{SkinDirectory}': its name is not a valid skin id or the id of a built-in skin.", skinDirectory);
                    }

                    continue;
                }

                if (this.ReadManifest(skinDirectory) is { } manifest)
                {
                    manifests[skinId] = manifest;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            this._logger.LogWarning(ex, "Couldn't read the skins directory '{SkinsDirectory}'.", directory);
            return [];
        }

        var result = new List<AdminPanelSkin>();
        foreach (var (skinId, manifest) in manifests)
        {
            if (this.ResolveStylesheets(skinId, manifests, 0) is { } stylesheets)
            {
                result.Add(new AdminPanelSkin(
                    skinId,
                    string.IsNullOrWhiteSpace(manifest.Name) ? skinId : manifest.Name,
                    manifest.Description,
                    manifest.Author,
                    stylesheets,
                    false));
            }
        }

        return result;
    }

    private SkinManifest? ReadManifest(string skinDirectory)
    {
        var manifestPath = Path.Combine(skinDirectory, ManifestFileName);
        if (!File.Exists(manifestPath))
        {
            return null;
        }

        try
        {
            var manifest = JsonSerializer.Deserialize<SkinManifest>(File.ReadAllText(manifestPath), ManifestSerializerOptions);
            if (manifest is null)
            {
                return null;
            }

            manifest.DirectoryPath = skinDirectory;
            return manifest;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            if (this._reportedProblems.Add($"manifest:{manifestPath}:{ex.Message}"))
            {
                this._logger.LogWarning(ex, "Couldn't read the skin manifest '{ManifestPath}'.", manifestPath);
            }

            return null;
        }
    }

    /// <summary>
    /// Resolves the stylesheet urls of a skin of the skins directory, including the ones of its base skin.
    /// </summary>
    /// <returns>The urls, or <c>null</c> if the skin is invalid.</returns>
    private IReadOnlyList<string>? ResolveStylesheets(string skinId, IReadOnlyDictionary<string, SkinManifest> manifests, int depth)
    {
        if (depth > MaxBaseDepth || !manifests.TryGetValue(skinId, out var manifest))
        {
            if (this._reportedProblems.Add($"base:{skinId}"))
            {
                this._logger.LogWarning("Skipped skin '{SkinId}': its base skin doesn't exist or the base skins form a cycle.", skinId);
            }

            return null;
        }

        IReadOnlyList<string> baseStylesheets = [];
        if (!string.IsNullOrEmpty(manifest.Base))
        {
            if (GetBuiltInSkins().FirstOrDefault(skin => skin.Id == manifest.Base) is { } builtInBase)
            {
                baseStylesheets = builtInBase.Stylesheets;
            }
            else if (this.ResolveStylesheets(manifest.Base, manifests, depth + 1) is { } directoryBase)
            {
                baseStylesheets = directoryBase;
            }
            else
            {
                return null;
            }
        }

        var ownStylesheets = new List<string>();
        foreach (var stylesheet in manifest.Stylesheets ?? ["skin.css"])
        {
            var filePath = Path.Combine(manifest.DirectoryPath, stylesheet);
            if (!StylesheetPathRegex().IsMatch(stylesheet) || !File.Exists(filePath))
            {
                if (this._reportedProblems.Add($"stylesheet:{skinId}:{stylesheet}"))
                {
                    this._logger.LogWarning("Skipped skin '{SkinId}': the stylesheet '{Stylesheet}' is not a relative path to an existing .css file.", skinId, stylesheet);
                }

                return null;
            }

            // The version query makes the browser load a changed file instead of using its cached copy.
            var version = File.GetLastWriteTimeUtc(filePath).Ticks;
            ownStylesheets.Add($"{SkinController.AssetRoutePrefix}/{skinId}/{stylesheet}?v={version}");
        }

        return [.. baseStylesheets, .. ownStylesheets];
    }

    /// <summary>
    /// The content of a <c>skin.json</c> file.
    /// </summary>
    private sealed class SkinManifest
    {
        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Author { get; set; }

        public string? Base { get; set; }

        public List<string>? Stylesheets { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public string DirectoryPath { get; set; } = string.Empty;
    }
}
