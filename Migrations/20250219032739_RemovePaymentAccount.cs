using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PaymentGatewayPortal.Migrations
{
    /// <inheritdoc />
    public partial class RemovePaymentAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "507887b6-b460-4408-92b2-b3416228824f");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ffd6e8cf-e36f-4507-82e8-1eb34c66dab1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "507887b6-b460-4408-92b2-b3416228824f", null, "User", "USER" },
                    { "ffd6e8cf-e36f-4507-82e8-1eb34c66dab1", null, "Admin", "ADMIN" }
                });
        }
    }
}
