// <copyright file="GuardPhrasesFeaturePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.GuardPhrases;

using System.Runtime.InteropServices;
using System.Text;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The feature plugin which lets the guards say a random phrase of a configured list when a player talks to them.
/// </summary>
/// <remarks>
/// The guards only say a phrase when no <see cref="IPlayerTalkToNpcPlugIn"/> handled the talk. Some of them have a function,
/// e.g. the guards of the castle siege, which must not depend on the order in which the plugins are called.
/// </remarks>
[PlugIn]
[Display(Name = nameof(PlugInResources.GuardPhrasesFeaturePlugIn_Name), Description = nameof(PlugInResources.GuardPhrasesFeaturePlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("0DE762F6-E914-486C-AE6B-110410841AD3")]
public class GuardPhrasesFeaturePlugIn : IFeaturePlugIn, ISupportCustomConfiguration<GuardPhrasesConfiguration>, ISupportDefaultCustomConfiguration, IPlugInConfigurationDefaultsProvider
{
    /// <summary>
    /// The maximum size of a phrase in UTF-8 bytes. It can't be configured, because it's the size of the
    /// message buffer in the game client.
    /// </summary>
    internal const int MaximumPhraseBytes = 90;

    /// <summary>
    /// The numbers of the NPCs which are configured by default: the guards of the Valley of Loren (220),
    /// of the castle siege and Crywolf (224), of the arena (239), and the guards with crossbow (247) and berdysh (249) in the towns.
    /// </summary>
    private static readonly short[] DefaultGuardNumbers = [220, 224, 239, 247, 249];

    /// <inheritdoc />
    public GuardPhrasesConfiguration? Configuration { get; set; }

    /// <inheritdoc />
    public object CreateDefaultConfig()
    {
        var result = new GuardPhrasesConfiguration();
        foreach (var text in DefaultGuardPhrases.All)
        {
            result.Phrases.Add(new GuardPhrase { Text = text });
        }

        return result;
    }

    /// <inheritdoc />
    public object CreateDefaultConfiguration(GameConfiguration configuration)
    {
        var result = (GuardPhrasesConfiguration)this.CreateDefaultConfig();
        foreach (var number in DefaultGuardNumbers)
        {
            if (configuration.Monsters.FirstOrDefault(monster => monster.Number == number) is { } guard)
            {
                result.Guards.Add(guard);
            }
        }

        return result;
    }

    /// <summary>
    /// Gets a random phrase which the NPC says to the player.
    /// </summary>
    /// <param name="player">The player who talks to the NPC.</param>
    /// <param name="npc">The NPC.</param>
    /// <returns>The phrase in the language of the player; <c>null</c>, if the NPC isn't a configured guard or there is no phrase.</returns>
    public string? GetRandomPhrase(Player player, NonPlayerCharacter npc)
    {
        if (this.Configuration is not { } configuration
            || configuration.Guards.All(guard => guard.Number != npc.Definition.Number))
        {
            return null;
        }

        var phrases = configuration.Phrases
            .Select(phrase => phrase.Text.GetTranslation(player.Culture))
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .ToList();
        return phrases.Count > 0
            ? LimitSize(phrases[Random.Shared.Next(phrases.Count)]!)
            : null;
    }

    /// <summary>
    /// Cuts the text at the <see cref="MaximumPhraseBytes"/>, without splitting a character.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The text which fits into the message buffer of the game client.</returns>
    private static string LimitSize(string text)
    {
        var bytes = 0;
        var length = 0;
        foreach (var rune in text.EnumerateRunes())
        {
            bytes += rune.Utf8SequenceLength;
            if (bytes > MaximumPhraseBytes)
            {
                return text[..length];
            }

            length += rune.Utf16SequenceLength;
        }

        return text;
    }
}
