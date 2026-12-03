using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechXpress.Data.Migrations
{
    /// <inheritdoc />
    public partial class ConvertPricesToEgp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Convert all existing monetary values from USD to EGP using a fixed
            // 1 USD = 50 EGP rate. Fresh databases are seeded in EGP afterwards.
            migrationBuilder.Sql("""
                UPDATE [Products] SET [Price] = [Price] * 50;
                UPDATE [OrderDetails] SET [UnitPrice] = [UnitPrice] * 50;
                UPDATE [Orders] SET
                    [TotalAmount] = [TotalAmount] * 50,
                    [DiscountAmount] = [DiscountAmount] * 50,
                    [StoreCreditUsed] = [StoreCreditUsed] * 50;
                UPDATE [PlatformEarnings] SET [Amount] = [Amount] * 50;
                UPDATE [PlatformExpenses] SET [Amount] = [Amount] * 50;
                UPDATE [AspNetUsers] SET [StoreCreditBalance] = [StoreCreditBalance] * 50;
                UPDATE [Vendors] SET [WalletBalance] = [WalletBalance] * 50;
                UPDATE [StoreCreditTransactions] SET
                    [Amount] = [Amount] * 50,
                    [BalanceAfter] = [BalanceAfter] * 50;
                UPDATE [WalletTransactions] SET
                    [Amount] = [Amount] * 50,
                    [BalanceAfter] = [BalanceAfter] * 50;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [Products] SET [Price] = [Price] / 50;
                UPDATE [OrderDetails] SET [UnitPrice] = [UnitPrice] / 50;
                UPDATE [Orders] SET
                    [TotalAmount] = [TotalAmount] / 50,
                    [DiscountAmount] = [DiscountAmount] / 50,
                    [StoreCreditUsed] = [StoreCreditUsed] / 50;
                UPDATE [PlatformEarnings] SET [Amount] = [Amount] / 50;
                UPDATE [PlatformExpenses] SET [Amount] = [Amount] / 50;
                UPDATE [AspNetUsers] SET [StoreCreditBalance] = [StoreCreditBalance] / 50;
                UPDATE [Vendors] SET [WalletBalance] = [WalletBalance] / 50;
                UPDATE [StoreCreditTransactions] SET
                    [Amount] = [Amount] / 50,
                    [BalanceAfter] = [BalanceAfter] / 50;
                UPDATE [WalletTransactions] SET
                    [Amount] = [Amount] / 50,
                    [BalanceAfter] = [BalanceAfter] / 50;
                """);
        }
    }
}
