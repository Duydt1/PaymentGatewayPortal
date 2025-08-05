using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentGatewayPortal.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTerminal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TerminalName",
                table: "Terminal",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "TerminalId",
                table: "Terminal",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "TerminalAddress",
                table: "Terminal",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "TerminalId",
                table: "Order",
                newName: "TerminalCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Terminal",
                newName: "TerminalName");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "Terminal",
                newName: "TerminalId");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Terminal",
                newName: "TerminalAddress");

            migrationBuilder.RenameColumn(
                name: "TerminalCode",
                table: "Order",
                newName: "TerminalId");
        }
    }
}
