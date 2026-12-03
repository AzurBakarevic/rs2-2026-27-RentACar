using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentACar.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddSeasonalPriceCreatedByUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "SeasonalPrices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "SeasonalPrices",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedByUserId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "SeasonalPrices",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedByUserId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "SeasonalPrices",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedByUserId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "SeasonalPrices",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedByUserId",
                value: 1);

            migrationBuilder.Sql("UPDATE [SeasonalPrices] SET [CreatedByUserId] = 1 WHERE [CreatedByUserId] = 0;");

            migrationBuilder.CreateIndex(
                name: "IX_SeasonalPrices_CreatedByUserId",
                table: "SeasonalPrices",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_SeasonalPrices_Users_CreatedByUserId",
                table: "SeasonalPrices",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SeasonalPrices_Users_CreatedByUserId",
                table: "SeasonalPrices");

            migrationBuilder.DropIndex(
                name: "IX_SeasonalPrices_CreatedByUserId",
                table: "SeasonalPrices");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "SeasonalPrices");
        }
    }
}
