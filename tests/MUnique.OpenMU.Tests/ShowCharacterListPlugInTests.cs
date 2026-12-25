// <copyright file="ShowCharacterListPlugInTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.GameServer.RemoteView;
using MUnique.OpenMU.GameServer.RemoteView.Character;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Network.PlugIns;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.PlugIns;
using BasicAccount = MUnique.OpenMU.Persistence.BasicModel.Account;
using BasicCharacter = MUnique.OpenMU.Persistence.BasicModel.Character;
using BasicCharacterClass = MUnique.OpenMU.Persistence.BasicModel.CharacterClass;
using BasicGameConfiguration = MUnique.OpenMU.Persistence.BasicModel.GameConfiguration;
using BasicGameMapDefinition = MUnique.OpenMU.Persistence.BasicModel.GameMapDefinition;

/// <summary>
/// Tests the character lists of <see cref="ShowCharacterListPlugIn"/> and
/// <see cref="ShowCharacterListExtendedPlugIn"/>.
/// </summary>
[TestFixture]
public class ShowCharacterListPlugInTests
{
    /// <summary>
    /// The characters in the order the account holds them, which is not their slot order, as an account
    /// loaded from the database can have them.
    /// </summary>
    private static readonly (string Name, byte Slot, GuildPosition Position, GuildMemberRole ExpectedRole)[] StoredCharacters =
    [
        ("SlotThree", 3, GuildPosition.Undefined, GuildMemberRole.Undefined),
        ("SlotOne", 1, GuildPosition.BattleMaster, GuildMemberRole.BattleMaster),
        ("SlotFour", 4, GuildPosition.Undefined, GuildMemberRole.Undefined),
        ("SlotTwo", 2, GuildPosition.NormalMember, GuildMemberRole.NormalMember),
        ("SlotZero", 0, GuildPosition.GuildMaster, GuildMemberRole.GuildMaster),
    ];

    /// <summary>
    /// Each character in the character list has its own guild position.
    /// </summary>
    [Test]
    public async ValueTask CharacterListHasEachCharactersGuildPositionAsync()
    {
        var (player, output) = CreatePlayerWithCharacters(new ClientVersion(6, 3, ClientLanguage.Invariant));

        await new ShowCharacterListPlugIn(player).ShowCharacterListAsync().ConfigureAwait(false);

        var packet = new CharacterList(output.ToArray());
        Assert.That(packet.CharacterCount, Is.EqualTo(StoredCharacters.Length));
        for (var i = 0; i < StoredCharacters.Length; i++)
        {
            var character = packet[i];
            var expected = StoredCharacters.Single(c => c.Name == character.Name);
            Assert.That(character.SlotIndex, Is.EqualTo(i), "the list is in slot order");
            Assert.That(character.GuildPosition, Is.EqualTo(expected.ExpectedRole), character.Name);
        }
    }

    /// <summary>
    /// Each character in the extended character list has its own guild position.
    /// </summary>
    [Test]
    public async ValueTask ExtendedCharacterListHasEachCharactersGuildPositionAsync()
    {
        var (player, output) = CreatePlayerWithCharacters(new ClientVersion(106, 3, ClientLanguage.Invariant));

        await new ShowCharacterListExtendedPlugIn(player).ShowCharacterListAsync().ConfigureAwait(false);

        var packet = new CharacterListExtended(output.ToArray());
        Assert.That(packet.CharacterCount, Is.EqualTo(StoredCharacters.Length));
        for (var i = 0; i < StoredCharacters.Length; i++)
        {
            var character = packet[i];
            var expected = StoredCharacters.Single(c => c.Name == character.Name);
            Assert.That(character.SlotIndex, Is.EqualTo(i), "the list is in slot order");
            Assert.That(character.GuildPosition, Is.EqualTo(expected.ExpectedRole), character.Name);
        }
    }

