// <copyright file="OxQuizQuestionDeck.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

using System.Threading;

/// <summary>
/// Draws the questions in a random order. A question isn't drawn again before all others were.
/// </summary>
public class OxQuizQuestionDeck
{
    private readonly HashSet<string> _usedQuestions = [];
    private readonly Lock _lock = new();

    /// <summary>
    /// Draws questions.
    /// </summary>
    /// <param name="questions">All configured questions.</param>
    /// <param name="count">The maximum number of questions to draw.</param>
    /// <returns>The drawn questions, without duplicates.</returns>
    public IReadOnlyList<OxQuizQuestion> Draw(IEnumerable<OxQuizQuestion> questions, int count)
    {
        lock (this._lock)
        {
            var shuffled = questions
                .Where(question => !string.IsNullOrWhiteSpace(question.Text.ValueInNeutralLanguage))
                .DistinctBy(GetKey)
                .ToArray();
            Random.Shared.Shuffle(shuffled);

            var result = shuffled.Where(question => !this._usedQuestions.Contains(GetKey(question))).Take(count).ToList();
            if (result.Count < count)
            {
                // All questions were asked, so it starts again.
                this._usedQuestions.Clear();
                result.AddRange(shuffled.Except(result).Take(count - result.Count).ToList());
            }

            this._usedQuestions.UnionWith(result.Select(GetKey));
            return result;
        }
    }

    // The configuration gets deserialized again when it changes, so the objects can't be compared.
    private static string GetKey(OxQuizQuestion question) => question.Text.ValueInNeutralLanguage;
}
