// <copyright file="ItemPictures.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.ItemEditor;

/// <summary>
/// Finds the pictures of items.
/// </summary>
public class ItemPictures
{
    /// <summary>
    /// The path of the pictures below the base address of the web application.
    /// </summary>
    public const string BasePath = "_content/MUnique.OpenMU.Web.ItemEditor/img/items";

    private readonly Func<string, bool> _pictureExists;

    /// <summary>
    /// Initializes a new instance of the <see cref="ItemPictures"/> class.
    /// </summary>
    /// <param name="pictureExists">A function which determines if a picture with the given file name exists.</param>
    public ItemPictures(Func<string, bool> pictureExists)
    {
        this._pictureExists = pictureExists;
    }

    /// <summary>
    /// Finds the address of the picture of an item. If there is no picture for its level and options,
    /// it's the one of the closest look which has a picture.
    /// </summary>
    /// <param name="item">The view model of the item.</param>
    /// <returns>The address of the picture, relative to the base address; <see langword="null"/>, if the item has no picture.</returns>
    public string? FindAddress(ItemViewModel item)
    {
        if (item.Item.Definition is not { } definition)
        {
            return null;
        }

        var prefix = $"item_{definition.Group}_{definition.Number}_";
        string[] names =
        [
            $"{prefix}{item.EffectLevel}{item.OptionSuffix}.png",
            $"{prefix}{item.EffectLevel}.png",
            $"{prefix}0{item.OptionSuffix}.png",
            $"{prefix}0.png",
        ];

        return names.FirstOrDefault(this._pictureExists) is { } name ? $"{BasePath}/{name}" : null;
    }
}
