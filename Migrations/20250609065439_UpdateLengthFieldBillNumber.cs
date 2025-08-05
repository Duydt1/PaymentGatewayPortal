using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentGatewayPortal.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLengthFieldBillNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsBankConnected",
                table: "Merchant");

            migrationBuilder.DropColumn(
                name: "MethodGetQrCode",
                table: "Merchant");

            migrationBuilder.DropColumn(
                name: "PartnerType",
                table: "Merchant");

            migrationBuilder.DropColumn(
                name: "TypeQr",
                table: "Merchant");

            migrationBuilder.AlterColumn<string>(
                name: "BillNumber",
                table: "Order",
                type: "varchar(32)",
                maxLength: 32,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "BillNumber",
                table: "Order",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(32)",
                oldMaxLength: 32,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "IsBankConnected",
                table: "Merchant",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MethodGetQrCode",
                table: "Merchant",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PartnerType",
                table: "Merchant",
                type: "int",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TypeQr",
                table: "Merchant",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
