// <copyright file="OxQuizArenaTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests.OxQuiz;

using MUnique.OpenMU.GameLogic.MiniGames.OxQuiz;
using MUnique.OpenMU.Pathfinding;

/// <summary>
/// Tests the places of the OX coliseum.
/// </summary>
[TestFixture]
internal class OxQuizArenaTests
{
    /// <summary>
    /// Tests that only the tiles of the two fields count as an answer.
    /// </summary>
    /// <param name="x">The x-coordinate.</param>
    /// <param name="y">The y-coordinate.</param>
    /// <param name="expected">The expected answer.</param>
    [TestCase(156, 179, true)]
    [TestCase(177, 200, true)]
    [TestCase(182, 179, false)]
    [TestCase(203, 200, false)]
    [TestCase(178, 190, null)]
    [TestCase(181, 190, null)]
    [TestCase(155, 190, null)]
    [TestCase(204, 190, null)]
    [TestCase(160, 178, null)]
    [TestCase(190, 201, null)]
    public void PositionDecidesAnswer(byte x, byte y, bool? expected)
    {
        Assert.That(OxQuizArena.GetAnswer(new Point(x, y)), Is.EqualTo(expected));
    }

    /// <summary>
    /// Tests that the contestants start on the board, but on neither of the fields.
    /// </summary>
    [Test]
    public void StartsBetweenFields()
    {
        var points = Enumerable.Range(0, 500).Select(_ => OxQuizArena.GetRandomStartPoint()).ToList();
        Assert.That(points, Has.All.Matches<Point>(OxQuizArena.IsOnBoard));
        Assert.That(points, Has.All.Matches<Point>(point => OxQuizArena.GetAnswer(point) is null));
    }
}
