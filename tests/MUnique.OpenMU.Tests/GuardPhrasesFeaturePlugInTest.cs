// <copyright file="GuardPhrasesFeaturePlugInTest.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using System.Globalization;
using System.Text;
using Moq;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.PlayerActions;
using MUnique.OpenMU.GameLogic.PlugIns;
using MUnique.OpenMU.GameLogic.PlugIns.GuardPhrases;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.GameLogic.Views.NPC;
using MUnique.OpenMU.Interfaces;

/// <summary>
/// Tests for the <see cref="GuardPhrasesFeaturePlugIn"/>.
/// </summary>
[TestFixture]
public class GuardPhrasesFeaturePlugInTest
{
    private const short GuardNumber = 249;

    /// <summary>
    /// Tests that a configured guard says a phrase in the language of the player, and that the dialog ends afterwards.
    /// </summary>
    [Test]
    public async Task GuardSaysPhraseInLanguageOfPlayerAsync()
    {
        var player = await CreatePlayerAsync(CreatePlugIn("Hello||es=Hola")).ConfigureAwait(false);
        player.Culture = CultureInfo.GetCultureInfo("es");
        var guard = CreateNpc(GuardNumber);

        await new TalkNpcAction().TalkToNpcAsync(player, guard).ConfigureAwait(false);

        PhraseView(player).Verify(p => p.ShowMessageOfObjectAsync("Hola", guard), Times.Once);
        MessageView(player).Verify(p => p.ShowMessageAsync(It.IsAny<string>(), It.IsAny<MessageType>()), Times.Never);
        Assert.That(player.PlayerState.CurrentState, Is.EqualTo(PlayerState.EnteredWorld));
        Assert.That(player.OpenedNpc, Is.Null);
    }

    /// <summary>
    /// Tests that all phrases can be said.
    /// </summary>
    [Test]
    public async Task AllPhrasesAreSaidAsync()
    {
        var plugIn = CreatePlugIn("A", "B", "C");
        var player = await CreatePlayerAsync(plugIn).ConfigureAwait(false);

        var said = Enumerable.Range(0, 500).Select(_ => plugIn.GetRandomPhrase(player, CreateNpc(GuardNumber))).Distinct();

        Assert.That(said, Is.EquivalentTo(new[] { "A", "B", "C" }));
    }

    /// <summary>
    /// Tests that other NPCs still show the message that talking isn't implemented.
    /// </summary>
    [Test]
    public async Task OtherNpcSaysNothingAsync()
    {
        var player = await CreatePlayerAsync(CreatePlugIn("Hello")).ConfigureAwait(false);

        await new TalkNpcAction().TalkToNpcAsync(player, CreateNpc(GuardNumber + 1)).ConfigureAwait(false);

        PhraseView(player).Verify(p => p.ShowMessageOfObjectAsync(It.IsAny<string>(), It.IsAny<IIdentifiable>()), Times.Never);
        MessageView(player).Verify(p => p.ShowMessageAsync(It.IsAny<string>(), MessageType.BlueNormal), Times.Once);
    }

    /// <summary>
    /// Tests that a guard whose talk is handled by another plugin keeps its function and says nothing.
    /// </summary>
    [Test]
    public async Task GuardHandledByOtherPlugInSaysNothingAsync()
    {
        var player = await CreatePlayerAsync(CreatePlugIn("Hello")).ConfigureAwait(false);
        var guard = CreateNpc(GuardNumber);
        player.GameContext.PlugInManager.RegisterPlugInAtPlugInPoint<IPlayerTalkToNpcPlugIn>(
            new WerewolfQuarrelTalkPlugIn { Configuration = new NpcTalkPlugInConfiguration { Npc = guard.Definition } });

        await new TalkNpcAction().TalkToNpcAsync(player, guard).ConfigureAwait(false);

        PhraseView(player).Verify(p => p.ShowMessageOfObjectAsync(It.IsAny<string>(), It.IsAny<IIdentifiable>()), Times.Never);
        Assert.That(player.OpenedNpc, Is.SameAs(guard));
    }

    /// <summary>
    /// Tests that empty phrases are never said.
    /// </summary>
    [Test]
    public async Task EmptyPhrasesAreIgnoredAsync()
    {
        var plugIn = CreatePlugIn(string.Empty, " ");
        var player = await CreatePlayerAsync(plugIn).ConfigureAwait(false);

        Assert.That(plugIn.GetRandomPhrase(player, CreateNpc(GuardNumber)), Is.Null);
    }

    /// <summary>
    /// Tests that a phrase which is too long for the game client is cut without splitting a character.
    /// </summary>
    [Test]
    public async Task LongPhraseIsCutAtCharacterAsync()
    {
        var plugIn = CreatePlugIn("a" + new string('é', 100));
        var player = await CreatePlayerAsync(plugIn).ConfigureAwait(false);

        Assert.That(plugIn.GetRandomPhrase(player, CreateNpc(GuardNumber)), Is.EqualTo("a" + new string('é', 44)));
    }

    /// <summary>
    /// Tests that each default phrase has a Spanish translation, and that no text is too long for the game client.
    /// </summary>
    [Test]
    public void DefaultPhrasesAreTranslatedAndFitIntoTheClient()
    {
        var configuration = (GuardPhrasesConfiguration)new GuardPhrasesFeaturePlugIn().CreateDefaultConfig();

        Assert.That(configuration.Phrases, Is.Not.Empty);
        foreach (var phrase in configuration.Phrases)
        {
            var spanish = phrase.Text.GetTranslation(CultureInfo.GetCultureInfo("es"), false);
            Assert.That(spanish, Is.Not.Null.And.Not.Empty, phrase.Text.ValueInNeutralLanguage);
            Assert.That(Encoding.UTF8.GetByteCount(spanish!), Is.LessThanOrEqualTo(GuardPhrasesFeaturePlugIn.MaximumPhraseBytes), spanish);
            Assert.That(Encoding.UTF8.GetByteCount(phrase.Text.ValueInNeutralLanguage), Is.LessThanOrEqualTo(GuardPhrasesFeaturePlugIn.MaximumPhraseBytes), phrase.Text.ValueInNeutralLanguage);
        }
    }

    private static GuardPhrasesFeaturePlugIn CreatePlugIn(params string[] phrases)
    {
        var configuration = new GuardPhrasesConfiguration { Guards = { new MonsterDefinition { Number = GuardNumber } } };
        foreach (var phrase in phrases)
        {
            configuration.Phrases.Add(new GuardPhrase { Text = phrase });
        }

        return new GuardPhrasesFeaturePlugIn { Configuration = configuration };
    }

    private static async ValueTask<Player> CreatePlayerAsync(GuardPhrasesFeaturePlugIn plugIn)
    {
        var player = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        player.GameContext.FeaturePlugIns.AddPlugIn(plugIn, true);
        return player;
    }

    private static NonPlayerCharacter CreateNpc(short number)
    {
        return new NonPlayerCharacter(null!, new MonsterDefinition { Number = number, Designation = "Guard" }, null!);
    }

    private static Mock<IShowMessageOfObjectPlugIn> PhraseView(Player player) => Mock.Get(player.ViewPlugIns.GetPlugIn<IShowMessageOfObjectPlugIn>()!);

    private static Mock<IShowMessagePlugIn> MessageView(Player player) => Mock.Get(player.ViewPlugIns.GetPlugIn<IShowMessagePlugIn>()!);
}
