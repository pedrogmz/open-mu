// <copyright file="CharacterClassLine.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Components.ItemDefinitions;

using MUnique.OpenMU.DataModel.Configuration;

/// <summary>
/// A character class with all of its evolutions, e.g. Dark Knight, Blade Knight and Blade Master.
/// </summary>
/// <param name="Classes">The classes, in the order of their evolution.</param>
public sealed record CharacterClassLine(IReadOnlyList<CharacterClass> Classes)
{
    /// <summary>
    /// Gets the lines of the specified classes, ordered by the number of their first class.
    /// </summary>
    /// <param name="classes">The classes.</param>
    /// <returns>The lines. Every class is part of exactly one line.</returns>
    public static IReadOnlyList<CharacterClassLine> Create(IEnumerable<CharacterClass> classes)
    {
        var remaining = classes.OrderBy(c => c.Number).ToList();
        var evolutions = remaining.Select(c => c.NextGenerationClass).OfType<CharacterClass>().ToHashSet();
        var lines = new List<CharacterClassLine>();
        while (remaining.Count > 0)
        {
            // Without a first class, the configured evolutions are a circle; then any class can be the start.
            var current = remaining.Find(c => !evolutions.Contains(c)) ?? remaining[0];
            var line = new List<CharacterClass>();
            while (current is not null && remaining.Remove(current))
            {
                line.Add(current);
                current = current.NextGenerationClass;
            }

            lines.Add(new CharacterClassLine(line));
        }

        return lines;
    }
}
