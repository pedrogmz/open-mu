// <copyright file="ItemPicturesTests.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.Tests.ItemEditor;

using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.Web.ItemEditor;
using BasicModel = MUnique.OpenMU.Persistence.BasicModel;

/// <summary>
/// Tests which picture the <see cref="ItemPictures"/> find for an item.
/// </summary>
[TestFixture]
public class ItemPicturesTests
{
    /// <summary>
    /// Tests that the picture of the exact look is used, and otherwise the closest look which has a picture.
    /// </summary>
    /// <param name="existingPictures">The existing pictures, separated by spaces.</param>
    /// <param name="expectedPicture">The expected picture.</param>
    [TestCase("item_7_91_9_e.png item_7_91_9.png item_7_91_0_e.png item_7_91_0.png", "item_7_91_9_e.png")]
    [TestCase("item_7_91_9.png item_7_91_0_e.png item_7_91_0.png", "item_7_91_9.png")]
    [TestCase("item_7_91_0_e.png item_7_91_0.png", "item_7_91_0_e.png")]
    [TestCase("item_7_91_0.png", "item_7_91_0.png")]
    public void ClosestPictureIsFound(string existingPictures, string expectedPicture)
    {
        var pictures = new ItemPictures(existingPictures.Split(' ').Contains);

        Assert.That(pictures.FindAddress(CreateExcellentHelm()), Is.EqualTo($"{ItemPictures.BasePath}/{expectedPicture}"));
    }

    /// <summary>
    /// Tests that an item without any picture has no address.
    /// </summary>
    [Test]
    public void ItemWithoutPictureHasNoAddress()
    {
        var pictures = new ItemPictures("item_7_92_0.png".Equals);

        Assert.That(pictures.FindAddress(CreateExcellentHelm()), Is.Null);
    }

    /// <summary>
    /// Tests that an item without any picture is shown with its translated name.
    /// </summary>
    [Test]
    public void ItemWithoutPictureShowsItsName()
    {
        using var context = new BunitContext();
        context.Services.AddSingleton(new ItemPictures(_ => false));
        var model = CreateExcellentHelm();
        model.Item.Definition!.Name = "Test Helm||xx=Other||@src=ItemNames/TestHelm||@stamp=12345678";

        var component = context.Render<MuItem>(parameters => parameters.Add(item => item.Model, model));

        Assert.That(component.Find(".missing-picture").TextContent, Is.EqualTo("Test Helm"));
    }

    private static ItemViewModel CreateExcellentHelm()
    {
        var slot = new BasicModel.ItemSlotType();
        slot.ItemSlots.Add(2);
        var item = new BasicModel.Item
        {
            Definition = new BasicModel.ItemDefinition { Group = 7, Number = 91, ItemSlot = slot },
            Level = 9,
        };
        item.ItemOptions.Add(new BasicModel.ItemOptionLink
        {
            ItemOption = new BasicModel.IncreasableItemOption { OptionType = ItemOptionTypes.Excellent },
        });
        return new ItemViewModel(null, item);
    }
}
