// <copyright file="OxQuizQuestionDeckTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests.OxQuiz;

using MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;

/// <summary>
/// Tests the drawing of the questions.
/// </summary>
[TestFixture]
internal class OxQuizQuestionDeckTests
{
    /// <summary>
    /// Tests that no question is repeated before all others were asked, even if the configuration was loaded again.
    /// </summary>
    [Test]
    public void DoesNotRepeatBeforeAllWereAsked()
    {
        var deck = new OxQuizQuestionDeck();
        var firstEvents = Enumerable.Range(0, 3).SelectMany(_ => deck.Draw(CreateQuestions(30), 10)).Select(GetText).ToList();
        Assert.That(firstEvents, Is.Unique);
        Assert.That(firstEvents, Has.Count.EqualTo(30));
        Assert.That(deck.Draw(CreateQuestions(30), 10), Has.Count.EqualTo(10));
    }

    /// <summary>
    /// Tests that an event has no duplicates when the deck runs out of new questions, and that the unused ones come first.
    /// </summary>
    [Test]
    public void RefillsWithoutDuplicates()
    {
        var deck = new OxQuizQuestionDeck();
        var first = deck.Draw(CreateQuestions(12), 10).Select(GetText).ToList();
        var second = deck.Draw(CreateQuestions(12), 10).Select(GetText).ToList();
        Assert.That(second, Is.Unique);
        Assert.That(second, Has.Count.EqualTo(10));
        Assert.That(second.Take(2).Intersect(first), Is.Empty);
    }

    /// <summary>
    /// Tests that empty and duplicate questions are ignored, and that fewer questions than wanted are fine.
    /// </summary>
    [Test]
    public void IgnoresUselessQuestions()
    {
        var questions = CreateQuestions(2).Concat(CreateQuestions(2)).Append(new OxQuizQuestion());
        Assert.That(new OxQuizQuestionDeck().Draw(questions, 10), Has.Count.EqualTo(2));
    }

    /// <summary>
    /// Tests that the default questions are usable: unique, translated and short enough for the screen.
    /// </summary>
    [Test]
    public void DefaultQuestionsAreValid()
    {
        var questions = OxQuizStartConfiguration.Default.Questions;
        Assert.That(questions.Select(GetText), Is.Unique);
        Assert.That(questions, Has.Some.Matches<OxQuizQuestion>(question => question.IsTrue));
        Assert.That(questions, Has.Some.Matches<OxQuizQuestion>(question => !question.IsTrue));
        foreach (var culture in new[] { "en", "es" }.Select(System.Globalization.CultureInfo.GetCultureInfo))
        {
            Assert.That(questions, Has.All.Matches<OxQuizQuestion>(question => question.Text.GetTranslation(culture, false) is { Length: > 0 and <= 120 }), culture.Name);
        }
    }

    private static string GetText(OxQuizQuestion question) => question.Text.ValueInNeutralLanguage;

    private static IEnumerable<OxQuizQuestion> CreateQuestions(int count)
        => Enumerable.Range(1, count).Select(number => new OxQuizQuestion { Text = $"Question {number}" });
}
