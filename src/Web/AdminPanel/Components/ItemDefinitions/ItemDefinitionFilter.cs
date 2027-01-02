// <copyright file="ItemDefinitionFilter.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Web.AdminPanel.Components.ItemDefinitions;

using System.Globalization;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.DataModel.Configuration.Items;

/// <summary>
/// The selected filters of the list of item definitions. A filter which is <c>null</c> matches every item.
/// </summary>
public sealed record ItemDefinitionFilter
{
    /// <summary>The name of <see cref="ClassNumber"/> in the address.</summary>
    internal const string ClassKey = "class";

    /// <summary>The name of <see cref="IsExclusive"/> in the address.</summary>
    internal const string ExclusiveKey = "exclusive";

    /// <summary>The name of <see cref="Group"/> in the address.</summary>
    internal const string GroupKey = "group";

    /// <summary>The name of <see cref="IsActive"/> in the address.</summary>
    internal const string ActiveKey = "active";

    /// <summary>The name of <see cref="DropsFromMonsters"/> in the address.</summary>
    internal const string DropsKey = "drops";

    /// <summary>The name of <see cref="MinimumDropLevel"/> in the address.</summary>
    internal const string MinimumDropLevelKey = "minlevel";

    /// <summary>The name of <see cref="MaximumDropLevel"/> in the address.</summary>
    internal const string MaximumDropLevelKey = "maxlevel";

    /// <summary>The name of <see cref="Feature"/> in the address.</summary>
    internal const string FeatureKey = "feature";

    /// <summary>The name of <see cref="Restriction"/> in the address.</summary>
    internal const string RestrictionKey = "restriction";

    /// <summary>
    /// Gets the filter which matches every item.
    /// </summary>
    public static ItemDefinitionFilter None { get; } = new();

    /// <summary>
    /// Gets the <see cref="CharacterClass.Number"/> of the class which can use the item.
    /// </summary>
    public byte? ClassNumber { get; init; }

    /// <summary>
    /// Gets a value indicating whether only the line of the selected class can use the item. Without a class, it has no effect.
    /// </summary>
    public bool IsExclusive { get; init; }

    /// <summary>
    /// Gets the <see cref="ItemDefinition.Group"/>.
    /// </summary>
    public byte? Group { get; init; }

    /// <summary>
    /// Gets the value of <see cref="ItemDefinition.IsActive"/>.
    /// </summary>
    public bool? IsActive { get; init; }

    /// <summary>
    /// Gets the value of <see cref="ItemDefinition.DropsFromMonsters"/>.
    /// </summary>
    public bool? DropsFromMonsters { get; init; }

    /// <summary>
    /// Gets the lowest <see cref="ItemDefinition.DropLevel"/>.
    /// </summary>
    public byte? MinimumDropLevel { get; init; }

    /// <summary>
    /// Gets the highest <see cref="ItemDefinition.DropLevel"/>.
    /// </summary>
    public byte? MaximumDropLevel { get; init; }

    /// <summary>
    /// Gets the feature which the item has.
    /// </summary>
    public ItemFeature? Feature { get; init; }

    /// <summary>
    /// Gets the restriction which the item has.
    /// </summary>
    public ItemRestriction? Restriction { get; init; }

    /// <summary>
    /// Gets the number of selected filters which are only shown after selecting "more filters". The range of the drop level counts as one.
    /// </summary>
    public int AdditionalCount =>
        (this.DropsFromMonsters is null ? 0 : 1)
        + (this.MinimumDropLevel is null && this.MaximumDropLevel is null ? 0 : 1)
        + (this.Feature is null ? 0 : 1)
        + (this.Restriction is null ? 0 : 1);

    /// <summary>
    /// Creates the filter from the query of an address. An invalid value counts as not selected.
    /// </summary>
    /// <param name="query">The values of the query, by their name.</param>
    /// <returns>The created filter.</returns>
    public static ItemDefinitionFilter FromQuery(IReadOnlyDictionary<string, string?> query)
    {
        var classNumber = ParseNumber(query.GetValueOrDefault(ClassKey));
        return new()
        {
            ClassNumber = classNumber,
            IsExclusive = classNumber is not null && ParseBool(query.GetValueOrDefault(ExclusiveKey)) is true,
            Group = ParseNumber(query.GetValueOrDefault(GroupKey)),
            IsActive = ParseBool(query.GetValueOrDefault(ActiveKey)),
            DropsFromMonsters = ParseBool(query.GetValueOrDefault(DropsKey)),
            MinimumDropLevel = ParseNumber(query.GetValueOrDefault(MinimumDropLevelKey)),
            MaximumDropLevel = ParseNumber(query.GetValueOrDefault(MaximumDropLevelKey)),
            Feature = ParseEnum<ItemFeature>(query.GetValueOrDefault(FeatureKey)),
            Restriction = ParseEnum<ItemRestriction>(query.GetValueOrDefault(RestrictionKey)),
        };
    }

