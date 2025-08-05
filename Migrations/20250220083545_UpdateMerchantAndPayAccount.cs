using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentGatewayPortal.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMerchantAndPayAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankAccountName",
                table: "Merchant");

            migrationBuilder.DropColumn(
                name: "BankAccountNumber",
                table: "Merchant");

            migrationBuilder.DropColumn(
                name: "BankId",
                table: "Merchant");

            migrationBuilder.AddColumn<Guid>(
                name: "MerchantId",
                table: "PaymentAccount",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<int>(
                name: "MethodGetQrCode",
                table: "Merchant",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MerchantId",
                table: "PaymentAccount");

            migrationBuilder.DropColumn(
                name: "MethodGetQrCode",
                table: "Merchant");

            migrationBuilder.AddColumn<string>(
                name: "BankAccountName",
                table: "Merchant",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BankAccountNumber",
                table: "Merchant",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<Guid>(
                name: "BankId",
                table: "Merchant",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");
        }
    }
}