    /// <summary>
    /// The open source client gets the classes which can be created, with their level requirements, right
    /// after the list. An unlocked class whose creation is switched off isn't in the unlock flags either.
    /// </summary>
    [Test]
    public async ValueTask ExtendedCharacterListIsFollowedByCreatableClassesAsync()
    {
        var (player, output) = CreatePlayerWithCharacters(new ClientVersion(106, 3, ClientLanguage.Invariant));
        var homeMap = new BasicGameMapDefinition();
        var inactiveMap = new BasicGameMapDefinition { IsActive = false };
        var switchedOff = new BasicCharacterClass { Number = 12, HomeMap = homeMap, CreationAllowedFlag = 4 };
        var darkLord = new BasicCharacterClass { Number = 16, CanGetCreated = true, HomeMap = homeMap, LevelRequirementByCreation = 250, CreationAllowedFlag = 2 };
        var classes = player.GameContext.Configuration.CharacterClasses;
        classes.Add(darkLord);
        classes.Add(new BasicCharacterClass { Number = 0, CanGetCreated = true, HomeMap = homeMap });
        classes.Add(switchedOff);
        classes.Add(new BasicCharacterClass { Number = 4, CanGetCreated = true, HomeMap = homeMap, IsActive = false });
        classes.Add(new BasicCharacterClass { Number = 8, CanGetCreated = true, HomeMap = inactiveMap });
        var summoner = new BasicCharacterClass { Number = 20, CanGetCreated = true, HomeMap = homeMap, LevelRequirementByCreation = 1, CreationAllowedFlag = 1 };
        classes.Add(summoner);
        player.Account!.UnlockedCharacterClasses.Add(switchedOff);
        player.Account.UnlockedCharacterClasses.Add(summoner);

        await new ShowCharacterListExtendedPlugIn(player).ShowCharacterListAsync().ConfigureAwait(false);

        var data = output.ToArray();
        var list = new CharacterListExtended(data);
        Assert.That(list.UnlockFlags, Is.EqualTo(CharacterCreationUnlockFlags.Summoner));
        var offset = CharacterListExtended.GetRequiredSize(StoredCharacters.Length) + CharacterClassCreationUnlock.Length;
        var packet = new CreatableCharacterClassesExtended(data.AsMemory(offset));
        Assert.That(packet.Header.SubCode, Is.EqualTo(CreatableCharacterClassesExtended.SubCode));
        var sent = Enumerable.Range(0, packet.Count).Select(i => ((int)packet[i].ClassNumber, packet[i].IsUnlocked, (int)packet[i].LevelRequirement));
        Assert.That(sent, Is.EqualTo(new[] { (0, true, 0), (16, false, 250), (20, true, 1) }));
    }

    private static (RemotePlayer Player, System.IO.MemoryStream Output) CreatePlayerWithCharacters(ClientVersion clientVersion)
    {
        var account = new BasicAccount { LoginName = "test" };
        var positions = new Dictionary<Guid, GuildPosition>();
        foreach (var (name, slot, position, _) in StoredCharacters)
        {
            var character = new BasicCharacter
            {
                Id = Guid.NewGuid(),
                Name = name,
                CharacterSlot = slot,
                CharacterClass = new BasicCharacterClass(),
            };
            account.Characters.Add(character);
            positions[character.Id] = position;
        }

        var guildServer = new Mock<IGuildServer>();
        guildServer.Setup(g => g.GetGuildPositionAsync(It.IsAny<Guid>()))
            .Returns<Guid>(id => ValueTask.FromResult(positions[id]));

        var manager = new PlugInManager(null, new NullLoggerFactory(), null, null);
        manager.DiscoverAndRegisterPlugInsOf<IViewPlugIn>();
        var gameContext = new Mock<IGameServerContext>();
        gameContext.Setup(c => c.PersistenceContextProvider).Returns(new Mock<IPersistenceContextProvider>().Object);
        gameContext.Setup(c => c.Configuration).Returns(new BasicGameConfiguration());
        gameContext.Setup(c => c.PlugInManager).Returns(manager);
        gameContext.Setup(c => c.FeaturePlugIns).Returns(new FeaturePlugInContainer(manager));
        gameContext.Setup(c => c.LoggerFactory).Returns(new NullLoggerFactory());
        gameContext.Setup(c => c.GuildServer).Returns(guildServer.Object);

        var (player, output) = PlayerTestHelper.CreateRemotePlayer(gameContext.Object, clientVersion);
        player.Account = account;
        return (player, output);
    }
}
