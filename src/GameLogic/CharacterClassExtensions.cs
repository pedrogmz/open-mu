// <copyright file="CharacterClassExtensions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic;

/// <summary>
/// Extension methods for the <see cref="CharacterClass"/>.
/// </summary>
public static class CharacterClassExtensions
{
    /// <summary>
    /// Determines whether the configuration allows to create new characters of this class.
    /// Whether a certain account may do it is another question, see <see cref="AccountExtensions.HasUnlocked"/>.
    /// </summary>
    /// <param name="characterClass">The character class.</param>
    /// <returns><c>true</c>, if new characters of this class can be created.</returns>
    public static bool IsCreatable(this CharacterClass characterClass)
    {
        // The character starts on the home map, so it must be available in the game.
        return characterClass is { CanGetCreated: true, IsActive: true, HomeMap.IsActive: true };
    }
}
