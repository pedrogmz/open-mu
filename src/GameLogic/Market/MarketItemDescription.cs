// <copyright file="MarketItemDescription.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

using System.Globalization;
using MUnique.OpenMU.DataModel;

/// <summary>
/// The text which describes an item in the records of the market: its name with the level, followed by its options.
/// </summary>
/// <remarks>
/// The records and the log need all options, but players just want to read the name, e.g. in their history.
/// </remarks>
public static class MarketItemDescription
{
    private const string OptionsSeparator = ": ";

    /// <summary>
    /// Creates the description of an item in the default language.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The description of the item.</returns>
    public static string Create(Item item)
    {
        using var culture = CultureHelper.SetTemporaryCulture(CultureInfo.InvariantCulture);
        var text = item.ToString(CultureInfo.InvariantCulture);
        var slotEnd = text.IndexOf(": ", StringComparison.Ordinal);
        if (slotEnd >= 0)
        {
            text = text[(slotEnd + 2)..];
        }

        var name = item.Definition?.GetNameForLevel(item.Level) ?? string.Empty;
        if (item.Level > 0)
        {
            name += $"+{item.Level}";
        }

        var nameStart = text.IndexOf(name, StringComparison.Ordinal);
        var nameEnd = nameStart + name.Length;
        return nameStart < 0 || nameEnd == text.Length
            ? text
            : text[..nameEnd] + OptionsSeparator + text[nameEnd..].TrimStart('+');
    }

    /// <summary>
    /// Gets the name with the level out of a description.
    /// </summary>
    /// <param name="description">The description, created by <see cref="Create"/>.</param>
    /// <returns>The name of the item.</returns>
    public static string GetName(string description)
    {
        var nameEnd = description.IndexOf(OptionsSeparator, StringComparison.Ordinal);
        return nameEnd < 0 ? description : description[..nameEnd];
    }
}
