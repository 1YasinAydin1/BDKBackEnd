using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class edit1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SteelConcrete_FileManagementId",
                schema: "SteelConcrete",
                table: "SteelConcrete");

            migrationBuilder.AlterColumn<Guid>(
                name: "FileManagementId",
                schema: "SteelConcrete",
                table: "SteelConcrete",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_SteelConcrete_FileManagementId",
                schema: "SteelConcrete",
                table: "SteelConcrete",
                column: "FileManagementId",
                unique: true,
                filter: "[FileManagementId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SteelConcrete_FileManagementId",
                schema: "SteelConcrete",
                table: "SteelConcrete");

            migrationBuilder.AlterColumn<Guid>(
                name: "FileManagementId",
                schema: "SteelConcrete",
                table: "SteelConcrete",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SteelConcrete_FileManagementId",
                schema: "SteelConcrete",
                table: "SteelConcrete",
                column: "FileManagementId",
                unique: true);
        }
    }
}
