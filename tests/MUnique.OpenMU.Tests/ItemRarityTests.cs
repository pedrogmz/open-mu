// <copyright file="ItemRarityTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MUnique.OpenMU.AttributeSystem;
using MUnique.OpenMU.DataModel;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.ItemCrafting;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.ItemRarities;
using MUnique.OpenMU.GameLogic.NPC;
using MUnique.OpenMU.GameLogic.PlayerActions.Craftings;
using MUnique.OpenMU.GameLogic.PlayerActions.ItemConsumeActions;
using MUnique.OpenMU.GameLogic.PlayerActions.Items;
using MUnique.OpenMU.GameServer.RemoteView;
using MUnique.OpenMU.Pathfinding;
using MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;
using MUnique.OpenMU.Persistence.InMemory;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Tests the jewels which change a piece of equipment, and the rarities of the jewel of mystery.
/// </summary>
[TestFixture]
public class ItemRarityTests
{
    private const byte InventorySlot = 12;

    private GameConfiguration _gameConfiguration = null!;

    private GameContext _gameContext = null!;

    /// <summary>
    /// Initializes the season 6 data.
    /// </summary>
    [OneTimeSetUp]
    public async ValueTask SetupAsync()
    {
        var contextProvider = new InMemoryPersistenceContextProvider();
        await new DataInitialization(contextProvider, new NullLoggerFactory()).CreateInitialDataAsync(0, false).ConfigureAwait(false);
        this._gameConfiguration = (await contextProvider.CreateNewConfigurationContext().GetAsync<GameConfiguration>().ConfigureAwait(false)).First();

        var mapInitializer = new MapInitializer(this._gameConfiguration, new NullLogger<MapInitializer>(), NullDropGenerator.Instance, null);
        this._gameContext = new GameContext(this._gameConfiguration, contextProvider, mapInitializer, new NullLoggerFactory(), new PlugInManager(null, new NullLoggerFactory(), null, null), NullDropGenerator.Instance, new ConfigurationChangeMediator());
        mapInitializer.PlugInManager = this._gameContext.PlugInManager;
        mapInitializer.PathFinderPool = this._gameContext.PathFinderPool;
        this._gameContext.FeaturePlugIns.AddPlugIn(
            new ItemRarityFeaturePlugIn
            {
                Configuration = new ItemRarityConfiguration
                {
                    MaximumChancePercentage = 100,
                    MonsterCooldown = TimeSpan.Zero,
                    PlayerCooldown = TimeSpan.Zero,
                    SuddenBerserkCooldown = TimeSpan.Zero,
                },
            },
            true);
    }

    /// <summary>
    /// The numbers of the rarities fit into the byte of the network message, and a better roll never has a worse value.
    /// </summary>
    [Test]
    public void CatalogIsConsistent()
    {
        Assert.That(ItemRarityCatalog.All, Has.Count.EqualTo(141));
        Assert.That(ItemRarityCatalog.All.Select(r => r.Kind), Is.Unique);
        foreach (var rarity in ItemRarityCatalog.All)
        {
            Assert.That((int)rarity.Kind, Is.InRange(1, 255));
            Assert.That(ItemRarityCatalog.Find((int)rarity.Kind), Is.SameAs(rarity));
            Assert.That(Enumerable.Range(1, 100).Select(rarity.GetValue), Is.Ordered, rarity.Kind.ToString());
            if (!rarity.IsFixed)
            {
                Assert.That(rarity.GetValue(1), Is.EqualTo(rarity.MinimumTenths / 10f));
                Assert.That(rarity.GetValue(100), Is.EqualTo(rarity.MaximumTenths / 10f));
            }
        }
    }

    /// <summary>
    /// The jewel of luck adds the option once.
    /// </summary>
    [Test]
    public async Task LuckIsAddedOnceAsync()
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var sword = await this.AddItemAsync(player, 0, 0).ConfigureAwait(false);

