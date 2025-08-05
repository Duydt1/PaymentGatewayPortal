using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentGatewayPortal.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSMSLogFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Body",
                table: "SmsLog");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "SmsLog",
                newName: "Timestamp");

            migrationBuilder.RenameColumn(
                name: "Otp",
                table: "SmsLog",
                newName: "SenderPhoneNumber");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "SmsLog",
                newName: "MessageBody");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Timestamp",
                table: "SmsLog",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "SenderPhoneNumber",
                table: "SmsLog",
                newName: "Otp");

            migrationBuilder.RenameColumn(
                name: "MessageBody",
                table: "SmsLog",
                newName: "Description");

            migrationBuilder.AddColumn<string>(
                name: "Body",
                table: "SmsLog",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
