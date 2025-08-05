using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentGatewayPortal.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTransactionLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Balance",
                table: "TransactionLog");

            migrationBuilder.DropColumn(
                name: "OrderCode",
                table: "TransactionLog");

            migrationBuilder.RenameColumn(
                name: "TranferBank",
                table: "TransactionLog",
                newName: "TransferBank");

            migrationBuilder.RenameColumn(
                name: "TranferAccount",
                table: "TransactionLog",
                newName: "TransferAccount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TransferBank",
                table: "TransactionLog",
                newName: "TranferBank");

            migrationBuilder.RenameColumn(
                name: "TransferAccount",
                table: "TransactionLog",
                newName: "TranferAccount");

            migrationBuilder.AddColumn<int>(
                name: "Balance",
                table: "TransactionLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderCode",
                table: "TransactionLog",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