        Assert.That(await UseAsync(player, new LuckJewelConsumeHandlerPlugIn(CreateRandomizer()), sword).ConfigureAwait(false), Is.True);
        Assert.That(sword.ItemOptions.Count(o => o.ItemOption!.OptionType == ItemOptionTypes.Luck), Is.EqualTo(1));
        Assert.That(await UseAsync(player, new LuckJewelConsumeHandlerPlugIn(CreateRandomizer()), sword).ConfigureAwait(false), Is.False);
    }

    /// <summary>
    /// The jewel of excellent adds every option once, and then can't be used anymore.
    /// </summary>
    /// <param name="group">The item group.</param>
    /// <param name="number">The item number.</param>
    [TestCase(0, 0)]
    [TestCase(8, 0)]
    [TestCase(12, 3)]
    public async Task ExcellentAddsAllMissingOptionsAsync(byte group, short number)
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var item = await this.AddItemAsync(player, group, number).ConfigureAwait(false);
        var possible = item.Definition!.PossibleItemOptions.SelectMany(o => o.PossibleOptions).Count(o => o.OptionType == ItemOptionTypes.Excellent || o.OptionType == ItemOptionTypes.Wing);
        var handler = new ExcellentJewelConsumeHandlerPlugIn(CreateRandomizer());

        for (var i = 0; i < possible; i++)
        {
            Assert.That(await UseAsync(player, handler, item).ConfigureAwait(false), Is.True);
        }

        Assert.That(possible, Is.GreaterThan(0));
        Assert.That(item.ItemOptions.Select(o => o.ItemOption), Is.Unique);
        Assert.That(item.ItemOptions, Has.Count.EqualTo(possible));
        Assert.That(await UseAsync(player, handler, item).ConfigureAwait(false), Is.False);
    }

    /// <summary>
    /// The jewel of level raises from +9 to +15, and a failure costs one level, but never one below +9.
    /// </summary>
    /// <param name="level">The level before.</param>
    /// <param name="success">Whether it succeeds.</param>
    /// <param name="consumed">Whether the jewel is used up.</param>
    /// <param name="expected">The level afterwards.</param>
    [TestCase(8, true, false, 8)]
    [TestCase(9, true, true, 10)]
    [TestCase(14, true, true, 15)]
    [TestCase(15, true, false, 15)]
    [TestCase(9, false, true, 9)]
    [TestCase(10, false, true, 9)]
    [TestCase(14, false, true, 13)]
    public async Task LevelAsync(byte level, bool success, bool consumed, byte expected)
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var sword = await this.AddItemAsync(player, 0, 0).ConfigureAwait(false);
        sword.Level = level;

        Assert.That(await UseAsync(player, new LevelJewelConsumeHandlerPlugIn(CreateRandomizer(success)), sword).ConfigureAwait(false), Is.EqualTo(consumed));
        Assert.That(sword.Level, Is.EqualTo(expected));
    }

    /// <summary>
    /// The jewel of level succeeds in 75 % of the cases, and always on an item with luck.
    /// </summary>
    /// <param name="withLuck">If set to <c>true</c>, the item has luck.</param>
    /// <param name="expectedPercentage">The expected success rate.</param>
    [TestCase(false, 75)]
    [TestCase(true, 100)]
    public async Task LevelSuccessRateAsync(bool withLuck, int expectedPercentage)
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var sword = await this.AddItemAsync(player, 0, 0).ConfigureAwait(false);
        sword.Level = 9;
        if (withLuck)
        {
            await UseAsync(player, new LuckJewelConsumeHandlerPlugIn(CreateRandomizer()), sword).ConfigureAwait(false);
        }

        var randomizer = new Mock<IRandomizer>();
        randomizer.Setup(r => r.NextRandomBool(It.IsAny<int>())).Returns(true);
        await UseAsync(player, new LevelJewelConsumeHandlerPlugIn(randomizer.Object), sword).ConfigureAwait(false);

        randomizer.Verify(r => r.NextRandomBool(expectedPercentage), Times.Once);
        Assert.That(sword.Level, Is.EqualTo(10));
    }

    /// <summary>
    /// The jewel of socket works on items which normally have no sockets, and the client gets to see them.
    /// </summary>
    /// <param name="group">The item group.</param>
    /// <param name="number">The item number.</param>
    [TestCase(0, 0)]
    [TestCase(8, 0)]
    [TestCase(13, 0)]
    [TestCase(13, 37)]
    public async Task SocketsAreAddedAndSerializedAsync(byte group, short number)
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var item = await this.AddItemAsync(player, group, number).ConfigureAwait(false);
        var handler = new SocketJewelConsumeHandlerPlugIn(CreateRandomizer());
        for (var i = 1; i <= 5; i++)
        {
            Assert.That(await UseAsync(player, handler, item).ConfigureAwait(false), Is.True);
            Assert.That(item.SocketCount, Is.EqualTo(i));
        }

        Assert.That(await UseAsync(player, handler, item).ConfigureAwait(false), Is.False);
        Assert.That(this.SerializeAndRead(player, item).SocketCount, Is.EqualTo(5));
    }

    /// <summary>
    /// The seeds of the fitting elements can be mounted on, and removed from, an item with a socket of the jewel.
    /// </summary>
    /// <param name="group">The item group.</param>
    /// <param name="number">The item number.</param>
    /// <param name="sphereNumber">The number of the seed sphere.</param>
    /// <param name="fits">Whether the element fits.</param>
    [TestCase(0, 0, 100, true)]
    [TestCase(0, 0, 101, false)]
    [TestCase(8, 0, 100, false)]
    [TestCase(8, 0, 101, true)]
    [TestCase(13, 0, 101, true)]
    public async Task SeedsCanBeMountedAsync(byte group, short number, short sphereNumber, bool fits)
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var mount = new MountSeedSphereCrafting(this.GetCraftingSettings<MountSeedSphereCrafting>());
        var item = await this.AddToMixAsync(player, group, number).ConfigureAwait(false);
        await this.AddToMixAsync(player, 12, sphereNumber).ConfigureAwait(false);
        await this.AddToMixAsync(player, 12, 15).ConfigureAwait(false);
        await this.AddToMixAsync(player, 14, 22).ConfigureAwait(false);

        Assert.That(mount.TryGetRequiredItems(player, out _, out _), Is.Not.Null, "without a socket");
        item.SocketCount = 1;
        Assert.That(mount.TryGetRequiredItems(player, out _, out _), fits ? Is.Null : Is.Not.Null);
        if (!fits)
        {
            return;
        }

        player.Money = 100_000_000;
        await mount.DoMixAsync(player, 0).ConfigureAwait(false);
        Assert.That(item.ItemOptions.Count(o => o.ItemOption!.OptionType == ItemOptionTypes.SocketOption), Is.EqualTo(1));
        var expected = item.ItemOptions.Single(o => o.ItemOption!.OptionType == ItemOptionTypes.SocketOption);
        var read = this.SerializeAndRead(player, item).ItemOptions.Single(o => o.ItemOption!.OptionType == ItemOptionTypes.SocketOption);
        Assert.That(read.ItemOption, Is.SameAs(expected.ItemOption));

        var remove = new RemoveSeedSphereCrafting(this.GetCraftingSettings<RemoveSeedSphereCrafting>());
        Assert.That(remove.TryGetRequiredItems(player, out _, out _), Is.Null);
    }

    /// <summary>
    /// An item never gets more than two rarities, nor the same one twice, and only those for its kind of equipment.
    /// </summary>
    /// <param name="group">The item group.</param>
    /// <param name="number">The item number.</param>
    /// <param name="target">The kind of equipment.</param>
    [TestCase(0, 0, ItemRarityTargets.Weapon)]
    [TestCase(6, 0, ItemRarityTargets.Shield)]
    [TestCase(8, 0, ItemRarityTargets.Armor)]
    [TestCase(12, 3, ItemRarityTargets.Wings)]
    [TestCase(13, 0, ItemRarityTargets.Pet)]
    [TestCase(13, 4, ItemRarityTargets.Pet)]
    [TestCase(13, 8, ItemRarityTargets.Jewelry)]
    [TestCase(13, 12, ItemRarityTargets.Jewelry)]
    public async Task MysteryAddsUpToTwoRaritiesAsync(byte group, short number, ItemRarityTargets target)
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var item = await this.AddItemAsync(player, group, number).ConfigureAwait(false);
        var hadSkill = item.HasSkill;
        var handler = new MysteryJewelConsumeHandlerPlugIn();

        Assert.That(item.GetRarityTarget(), Is.EqualTo(target));
        for (var i = 1; i <= 300; i++)
        {
            Assert.That(await UseAsync(player, handler, item).ConfigureAwait(false), Is.True);
            if (i > 1)
            {
                // With two rarities, the jewel can't be used and is kept. After one is removed, it works again.
                var before = item.GetRarities().Select(r => (r.ItemOption!.Number, r.Level)).ToList();
                Assert.That(before, Has.Count.EqualTo(2));
                Assert.That(await UseAsync(player, handler, item).ConfigureAwait(false), Is.False);
                Assert.That(item.GetRarities().Select(r => (r.ItemOption!.Number, r.Level)), Is.EqualTo(before));
            }

            var rarities = item.GetRarities();
            Assert.That(rarities.Select(r => r.Index), Is.EqualTo(Enumerable.Range(0, rarities.Count)));
            Assert.That(rarities.Select(r => r.ItemOption!.Number), Is.Unique);
            Assert.That(rarities, Has.All.Matches<ItemOptionLink>(r => (r.GetRarityDefinition()!.Targets & target) != 0 && r.Level is >= 1 and <= 100));
            Assert.That(item.HasSkill, Is.EqualTo(hadSkill || item.GetRarityValue(ItemRarityKind.Awakening) > 0));
            if (i > 1)
            {
                Assert.That(item.TryRemoveWorstRarity(), Is.True);
            }
        }
    }

    /// <summary>
    /// Jewels, ammunition and other things can't get a rarity.
    /// </summary>
    /// <param name="group">The item group.</param>
    /// <param name="number">The item number.</param>
    [TestCase(14, 13)]
    [TestCase(4, 7)]
    [TestCase(4, 15)]
    public async Task MysteryNeedsEquipmentAsync(byte group, short number)
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var item = await this.AddItemAsync(player, group, number).ConfigureAwait(false);

        Assert.That(await UseAsync(player, new MysteryJewelConsumeHandlerPlugIn(), item).ConfigureAwait(false), Is.False);
        Assert.That(await UseAsync(player, new SocketJewelConsumeHandlerPlugIn(), item).ConfigureAwait(false), Is.False);
    }

    /// <summary>
    /// The jewel of rebirth only rolls the worse rarity again.
    /// </summary>
    [Test]
    public async Task RebirthRollsTheWorstRarityAgainAsync()
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var sword = await this.AddItemAsync(player, 0, 0).ConfigureAwait(false);
        Assert.That(await UseAsync(player, new RebirthJewelConsumeHandlerPlugIn(), sword).ConfigureAwait(false), Is.False);
        this.AddRarity(player, sword, ItemRarityKind.Glass, 90, 0);
        this.AddRarity(player, sword, ItemRarityKind.Pierce, 10, 1);
        var randomizer = new Mock<IRandomizer>();
        randomizer.Setup(r => r.NextRandomBool(It.IsAny<int>())).Returns(true);
        randomizer.Setup(r => r.NextInt(It.IsAny<int>(), It.IsAny<int>())).Returns(7000);

        Assert.That(await UseAsync(player, new RebirthJewelConsumeHandlerPlugIn(randomizer.Object), sword).ConfigureAwait(false), Is.True);

        Assert.That(sword.GetRarities().Select(r => ((ItemRarityKind)r.ItemOption!.Number, r.Level)), Is.EqualTo(new[] { (ItemRarityKind.Glass, 90), (ItemRarityKind.Pierce, 49) }));
    }

    /// <summary>
    /// The jewel of cleansing removes the worse rarity, and nothing else.
    /// </summary>
    [Test]
    public async Task CleansingRemovesTheWorstRarityAsync()
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var sword = await this.AddItemAsync(player, 0, 0).ConfigureAwait(false);
        await UseAsync(player, new LuckJewelConsumeHandlerPlugIn(CreateRandomizer()), sword).ConfigureAwait(false);
        this.AddRarity(player, sword, ItemRarityKind.Glass, 90, 0);
        this.AddRarity(player, sword, ItemRarityKind.Pierce, 10, 1);
        var handler = new CleansingJewelConsumeHandlerPlugIn();

        Assert.That(await UseAsync(player, handler, sword).ConfigureAwait(false), Is.True);
        Assert.That(sword.GetRarities().Select(r => (ItemRarityKind)r.ItemOption!.Number), Is.EqualTo(new[] { ItemRarityKind.Glass }));
        Assert.That(await UseAsync(player, handler, sword).ConfigureAwait(false), Is.True);
        Assert.That(await UseAsync(player, handler, sword).ConfigureAwait(false), Is.False);
        Assert.That(sword.ItemOptions, Has.Count.EqualTo(1));
    }

    /// <summary>
    /// A jewel which fails is used up, without changing the item.
    /// </summary>
    [Test]
    public async Task FailureUsesUpTheJewelAsync()
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var sword = await this.AddItemAsync(player, 0, 0).ConfigureAwait(false);

        Assert.That(await UseAsync(player, new MysteryJewelConsumeHandlerPlugIn(CreateRandomizer(false)), sword).ConfigureAwait(false), Is.True);
        Assert.That(sword.ItemOptions, Is.Empty);
    }

    /// <summary>
    /// The largest possible item fits into the needed space, and the level, the sockets and the rarities stay the same.
    /// </summary>
    [Test]
    public async Task RaritiesSurviveSerializationAsync()
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var sword = await this.AddItemAsync(player, 0, 0).ConfigureAwait(false);
        sword.Level = 15;
        sword.SocketCount = 5;
        this.AddRarity(player, sword, ItemRarityKind.Mask, 100, 0);
        this.AddRarity(player, sword, ItemRarityKind.Glass, 37, 1);

        var serializer = new ItemSerializerExtended();
        var data = new byte[serializer.NeededSpace];
        var length = serializer.SerializeItem(data, sword);
        var read = this.SerializeAndRead(player, sword);

        Assert.That(data.Skip(length - 5).Take(5), Is.EqualTo(new byte[] { 2, (byte)ItemRarityKind.Mask, 100, (byte)ItemRarityKind.Glass, 37 }));
        Assert.That(data[2], Is.EqualTo(0x20 | 15));
        Assert.That(read.Level, Is.EqualTo(15));
        Assert.That(read.SocketCount, Is.EqualTo(5));
        Assert.That(read.GetRarities().Select(r => (r.ItemOption!.Number, r.Level)), Is.EqualTo(sword.GetRarities().Select(r => (r.ItemOption!.Number, r.Level))));
    }

    /// <summary>
    /// An item without a rarity is sent as before.
    /// </summary>
    [Test]
    public async Task ItemWithoutRaritiesKeepsItsFormatAsync()
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var sword = await this.AddItemAsync(player, 0, 0).ConfigureAwait(false);
        sword.Level = 13;
        var data = new byte[20];

        Assert.That(new ItemSerializerExtended().SerializeItem(data, sword), Is.EqualTo(5));
        Assert.That(data[2], Is.EqualTo(13));
    }

    /// <summary>
    /// Every rarity has an effect of some kind which can be used in a fight against a monster and another player, as attacker and as defender.
    /// </summary>
    /// <param name="kind">The rarity.</param>
    [TestCaseSource(nameof(AllKinds))]
    public async Task RarityWorksInFightsAsync(ItemRarityKind kind)
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        var opponent = await this.CreatePlayerAsync().ConfigureAwait(false);
        var terrain = player.CurrentMap!.Terrain;
        player.Position = (from x in Enumerable.Range(100, 100)
                           from y in Enumerable.Range(100, 100)
                           where terrain.WalkMap[x, y] && !terrain.SafezoneMap[x, y]
                           select new Point((byte)x, (byte)y)).First();
        opponent.Position = player.Position;
        var sword = player.PersistenceContext.CreateNew<Item>();
        sword.Definition = this.GetDefinition(0, 0);
        sword.Durability = 20;
        this.AddRarity(player, sword, kind, 100, 0);
        var defenseBefore = player.Attributes![Stats.DefenseFinal];
        Assert.That(await player.Inventory!.AddItemAsync(InventoryConstants.LeftHandSlot, sword).ConfigureAwait(false), Is.True);
        for (var i = 0; i < 100 && player.ItemRarities[kind] <= 0; i++)
        {
            await Task.Delay(10).ConfigureAwait(false);
        }

        Assert.That(player.ItemRarities[kind], Is.EqualTo(ItemRarityCatalog.Find((int)kind)!.GetValue(100)));
        if (kind is ItemRarityKind.Glass or ItemRarityKind.BuffBerserker)
        {
            Assert.That(player.Attributes[Stats.DefenseFinal], Is.EqualTo(defenseBefore * 0.8f).Within(0.01f));
        }

        var plugIn = this._gameContext.FeaturePlugIns.GetPlugIn<ItemRarityFeaturePlugIn>()!;
        var hit = new HitInfo(20, 0, DamageAttributes.Undefined);
        for (var i = 0; i < 15; i++)
        {
            var monster = this.CreateMonster(player);
            await player.CurrentMap!.AddAsync(monster).ConfigureAwait(false);
            player.Attributes[Stats.CurrentHealth] = i % 2 == 0 ? player.Attributes[Stats.MaximumHealth] : 5;
            opponent.Attributes![Stats.CurrentHealth] = opponent.Attributes[Stats.MaximumHealth];

            await monster.AttackByAsync(player, null, false).ConfigureAwait(false);
            await plugIn.AttackerHitTargetAsync(player, monster, hit, null).ConfigureAwait(false);
            await plugIn.AttackerHitTargetAsync(player, opponent, hit, null).ConfigureAwait(false);
            await plugIn.AttackableGotHitAsync(player, monster, hit).ConfigureAwait(false);
            await plugIn.AttackableGotHitAsync(player, opponent, hit).ConfigureAwait(false);
            await plugIn.AttackableGotKilledAsync(monster, player).ConfigureAwait(false);
            await plugIn.AttackableGotKilledAsync(opponent, player).ConfigureAwait(false);
            await player.CurrentMap.RemoveAsync(monster).ConfigureAwait(false);
        }

        Assert.That(float.IsFinite(player.Attributes[Stats.CurrentHealth]), Is.True);

        await player.Inventory.RemoveItemAsync(sword).ConfigureAwait(false);
        for (var i = 0; i < 100 && player.ItemRarities.HasAny; i++)
        {
            await Task.Delay(10).ConfigureAwait(false);
        }

        Assert.That(player.ItemRarities.HasAny, Is.False);
        Assert.That(player.Attributes[Stats.DefenseFinal], Is.EqualTo(defenseBefore).Within(0.01f));
        await player.CurrentMap!.RemoveAsync(player).ConfigureAwait(false);
        await opponent.CurrentMap!.RemoveAsync(opponent).ConfigureAwait(false);
    }

    /// <summary>
    /// The damage of an attack is changed by the rarity of the attacker, and prevented by the one of the defender.
    /// </summary>
    [Test]
    public async Task DamageIsModifiedAsync()
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        player.Position = new Point(100, 100);
        var monster = this.CreateMonster(player);
        Assert.That(ItemRarityCombat.ModifyDamage(player, monster, null, 1000), Is.EqualTo(1000));

        var item = player.PersistenceContext.CreateNew<Item>();
        item.Definition = this.GetDefinition(0, 0);
        item.Durability = 20;
        this.AddRarity(player, item, ItemRarityKind.Coward, 100, 0);
        player.ItemRarities.Update([item]);
        var bonus = ItemRarityCatalog.Find((int)ItemRarityKind.Coward)!.GetValue(100);
        Assert.That(ItemRarityCombat.ModifyDamage(player, monster, null, 1000), Is.EqualTo(1000 + (bonus * 10)).Within(1));

        var opponent = await this.CreatePlayerAsync().ConfigureAwait(false);
        Assert.That(ItemRarityCombat.ModifyDamage(player, opponent, null, 1000), Is.EqualTo(700).Within(1));
        Assert.That(ItemRarityCombat.ModifyDamage(player, opponent, null, 0), Is.Zero);
    }

    /// <summary>
    /// A skill which is granted by a rarity can be used without its own requirements, but only while the item is worn.
    /// </summary>
    /// <param name="kind">The rarity.</param>
    /// <param name="skillNumber">The number of the granted skill.</param>
    [TestCase(ItemRarityKind.SkillSwellLife, 48)]
    [TestCase(ItemRarityKind.SkillSoulBarrier, 16)]
    [TestCase(ItemRarityKind.SkillGreaterDamage, 28)]
    [TestCase(ItemRarityKind.SkillGreaterDefense, 27)]
    [TestCase(ItemRarityKind.SkillHeal, 26)]
    public async Task GrantedSkillNeedsNoRequirementsAsync(ItemRarityKind kind, short skillNumber)
    {
        var player = await this.CreatePlayerAsync().ConfigureAwait(false);
        player.Attributes!.AddElement(new SimpleElement(1000, AggregateType.AddRaw), Stats.MaximumMana);
        player.Attributes[Stats.CurrentMana] = 1000;
        player.Attributes.AddElement(new SimpleElement(1000, AggregateType.AddRaw), Stats.CurrentAbility);
        var entry = player.PersistenceContext.CreateNew<SkillEntry>();
        entry.Skill = this._gameConfiguration.Skills.Single(skill => skill.Number == skillNumber);
        Assert.That(player.CompliesRequirements(entry.Skill), Is.False);
        Assert.That(await player.TryConsumeForSkillAsync(entry).ConfigureAwait(false), Is.False);

        var item = player.PersistenceContext.CreateNew<Item>();
        item.Definition = this.GetDefinition(0, 0);
        item.Durability = 20;
        this.AddRarity(player, item, kind, 100, 0);
        player.ItemRarities.Update([item]);
        Assert.That(await player.TryConsumeForSkillAsync(entry).ConfigureAwait(false), Is.True);

        player.ItemRarities.Update([]);
        Assert.That(await player.TryConsumeForSkillAsync(entry).ConfigureAwait(false), Is.False);
    }

    private static IEnumerable<ItemRarityKind> AllKinds() => ItemRarityCatalog.All.Select(rarity => rarity.Kind);

    private static IRandomizer CreateRandomizer(bool success = true)
    {
        var randomizer = new Mock<IRandomizer>();
        randomizer.Setup(r => r.NextRandomBool(It.IsAny<int>())).Returns(success);
        return randomizer.Object;
    }

    private static async ValueTask<bool> UseAsync(Player player, IItemConsumeHandlerPlugIn handler, Item target)
    {
        var jewel = player.PersistenceContext.CreateNew<Item>();
        jewel.Definition = player.GameContext.Configuration.Items.Single(i => i.Group == handler.Key.Group && i.Number == handler.Key.Number);
        jewel.Durability = 1;
        var consumed = await handler.ConsumeItemAsync(player, jewel, target, FruitUsage.Undefined).ConfigureAwait(false);
        Assert.That(jewel.Durability, Is.EqualTo(consumed ? 0 : 1));
        return consumed;
    }

    private ItemDefinition GetDefinition(byte group, short number) => this._gameConfiguration.Items.Single(i => i.Group == group && i.Number == number);

    private ValueTask<Player> CreatePlayerAsync() => PlayerTestHelper.CreatePlayerAsync(
        this._gameContext,
        character =>
        {
            // A walkable place in Lorencia.
            character.PositionX = 140;
            character.PositionY = 125;
            character.CharacterClass!.BaseAttributeValues.Add(new ConstValueAttribute(100, Stats.DefenseFinal));
        });

    private async ValueTask<Item> AddItemAsync(Player player, byte group, short number)
    {
        var item = player.PersistenceContext.CreateNew<Item>();
        item.Definition = this.GetDefinition(group, number);
        item.Durability = 1;
        Assert.That(await player.Inventory!.AddItemAsync(InventorySlot, item).ConfigureAwait(false), Is.True);
        return item;
    }

    private async ValueTask<Item> AddToMixAsync(Player player, byte group, short number)
    {
        var item = player.PersistenceContext.CreateNew<Item>();
        item.Definition = this.GetDefinition(group, number);
        item.Durability = 1;
        Assert.That(await player.TemporaryStorage!.AddItemAsync(item).ConfigureAwait(false), Is.True);
        return item;
    }

    private void AddRarity(Player player, Item item, ItemRarityKind kind, int roll, int index)
    {
        var link = player.PersistenceContext.CreateNew<ItemOptionLink>();
        link.ItemOption = this._gameConfiguration.ItemOptions.SelectMany(o => o.PossibleOptions).Single(o => o.OptionType == ItemOptionTypes.Rarity && o.Number == (int)kind);
        link.Level = roll;
        link.Index = index;
        item.ItemOptions.Add(link);
    }

    private Item SerializeAndRead(Player player, Item item)
    {
        var serializer = new ItemSerializerExtended();
        var data = new byte[serializer.NeededSpace];
        serializer.SerializeItem(data, item);
        return serializer.DeserializeItem(data, this._gameConfiguration, player.PersistenceContext);
    }

    private SimpleCraftingSettings GetCraftingSettings<T>()
        where T : SimpleItemCraftingHandler
        => this._gameConfiguration.Monsters
            .SelectMany(m => m.ItemCraftings)
            .First(c => c.ItemCraftingHandlerClassName == typeof(T).FullName)
            .SimpleCraftingSettings!;

    private Monster CreateMonster(Player player)
    {
        var definition = this._gameConfiguration.Monsters.First(m => m.Number == 3);
        var map = player.CurrentMap!;
        var spawnArea = new MonsterSpawnArea
        {
            MonsterDefinition = definition,
            GameMap = map.Definition,
            X1 = player.Position.X,
            Y1 = player.Position.Y,
            X2 = player.Position.X,
            Y2 = player.Position.Y,
            Quantity = 1,
        };
        var monster = new Monster(spawnArea, definition, map, NullDropGenerator.Instance, new Mock<INpcIntelligence>().Object, this._gameContext.PlugInManager, this._gameContext.PathFinderPool);
        monster.Initialize();
        return monster;
    }
}
