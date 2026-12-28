using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MUnique.OpenMU.Persistence.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddMarket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MarketClock",
                schema: "data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LastOpenAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketClock", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MarketListing",
                schema: "data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DepositId = table.Column<Guid>(type: "uuid", nullable: true),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    CharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    SellerName = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketListing", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MarketListing_Account_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "data",
                        principalTable: "Account",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MarketListing_Character_CharacterId",
                        column: x => x.CharacterId,
                        principalSchema: "data",
                        principalTable: "Character",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MarketListing_ItemStorage_DepositId",
                        column: x => x.DepositId,
                        principalSchema: "data",
                        principalTable: "ItemStorage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MarketTransaction",
                schema: "data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: true),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SellerAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    SellerCharacterId = table.Column<Guid>(type: "uuid", nullable: false),
                    SellerName = table.Column<string>(type: "text", nullable: false),
                    BuyerAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    BuyerCharacterId = table.Column<Guid>(type: "uuid", nullable: true),
                    BuyerName = table.Column<string>(type: "text", nullable: true),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemDescription = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<int>(type: "integer", nullable: false),
                    Commission = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MarketTransaction_MarketListing_ListingId",
                        column: x => x.ListingId,
                        principalSchema: "data",
                        principalTable: "MarketListing",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MarketListing_AccountId_Status",
                schema: "data",
                table: "MarketListing",
                columns: new[] { "AccountId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_MarketListing_CharacterId",
                schema: "data",
                table: "MarketListing",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_MarketListing_DepositId",
                schema: "data",
                table: "MarketListing",
                column: "DepositId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MarketListing_Status_ExpiresAt",
                schema: "data",
                table: "MarketListing",
                columns: new[] { "Status", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MarketTransaction_BuyerAccountId",
                schema: "data",
                table: "MarketTransaction",
                column: "BuyerAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_MarketTransaction_ListingId",
                schema: "data",
                table: "MarketTransaction",
                column: "ListingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MarketTransaction_SellerAccountId",
                schema: "data",
                table: "MarketTransaction",
                column: "SellerAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_MarketTransaction_Timestamp",
                schema: "data",
                table: "MarketTransaction",
                column: "Timestamp");

            // Like for the inbox: the foreign key runs from the listing to its storage, so a cascade can't delete the storage.
            // It's deferred to the end of the transaction, because the application may delete the storage itself after the listing.
            migrationBuilder.Sql("""
                CREATE FUNCTION data.delete_market_deposit() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                    DELETE FROM data."ItemStorage" WHERE "Id" = OLD."DepositId";
                    RETURN NULL;
                END $$;
                """);
            migrationBuilder.Sql("""
                CREATE CONSTRAINT TRIGGER "TR_MarketListing_DeleteDeposit" AFTER DELETE ON data."MarketListing"
                DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION data.delete_market_deposit();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MarketClock",
                schema: "data");

            migrationBuilder.DropTable(
                name: "MarketTransaction",
                schema: "data");

            migrationBuilder.DropTable(
                name: "MarketListing",
                schema: "data");

            migrationBuilder.Sql("DROP FUNCTION data.delete_market_deposit();");
        }
    }
}
