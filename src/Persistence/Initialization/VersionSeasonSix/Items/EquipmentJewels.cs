// <copyright file="EquipmentJewels.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Items;

using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.ItemRarities;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence.Initialization.Properties;

/// <summary>
/// Initializes the jewels of luck, excellent, socket, level, mystery, rebirth and cleansing, and the rarities.
/// Everything which exists already is left alone.
/// </summary>
public class EquipmentJewels : InitializerBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EquipmentJewels"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public EquipmentJewels(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc />
    public override void Initialize()
    {
        this.AddJewel(ItemConstants.JewelOfLuck, LocalizedString.FromResource(() => ItemNames.JewelOfLuck));
        this.AddJewel(ItemConstants.JewelOfExcellent, LocalizedString.FromResource(() => ItemNames.JewelOfExcellent));
        this.AddJewel(ItemConstants.JewelOfSocket, LocalizedString.FromResource(() => ItemNames.JewelOfSocket));
        this.AddJewel(ItemConstants.JewelOfLevel, LocalizedString.FromResource(() => ItemNames.JewelOfLevel));
        this.AddJewel(ItemConstants.JewelOfMystery, LocalizedString.FromResource(() => ItemNames.JewelOfMystery));
        this.AddJewel(ItemConstants.JewelOfRebirth, LocalizedString.FromResource(() => ItemNames.JewelOfRebirth));
        this.AddJewel(ItemConstants.JewelOfCleansing, LocalizedString.FromResource(() => ItemNames.JewelOfCleansing));
        this.AddRarities();
    }

    private void AddJewel(ItemIdentifier identifier, LocalizedString name)
    {
        if (this.GameConfiguration.Items.Any(item => item.Group == identifier.Group && item.Number == identifier.Number))
        {
            return;
        }

        var jewel = this.Context.CreateNew<ItemDefinition>();
        jewel.Name = name;
        jewel.Group = (byte)identifier.Group;
        jewel.Number = identifier.Number!.Value;
        jewel.DropsFromMonsters = false;
        jewel.DropLevel = 150;
        jewel.Durability = 1;
        jewel.Width = 1;
        jewel.Height = 1;
        jewel.Value = 25;
        jewel.SetGuid(jewel.Group, jewel.Number);
        this.GameConfiguration.Items.Add(jewel);
    }

    private void AddRarities()
    {
        if (this.GameConfiguration.ItemOptionTypes.FirstOrDefault(type => type == ItemOptionTypes.Rarity) is not { } rarityType)
        {
            rarityType = this.Context.CreateNew<ItemOptionType>();
            rarityType.Id = ItemOptionTypes.Rarity.Id;
            rarityType.Name = LocalizedString.FromResource(() => ItemOptionTypeNames.RarityOption);
            rarityType.Description = ItemOptionTypes.Rarity.Description;
            rarityType.IsVisible = ItemOptionTypes.Rarity.IsVisible;
            this.GameConfiguration.ItemOptionTypes.Add(rarityType);
        }

        var definition = this.GameConfiguration.ItemOptions.FirstOrDefault(options => options.PossibleOptions.Any(option => option.OptionType == ItemOptionTypes.Rarity));
        if (definition is null)
        {
            definition = this.Context.CreateNew<ItemOptionDefinition>();
            definition.SetGuid(ItemOptionDefinitionNumbers.Rarities);
            definition.Name = LocalizedString.FromResource(() => ItemOptionNames.Rarities);
            definition.MaximumOptionsPerItem = ItemRarityExtensions.MaximumRarities;
            this.GameConfiguration.ItemOptions.Add(definition);
        }

        foreach (var rarity in ItemRarityCatalog.All)
        {
            var number = (short)rarity.Kind;
            if (definition.PossibleOptions.Any(option => option.Number == number))
            {
                continue;
            }

            var option = this.Context.CreateNew<IncreasableItemOption>();
            option.SetGuid(ItemOptionDefinitionNumbers.Rarities, number);
            option.OptionType = rarityType;
            option.Number = number;
            option.Weight = rarity.Weight;
            definition.PossibleOptions.Add(option);
        }
    }
}
