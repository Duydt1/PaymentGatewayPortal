using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PaymentGatewayPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddQrCodeStringForOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d82787ad-c1e6-4d80-80d3-75e43ce86edd");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "f7261f5e-fcf3-4f45-8296-598093a0c925");

            migrationBuilder.AddColumn<string>(
                name: "QrCode",
                table: "Order",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "6d8cff6b-872b-4985-9f27-8632a8158fad", null, "User", "USER" },
                    { "adcf19a6-0e68-4b63-a1ef-fb03bfa79def", null, "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6d8cff6b-872b-4985-9f27-8632a8158fad");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "adcf19a6-0e68-4b63-a1ef-fb03bfa79def");

            migrationBuilder.DropColumn(
                name: "QrCode",
                table: "Order");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "d82787ad-c1e6-4d80-80d3-75e43ce86edd", null, "Admin", "ADMIN" },
                    { "f7261f5e-fcf3-4f45-8296-598093a0c925", null, "User", "USER" }
                });
        }
    }
}