    /// <summary>
    /// Gets the values for the query of an address. The value of a filter which isn't selected is <c>null</c>.
    /// </summary>
    /// <returns>The values, by their name.</returns>
    public Dictionary<string, string?> ToQuery()
    {
        return new()
        {
            [ClassKey] = Format(this.ClassNumber),
            [ExclusiveKey] = this.IsExclusive ? Format(true) : null,
            [GroupKey] = Format(this.Group),
            [ActiveKey] = Format(this.IsActive),
            [DropsKey] = Format(this.DropsFromMonsters),
            [MinimumDropLevelKey] = Format(this.MinimumDropLevel),
            [MaximumDropLevelKey] = Format(this.MaximumDropLevel),
            [FeatureKey] = this.Feature?.ToString(),
            [RestrictionKey] = this.Restriction?.ToString(),
        };
    }

    /// <summary>
    /// Filters the items.
    /// </summary>
    /// <param name="items">The items.</param>
    /// <param name="itemSelector">Selects the item definition.</param>
    /// <param name="classes">The configured character classes.</param>
    /// <typeparam name="T">The type of the items.</typeparam>
    /// <returns>The items which match all selected filters.</returns>
    public IEnumerable<T> Apply<T>(IEnumerable<T> items, Func<T, ItemDefinition?> itemSelector, IEnumerable<CharacterClass> classes)
    {
        var exclusiveLine = this.IsExclusive
            ? CharacterClassLine.Create(classes).FirstOrDefault(line => line.Classes.Any(c => c.Number == this.ClassNumber))?.Classes.Select(c => c.Number).ToHashSet()
            : null;
        return items.Where(entry => itemSelector(entry) is { } item
                                    && this.IsMatch(item)
                                    && (exclusiveLine is null || item.QualifiedCharacters.All(c => exclusiveLine.Contains(c.Number))));
    }

    /// <summary>
    /// Parses a number.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The number, or <c>null</c> if the text is no valid number.</returns>
    internal static byte? ParseNumber(string? text)
    {
        return byte.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    /// <summary>
    /// Parses a boolean.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The boolean, or <c>null</c> if the text is no valid boolean.</returns>
    internal static bool? ParseBool(string? text)
    {
        return bool.TryParse(text, out var value) ? value : null;
    }

    /// <summary>
    /// Parses the name of an enum value.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <typeparam name="TEnum">The type of the enum.</typeparam>
    /// <returns>The value, or <c>null</c> if the text is no name of a value.</returns>
    internal static TEnum? ParseEnum<TEnum>(string? text)
        where TEnum : struct, Enum
    {
        return Enum.TryParse<TEnum>(text, out var value) && Enum.IsDefined(value) ? value : null;
    }

    /// <summary>
    /// Formats a value independently of the culture, so that it can be parsed again.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    internal static string? Format(byte? value) => value?.ToString(CultureInfo.InvariantCulture);

    /// <inheritdoc cref="Format(byte?)"/>
    internal static string? Format(bool? value) => value switch
    {
        true => "true",
        false => "false",
        null => null,
    };

    private static bool HasFeature(ItemDefinition item, ItemFeature feature)
    {
        return feature switch
        {
            ItemFeature.Sockets => item.MaximumSockets > 0,
            ItemFeature.Ancient => item.PossibleItemSetGroups.Any(set => set.Items.Any(i => i.AncientSetDiscriminator != 0 && i.ItemDefinition == item)),
            ItemFeature.Skill => item.Skill is not null,
            ItemFeature.Ammunition => item.IsAmmunition,
            _ => false,
        };
    }

    private static bool HasRestriction(ItemDefinition item, ItemRestriction restriction)
    {
        return restriction switch
        {
            ItemRestriction.NotTradable => !item.IsTradable,
            ItemRestriction.NotDroppable => !item.IsDroppable,
            ItemRestriction.NotStorable => !item.IsStorable,
            ItemRestriction.NotSellableToNpc => !item.IsSellableToNpc,
            ItemRestriction.NotSellableInStore => !item.IsPersonalStoreSellable,
            ItemRestriction.BoundToCharacter => item.IsBoundToCharacter,
            ItemRestriction.QuestItem => item.IsQuestItem,
            _ => false,
        };
    }

    private bool IsMatch(ItemDefinition item)
    {
        return (this.Group is not { } group || item.Group == group)
               && (this.IsActive is not { } isActive || item.IsActive == isActive)
               && (this.DropsFromMonsters is not { } drops || item.DropsFromMonsters == drops)
               && (this.MinimumDropLevel is not { } minimum || item.DropLevel >= minimum)
               && (this.MaximumDropLevel is not { } maximum || item.DropLevel <= maximum)
               && (this.Feature is not { } feature || HasFeature(item, feature))
               && (this.Restriction is not { } restriction || HasRestriction(item, restriction))
               && (this.ClassNumber is not { } classNumber || item.QualifiedCharacters.Any(c => c.Number == classNumber));
    }
}
