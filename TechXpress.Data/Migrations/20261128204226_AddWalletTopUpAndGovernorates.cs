using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechXpress.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddWalletTopUpAndGovernorates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StripeSessionId",
                table: "StoreCreditTransactions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShippingGovernorate",
                table: "Orders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Governorate",
                table: "AspNetUsers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StoreCreditTransactions_StripeSessionId",
                table: "StoreCreditTransactions",
                column: "StripeSessionId",
                unique: true,
                filter: "[StripeSessionId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StoreCreditTransactions_StripeSessionId",
                table: "StoreCreditTransactions");

            migrationBuilder.DropColumn(
                name: "StripeSessionId",
                table: "StoreCreditTransactions");

            migrationBuilder.DropColumn(
                name: "ShippingGovernorate",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Governorate",
                table: "AspNetUsers");
        }
    }
}
