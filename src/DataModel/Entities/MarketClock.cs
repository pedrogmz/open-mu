// <copyright file="MarketClock.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.DataModel.Entities;

/// <summary>
/// Remembers when the market was open for the last time, so that the time in which it was closed, e.g. for maintenance,
/// doesn't count for the expiration of the listings. There is just one of them.
/// </summary>
[AggregateRoot]
public class MarketClock
{
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the UTC time at which the market was open for the last time.
    /// </summary>
    public DateTime LastOpenAt { get; set; }
}
