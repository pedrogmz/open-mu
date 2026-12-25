// <copyright file="CharacterClassCreationTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using Moq;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.PlayerActions.Character;
using MUnique.OpenMU.GameLogic.PlugIns.UnlockCharacterClass;
using Character = MUnique.OpenMU.DataModel.Entities.Character;
using CharacterClass = MUnique.OpenMU.Persistence.BasicModel.CharacterClass;

/// <summary>
/// Tests which character classes an account can create.
/// </summary>
[TestFixture]
public class CharacterClassCreationTests
{
    private const byte DarkLordNumber = 16;
    private const byte DarkLordFlag = 2;
    private const int DefaultDarkLordLevel = 250;

    /// <summary>
    /// Tests that a class which needs to be unlocked is only created by an account which did it.
    /// </summary>
    /// <param name="creationAllowedFlag">The creation allowed flag; 0, if the class doesn't need to be unlocked.</param>
    /// <param name="isUnlocked">If set to <c>true</c>, the account unlocked the class.</param>
    /// <param name="isCreated">If set to <c>true</c>, the character is created.</param>
    [TestCase(0, false, true)]
    [TestCase(DarkLordFlag, true, true)]
    [TestCase(DarkLordFlag, false, false)]
    public async ValueTask LockedClassIsNotCreatedAsync(byte creationAllowedFlag, bool isUnlocked, bool isCreated)
    {
        var (player, characterClass) = await CreatePlayerAtCharacterSelectionAsync().ConfigureAwait(false);
        characterClass.CreationAllowedFlag = creationAllowedFlag;
        if (isUnlocked)
        {
            player.Account!.UnlockedCharacterClasses.Add(characterClass);
        }

        await new CreateCharacterAction().CreateCharacterAsync(player, "Tester", characterClass.Number).ConfigureAwait(false);

        Assert.That(player.Account!.Characters.Any(c => c.CharacterClass == characterClass), Is.EqualTo(isCreated));
    }

    /// <summary>
    /// Tests that a class whose creation is switched off isn't created, even if the account unlocked it.
    /// </summary>
    [Test]
    public async ValueTask UnlockedClassWithoutCreationIsNotCreatedAsync()
    {
        var (player, characterClass) = await CreatePlayerAtCharacterSelectionAsync().ConfigureAwait(false);
        characterClass.CreationAllowedFlag = DarkLordFlag;
        characterClass.CanGetCreated = false;
        player.Account!.UnlockedCharacterClasses.Add(characterClass);

        await new CreateCharacterAction().CreateCharacterAsync(player, "Tester", characterClass.Number).ConfigureAwait(false);

        Assert.That(player.Account.Characters, Is.Empty);
    }

    /// <summary>
    /// Tests that a class is unlocked at its configured level, or at the default one when none is configured.
    /// </summary>
    /// <param name="configuredLevel">The configured level requirement.</param>
    /// <param name="level">The level of the character.</param>
    /// <param name="isUnlocked">If set to <c>true</c>, the class is unlocked.</param>
    [TestCase(100, 99, false)]
    [TestCase(100, 100, true)]
    [TestCase(300, DefaultDarkLordLevel, false)]
    [TestCase(0, DefaultDarkLordLevel - 1, false)]
    [TestCase(0, DefaultDarkLordLevel, true)]
    public async ValueTask ClassIsUnlockedAtConfiguredLevelAsync(short configuredLevel, int level, bool isUnlocked)
    {
        var player = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        var darkLord = new CharacterClass { Number = DarkLordNumber, LevelRequirementByCreation = configuredLevel };
        player.GameContext.Configuration.CharacterClasses.Add(darkLord);
        player.Attributes![GameLogic.Attributes.Stats.Level] = level;

        new UnlockDarkLordAtLevel250().CharacterLeveledUp(player);

        Assert.That(player.Account!.UnlockedCharacterClasses.Contains(darkLord), Is.EqualTo(isUnlocked));
    }

    private static async ValueTask<(Player Player, CharacterClass CharacterClass)> CreatePlayerAtCharacterSelectionAsync()
    {
        var player = await PlayerTestHelper.CreatePlayerAsync().ConfigureAwait(false);
        await player.SetSelectedCharacterAsync(null).ConfigureAwait(false);
        await player.PlayerState.TryAdvanceToAsync(PlayerState.CharacterSelection).ConfigureAwait(false);
        Mock.Get(player.Account!).Setup(a => a.Characters).Returns(new List<Character>());
        var characterClass = new CharacterClass
        {
            Number = DarkLordNumber,
            CanGetCreated = true,
            HomeMap = player.GameContext.Configuration.Maps.Single(),
        };
        player.GameContext.Configuration.CharacterClasses.Add(characterClass);
        player.GameContext.Configuration.MaximumCharactersPerAccount = 5;
        return (player, characterClass);
    }
}
