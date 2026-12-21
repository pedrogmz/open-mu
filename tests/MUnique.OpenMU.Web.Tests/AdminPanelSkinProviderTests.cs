// <copyright file="AdminPanelSkinProviderTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.Tests;

using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MUnique.OpenMU.Web.AdminPanel.Skins;

/// <summary>
/// Tests for the <see cref="AdminPanelSkinProvider"/> and the <see cref="SkinController"/>.
/// </summary>
[TestFixture]
public class AdminPanelSkinProviderTests
{
    private string _skinsDirectory = null!;

    /// <summary>
    /// Creates an empty skins directory.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        this._skinsDirectory = Path.Combine(Path.GetTempPath(), "openmu-skins-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(this._skinsDirectory);
    }

    /// <summary>
    /// Deletes the skins directory.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        Directory.Delete(this._skinsDirectory, true);
    }

    /// <summary>
    /// Without a selection and configuration, the plain default skin is used, which loads no stylesheet.
    /// </summary>
    [Test]
    public void Resolve_DefaultsToThePlainLook()
    {
        var skin = this.CreateProvider().Resolve(null);

        Assert.That(skin.Id, Is.EqualTo(AdminPanelSkinProvider.DefaultSkinId));
        Assert.That(skin.Stylesheets, Is.Empty);
    }

    /// <summary>
    /// The skin of the user wins over the configured default; an unknown one falls back to the configured default.
    /// </summary>
    /// <param name="userSkin">The skin of the cookie.</param>
    /// <param name="expected">The expected skin.</param>
    [TestCase("default", "default")]
    [TestCase("unknown", "glass")]
    [TestCase(null, "glass")]
    public void Resolve_PrefersTheSkinOfTheUser(string? userSkin, string expected)
    {
        var provider = this.CreateProvider(options => options.Default = AdminPanelSkinProvider.GlassSkinId);

        Assert.That(provider.Resolve(userSkin).Id, Is.EqualTo(expected));
    }

    /// <summary>
    /// If user selection is disallowed, everyone gets the configured default.
    /// </summary>
    [Test]
    public void Resolve_IgnoresTheSkinOfTheUserIfSelectionIsDisallowed()
    {
        var provider = this.CreateProvider(options =>
        {
            options.Default = AdminPanelSkinProvider.GlassSkinId;
            options.AllowUserSelection = false;
        });

        Assert.That(provider.Resolve(AdminPanelSkinProvider.DefaultSkinId).Id, Is.EqualTo(AdminPanelSkinProvider.GlassSkinId));
    }

    /// <summary>
    /// A skin of the skins directory loads the stylesheets of its base skin first, then its own with a version.
    /// </summary>
    [Test]
    public void GetSkins_ResolvesBaseSkins()
    {
        this.WriteSkin("amber", """{ "name": "Amber", "base": "glass", "stylesheets": [ "colors.css" ] }""", "colors.css");
        this.WriteSkin("darkamber", """{ "base": "amber" }""", "skin.css");

        var skins = this.CreateProvider().GetSkins();

        Assert.That(skins.Select(skin => skin.Id), Is.EqualTo(new[] { "default", "glass", "amber", "darkamber" }));
        var glass = skins.Single(skin => skin.Id == "glass");
        var amber = skins.Single(skin => skin.Id == "amber");
        var darkAmber = skins.Single(skin => skin.Id == "darkamber");
        Assert.That(amber.Name, Is.EqualTo("Amber"));
        Assert.That(darkAmber.Name, Is.EqualTo("darkamber"));
        Assert.That(amber.Stylesheets.Take(glass.Stylesheets.Count), Is.EqualTo(glass.Stylesheets));
        Assert.That(amber.Stylesheets.Last(), Does.StartWith("skins/amber/colors.css?v="));
        Assert.That(darkAmber.Stylesheets.Take(amber.Stylesheets.Count), Is.EqualTo(amber.Stylesheets));
        Assert.That(darkAmber.Stylesheets.Last(), Does.StartWith("skins/darkamber/skin.css?v="));
    }

    /// <summary>
    /// Invalid skins are skipped: invalid ids, built-in ids, missing or escaping stylesheets, missing bases and cycles.
    /// </summary>
    [Test]
    public void GetSkins_SkipsInvalidSkins()
    {
        this.WriteSkin("Upper", "{}", "skin.css");
        this.WriteSkin("glass", "{}", "skin.css");
        this.WriteSkin("missing-stylesheet", """{ "stylesheets": [ "other.css" ] }""", "skin.css");
        this.WriteSkin("escaping", """{ "stylesheets": [ "../escaping.css" ] }""", "skin.css");
        this.WriteSkin("missing-base", """{ "base": "nothing" }""", "skin.css");
        this.WriteSkin("cycle-a", """{ "base": "cycle-b" }""", "skin.css");
        this.WriteSkin("cycle-b", """{ "base": "cycle-a" }""", "skin.css");
        this.WriteSkin("broken-json", "{", "skin.css");
        this.WriteSkin("valid", "{}", "skin.css");

        var skins = this.CreateProvider().GetSkins();

        Assert.That(skins.Select(skin => skin.Id), Is.EqualTo(new[] { "default", "glass", "valid" }));
        Assert.That(skins.Single(skin => skin.Id == "glass").IsBuiltIn, Is.True);
    }

    /// <summary>
    /// The controller serves the stylesheets of a skin, but not its manifest or files outside of its directory.
    /// </summary>
    /// <param name="path">The requested path.</param>
    /// <param name="isServed">If set to <c>true</c>, the file is expected to be served.</param>
    [TestCase("skin.css", true)]
    [TestCase("skin.json", false)]
    [TestCase("../other/skin.css", false)]
    [TestCase("missing.css", false)]
    public void Asset_ServesOnlyFilesOfTheSkin(string path, bool isServed)
    {
        this.WriteSkin("valid", "{}", "skin.css");
        this.WriteSkin("other", "{}", "skin.css");
        var controller = this.CreateController();

        var result = controller.Asset("valid", path);

        Assert.That(result, isServed ? Is.InstanceOf<PhysicalFileResult>() : Is.InstanceOf<NotFoundResult>());
    }

    /// <summary>
    /// Selecting an existing skin stores it in the cookie; an unknown skin is not stored.
    /// </summary>
    /// <param name="skin">The selected skin.</param>
    /// <param name="isStored">If set to <c>true</c>, the cookie is expected to be set.</param>
    [TestCase("glass", true)]
    [TestCase("unknown", false)]
    [TestCase("../glass", false)]
    public void Set_StoresOnlyExistingSkins(string skin, bool isStored)
    {
        var controller = this.CreateController();

        var result = controller.Set(skin, "~/accounts");

        var cookie = controller.Response.Headers.SetCookie.ToString();
        Assert.That(cookie, isStored ? Does.StartWith($"{SkinController.CookieName}={skin};") : Is.Empty);
        Assert.That(result, Is.InstanceOf<LocalRedirectResult>());
        Assert.That(((LocalRedirectResult)result).Url, Is.EqualTo("~/accounts"));
    }

    private AdminPanelSkinProvider CreateProvider(Action<AdminPanelSkinOptions>? configure = null)
    {
        var options = new AdminPanelSkinOptions { Directory = this._skinsDirectory };
        configure?.Invoke(options);
        return new AdminPanelSkinProvider(new StaticOptionsMonitor(options), NullLogger<AdminPanelSkinProvider>.Instance);
    }

    private SkinController CreateController()
    {
        var httpContext = new DefaultHttpContext();
        return new SkinController(this.CreateProvider())
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            Url = new UrlHelper(new ActionContext(httpContext, new RouteData(), new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor())),
        };
    }

    private void WriteSkin(string id, string manifest, string stylesheet)
    {
        var directory = Path.Combine(this._skinsDirectory, id);
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, AdminPanelSkinProvider.ManifestFileName), manifest);
        File.WriteAllText(Path.Combine(directory, stylesheet), ":root { --mu-color-primary: gold; }");
    }

    private sealed class StaticOptionsMonitor : IOptionsMonitor<AdminPanelSkinOptions>
    {
        public StaticOptionsMonitor(AdminPanelSkinOptions options)
        {
            this.CurrentValue = options;
        }

        public AdminPanelSkinOptions CurrentValue { get; }

        public AdminPanelSkinOptions Get(string? name) => this.CurrentValue;

        public IDisposable? OnChange(Action<AdminPanelSkinOptions, string?> listener) => null;
    }
}
