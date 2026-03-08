using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class edit111 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "ProgressPayment",
                table: "ProgressPayment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                schema: "ProgressPayment",
                table: "ProgressPayment");
        }
    }
}
