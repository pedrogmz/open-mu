// <copyright file="EconomyItemRow.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.EntityFramework.Economy;

/// <summary>A row of the queries of the <see cref="EconomyRepository"/> which return items.</summary>
internal sealed class EconomyItemRow : StoredItemRow
{
    /// <summary>Gets or sets the number of the group.</summary>
    public long GroupNumber { get; set; }

    /// <summary>Gets or sets the number of items of the group.</summary>
    public long GroupSize { get; set; }

    /// <summary>Gets or sets the number of all groups.</summary>
    public long GroupCount { get; set; }
}
