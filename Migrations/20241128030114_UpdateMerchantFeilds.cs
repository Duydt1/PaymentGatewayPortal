using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentGatewayPortal.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMerchantFeilds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "Terminals",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BranchName",
                table: "Terminals",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "DistrictName",
                table: "Terminals",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "MccName",
                table: "Terminals",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "MerchantId",
                table: "Terminals",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ProvinceName",
                table: "Terminals",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "WardsName",
                table: "Terminals",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "PartnerType",
                table: "Merchants",
                type: "int",
                maxLength: 1,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(1)",
                oldMaxLength: 1)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BankBranchName",
                table: "Merchants",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BankCurrencyName",
                table: "Merchants",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "Merchants",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "DistrictName",
                table: "Merchants",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ProvinceName",
                table: "Merchants",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Merchants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TypeQr",
                table: "Merchants",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "Merchants",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "WardsName",
                table: "Merchants",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankName",
                table: "Terminals");

            migrationBuilder.DropColumn(
                name: "BranchName",
                table: "Terminals");

            migrationBuilder.DropColumn(
                name: "DistrictName",
                table: "Terminals");

            migrationBuilder.DropColumn(
                name: "MccName",
                table: "Terminals");

            migrationBuilder.DropColumn(
                name: "MerchantId",
                table: "Terminals");

            migrationBuilder.DropColumn(
                name: "ProvinceName",
                table: "Terminals");

            migrationBuilder.DropColumn(
                name: "WardsName",
                table: "Terminals");

            migrationBuilder.DropColumn(
                name: "BankBranchName",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "BankCurrencyName",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "BankName",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "DistrictName",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "ProvinceName",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "TypeQr",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "Username",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "WardsName",
                table: "Merchants");

            migrationBuilder.AlterColumn<string>(
                name: "PartnerType",
                table: "Merchants",
                type: "varchar(1)",
                maxLength: 1,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 1)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
