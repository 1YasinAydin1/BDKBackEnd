using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Edited_TimeSheet_Food : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsFood",
                schema: "TimeSheet",
                table: "TimeSheet",
                newName: "IsLunch");

            migrationBuilder.AddColumn<bool>(
                name: "IsBreakfast",
                schema: "TimeSheet",
                table: "TimeSheet",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDinner",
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
                name: "IsBreakfast",
                schema: "TimeSheet",
                table: "TimeSheet");

            migrationBuilder.DropColumn(
                name: "IsDinner",
                schema: "TimeSheet",
                table: "TimeSheet");

            migrationBuilder.RenameColumn(
                name: "IsLunch",
                schema: "TimeSheet",
                table: "TimeSheet",
                newName: "IsFood");
        }
    }
}
