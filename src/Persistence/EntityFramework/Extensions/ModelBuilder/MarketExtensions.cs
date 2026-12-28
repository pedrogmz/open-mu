// <copyright file="MarketExtensions.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.EntityFramework.Extensions.ModelBuilder;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MUnique.OpenMU.Persistence.EntityFramework.Model;

/// <summary>
/// Extensions for market related <see cref="EntityTypeBuilder"/>s.
/// </summary>
internal static class MarketExtensions
{
    /// <summary>
    /// Applies the settings for the <see cref="MarketListing"/> entity.
    /// </summary>
    /// <param name="builder">The builder.</param>
    public static void Apply(this EntityTypeBuilder<MarketListing> builder)
    {
        // Who closes a listing which was closed by someone else in the meantime, is rejected with everything else of the same save.
        builder.Property(listing => listing.Status).IsConcurrencyToken();
        builder.HasIndex(listing => new { listing.Status, listing.ExpiresAt });
        builder.HasIndex(listing => new { listing.AccountId, listing.Status });
        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(listing => listing.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Character>()
            .WithMany()
            .HasForeignKey(listing => listing.CharacterId)
            .OnDelete(DeleteBehavior.Cascade);

        // A trigger of the database deletes the storage of a deleted listing, like the one of an inbox entry.
        builder.HasOne(listing => listing.RawDeposit).WithOne().OnDelete(DeleteBehavior.SetNull);
    }

    /// <summary>
    /// Applies the settings for the <see cref="MarketTransaction"/> entity.
    /// </summary>
    /// <param name="builder">The builder.</param>
    public static void Apply(this EntityTypeBuilder<MarketTransaction> builder)
    {
        // The unique index of the listing is the second guard against selling an item twice. The foreign key also rejects
        // the purchase of a listing which was deleted in the meantime.
        builder.HasOne<MarketListing>()
            .WithOne()
            .HasForeignKey<MarketTransaction>(transaction => transaction.ListingId)
            .OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(transaction => transaction.Timestamp);
        builder.HasIndex(transaction => transaction.SellerAccountId);
        builder.HasIndex(transaction => transaction.BuyerAccountId);
    }
}
