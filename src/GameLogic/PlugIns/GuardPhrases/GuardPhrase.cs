// <copyright file="GuardPhrase.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns.GuardPhrases;

using MUnique.OpenMU.Interfaces;

/// <summary>
/// One phrase of the <see cref="GuardPhrasesConfiguration"/>.
/// </summary>
public class GuardPhrase
{
    /// <summary>
    /// Gets or sets the text of the phrase.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.GuardPhrase_Text_Name))]
    public LocalizedString Text { get; set; }

    /// <inheritdoc />
    public override string ToString() => this.Text.ToString() ?? string.Empty;
}
