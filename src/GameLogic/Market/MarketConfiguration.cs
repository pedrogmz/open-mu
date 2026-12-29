// <copyright file="MarketConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Market;

/// <summary>
/// The configuration of the <see cref="MarketFeaturePlugIn"/>.
/// </summary>
public class MarketConfiguration
{
    /// <summary>
    /// Gets or sets the percentage of the price which the seller doesn't get.
    /// </summary>
    [Range(0, 100)]
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.MarketConfiguration_CommissionPercentage_Name), Description = nameof(PlugInResources.MarketConfiguration_CommissionPercentage_Description))]
    public int CommissionPercentage { get; set; }

    /// <summary>
    /// Gets or sets the most items which an account can have on the market at the same time.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.MarketConfiguration_MaximumListingsPerAccount_Name), Description = nameof(PlugInResources.MarketConfiguration_MaximumListingsPerAccount_Description))]
    public int MaximumListingsPerAccount { get; set; } = 20;

    /// <summary>
    /// Gets or sets the time after which a listing expires.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.MarketConfiguration_ListingDuration_Name), Description = nameof(PlugInResources.MarketConfiguration_ListingDuration_Description))]
    public TimeSpan ListingDuration { get; set; } = TimeSpan.FromDays(14);

    /// <summary>
    /// Gets or sets the lowest price which a seller can ask for.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.MarketConfiguration_MinimumPrice_Name), Description = nameof(PlugInResources.MarketConfiguration_MinimumPrice_Description))]
    public int MinimumPrice { get; set; } = 1;

    /// <summary>
    /// Gets or sets the highest price which a seller can ask for.
    /// </summary>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.MarketConfiguration_MaximumPrice_Name), Description = nameof(PlugInResources.MarketConfiguration_MaximumPrice_Description))]
    public int MaximumPrice { get; set; } = 1_000_000;

    /// <summary>
    /// Gets or sets the most stalls of sellers which are shown on the market map. With 0, there are none.
    /// </summary>
    [Range(0, 200)]
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.MarketConfiguration_MaximumStalls_Name), Description = nameof(PlugInResources.MarketConfiguration_MaximumStalls_Description))]
    public int MaximumStalls { get; set; } = 40;

    /// <summary>
    /// Determines whether a seller can ask for a price.
    /// </summary>
    /// <param name="price">The price.</param>
    /// <returns><c>true</c>, if the price is allowed. It's always at least one coin.</returns>
    internal bool IsPriceAllowed(int price) => price > 0 && price >= this.MinimumPrice && price <= this.MaximumPrice;

    /// <summary>
    /// Calculates the part of a price which the seller doesn't get, rounded down.
    /// </summary>
    /// <param name="price">The price.</param>
    /// <returns>The commission.</returns>
    internal int CalculateCommission(int price) => (int)((long)price * Math.Clamp(this.CommissionPercentage, 0, 100) / 100);
}
