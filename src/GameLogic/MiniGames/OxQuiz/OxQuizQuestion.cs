// <copyright file="OxQuizQuestion.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using MUnique.OpenMU.Interfaces;

/// <summary>
/// A question of the OX event, which is either true or false.
/// </summary>
public class OxQuizQuestion
{
    /// <summary>
    /// Gets or sets the statement which the players have to judge.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizQuestion_Text_Name), Description = nameof(PlugInResources.OxQuizQuestion_Text_Description), Order = 1)]
    public LocalizedString Text { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the statement is true, so that O is the right field.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.OxQuizQuestion_IsTrue_Name), Description = nameof(PlugInResources.OxQuizQuestion_IsTrue_Description), Order = 2)]
    public bool IsTrue { get; set; }

    /// <inheritdoc />
    public override string ToString() => $"{(this.IsTrue ? "O" : "X")}: {this.Text.ValueInNeutralLanguage}";
}
