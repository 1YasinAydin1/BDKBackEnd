using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Added_TimeSheet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<byte>(
                name: "TimeSheetStatus",
                schema: "TimeSheet",
                table: "TimeSheet",
                type: "tinyint",
                nullable: true,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<decimal>(
                name: "Shift",
                schema: "TimeSheet",
                table: "TimeSheet",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<bool>(
                name: "IsBed",
                schema: "TimeSheet",
                table: "TimeSheet",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFood",
                schema: "TimeSheet",
                table: "TimeSheet",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsBed",
                schema: "TimeSheet",
                table: "TimeSheet");

            migrationBuilder.DropColumn(
                name: "IsFood",
                schema: "TimeSheet",
                table: "TimeSheet");

            migrationBuilder.AlterColumn<byte>(
                name: "TimeSheetStatus",
                schema: "TimeSheet",
                table: "TimeSheet",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Shift",
                schema: "TimeSheet",
                table: "TimeSheet",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);
        }
    }
}
