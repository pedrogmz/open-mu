// <copyright file="MarketListingTotalsRow.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.EntityFramework.Market;

/// <summary>The numbers of listings of the market.</summary>
internal sealed class MarketListingTotalsRow
{
    /// <summary>Gets or sets the number of listings which are for sale.</summary>
    public int ForSale { get; set; }

    /// <summary>Gets or sets the number of expired listings.</summary>
    public int Expired { get; set; }
}
