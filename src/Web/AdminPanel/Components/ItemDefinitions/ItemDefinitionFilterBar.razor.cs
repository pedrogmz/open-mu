// <copyright file="ItemDefinitionFilterBar.razor.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Components.ItemDefinitions;

using System.Globalization;
using Microsoft.AspNetCore.Components;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.Web.AdminPanel.Properties;

/// <summary>
/// The selection of the filters of the list of item definitions.
/// </summary>
public partial class ItemDefinitionFilterBar : ComponentBase
{
    private IReadOnlyList<CharacterClassLine> _lines = [];

    private bool _isExpanded;

    /// <summary>
    /// Gets or sets the selected filters.
    /// </summary>
    [Parameter]
    [EditorRequired]
    public ItemDefinitionFilter Value { get; set; } = ItemDefinitionFilter.None;

    /// <summary>
    /// Gets or sets the callback which is invoked when another filter was selected.
    /// </summary>
    [Parameter]
    public EventCallback<ItemDefinitionFilter> ValueChanged { get; set; }

    /// <summary>
    /// Gets or sets the character classes which can be selected.
    /// </summary>
    [Parameter]
    [EditorRequired]
    public IEnumerable<CharacterClass> Classes { get; set; } = [];

    /// <summary>
    /// Gets or sets the item groups which can be selected.
    /// </summary>
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<byte> Groups { get; set; } = [];

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        // When the user returns from editing an item, the selected filters should be visible.
        this._isExpanded = this.Value.AdditionalCount > 0;
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        this._lines = CharacterClassLine.Create(this.Classes);
    }

    /// <summary>
    /// Gets the name of an item group.
    /// </summary>
    /// <param name="group">The <see cref="ItemDefinition.Group"/>.</param>
    /// <returns>The name of the item group.</returns>
    /// <remarks>
    /// The groups have no name in the configuration. Their meaning is fixed by the game client.
    /// </remarks>
    private static string GetGroupName(byte group)
    {
        return group switch
        {
            0 => Resources.ItemGroupSwords,
            1 => Resources.ItemGroupAxes,
            2 => Resources.ItemGroupMaces,
            3 => Resources.ItemGroupSpears,
            4 => Resources.ItemGroupBows,
            5 => Resources.ItemGroupStaffs,
            6 => Resources.ItemGroupShields,
            7 => Resources.ItemGroupHelms,
            8 => Resources.ItemGroupArmors,
            9 => Resources.ItemGroupPants,
            10 => Resources.ItemGroupGloves,
            11 => Resources.ItemGroupBoots,
            12 => Resources.ItemGroupWings,
            13 => Resources.ItemGroupPets,
            14 => Resources.ItemGroupJewels,
            15 => Resources.ItemGroupScrolls,
            _ => string.Format(CultureInfo.CurrentCulture, Resources.ItemGroupOtherFormat, group),
        };
    }

    private static string GetCaption(ItemFeature value)
    {
        return value switch
        {
            ItemFeature.Sockets => Resources.ItemFeatureSockets,
            ItemFeature.Ancient => Resources.ItemFeatureAncient,
            ItemFeature.Skill => Resources.ItemFeatureSkill,
            ItemFeature.Ammunition => Resources.ItemFeatureAmmunition,
            _ => value.ToString(),
        };
    }

    private static string GetCaption(ItemRestriction value)
    {
        return value switch
        {
            ItemRestriction.NotTradable => Resources.ItemRestrictionNotTradable,
            ItemRestriction.NotDroppable => Resources.ItemRestrictionNotDroppable,
            ItemRestriction.NotStorable => Resources.ItemRestrictionNotStorable,
            ItemRestriction.NotSellableToNpc => Resources.ItemRestrictionNotSellableToNpc,
            ItemRestriction.NotSellableInStore => Resources.ItemRestrictionNotSellableInStore,
            ItemRestriction.BoundToCharacter => Resources.ItemRestrictionBoundToCharacter,
            ItemRestriction.QuestItem => Resources.ItemRestrictionQuestItem,
            _ => value.ToString(),
        };
    }

    private Task OnClassChangedAsync(ChangeEventArgs args)
    {
        var classNumber = ItemDefinitionFilter.ParseNumber(args.Value?.ToString());
        return this.ValueChanged.InvokeAsync(this.Value with { ClassNumber = classNumber, IsExclusive = classNumber is not null && this.Value.IsExclusive });
    }
}
