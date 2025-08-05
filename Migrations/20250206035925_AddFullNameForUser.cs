using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PaymentGatewayPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddFullNameForUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6d8cff6b-872b-4985-9f27-8632a8158fad");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "adcf19a6-0e68-4b63-a1ef-fb03bfa79def");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "3c9cbe5e-706e-4bda-8ce0-2c08d827bf16", null, "Admin", "ADMIN" },
                    { "c655c82c-9a7b-460d-b7ce-083d8c52583b", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3c9cbe5e-706e-4bda-8ce0-2c08d827bf16");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c655c82c-9a7b-460d-b7ce-083d8c52583b");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "AspNetUsers");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "6d8cff6b-872b-4985-9f27-8632a8158fad", null, "User", "USER" },
                    { "adcf19a6-0e68-4b63-a1ef-fb03bfa79def", null, "Admin", "ADMIN" }
                });
        }
    }
}
