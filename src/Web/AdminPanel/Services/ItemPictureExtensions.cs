// <copyright file="ItemPictureExtensions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Services;

using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using MUnique.OpenMU.Web.ItemEditor;

/// <summary>
/// Extensions for the pictures of items. Besides the included ones, a server owner can add pictures in a folder,
/// e.g. of custom items.
/// </summary>
internal static class ItemPictureExtensions
{
    /// <summary>
    /// The configuration key of the folder with additional pictures.
    /// </summary>
    internal const string FolderConfigurationKey = "AdminPanel:ItemPicturesFolder";

    /// <summary>
    /// Adds the service which finds the pictures of items.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for further calls.</returns>
    public static IServiceCollection AddItemPictures(this IServiceCollection services)
    {
        return services.AddSingleton(provider =>
        {
            var included = provider.GetRequiredService<IWebHostEnvironment>().WebRootFileProvider;
            var folder = GetFolder(provider.GetRequiredService<IConfiguration>());
            return new ItemPictures(name => included.GetFileInfo($"{ItemPictures.BasePath}/{name}").Exists
                                            || (folder is not null && File.Exists(Path.Combine(folder, name))));
        });
    }

    /// <summary>
    /// Serves the additional pictures at the address of the included ones, which take precedence.
    /// </summary>
    /// <param name="app">The application.</param>
    /// <returns>The same application, for further calls.</returns>
    public static IApplicationBuilder UseAdditionalItemPictures(this IApplicationBuilder app)
    {
        var folder = GetFolder(app.ApplicationServices.GetRequiredService<IConfiguration>());
        if (folder is not null)
        {
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(folder),
                RequestPath = "/" + ItemPictures.BasePath,
            });
        }

        return app;
    }

    private static string? GetFolder(IConfiguration configuration)
    {
        var folder = configuration[FolderConfigurationKey];
        return string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder) ? null : Path.GetFullPath(folder);
    }
}
