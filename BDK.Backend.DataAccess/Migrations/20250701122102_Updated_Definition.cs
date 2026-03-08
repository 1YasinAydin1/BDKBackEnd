using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Updated_Definition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DefinitionId",
                schema: "Definition",
                table: "Definition",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Definition_DefinitionId",
                schema: "Definition",
                table: "Definition",
                column: "DefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Definition_Definition_DefinitionId",
                schema: "Definition",
                table: "Definition",
                column: "DefinitionId",
                principalSchema: "Definition",
                principalTable: "Definition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Definition_Definition_DefinitionId",
                schema: "Definition",
                table: "Definition");

            migrationBuilder.DropIndex(
                name: "IX_Definition_DefinitionId",
                schema: "Definition",
                table: "Definition");

            migrationBuilder.DropColumn(
                name: "DefinitionId",
                schema: "Definition",
                table: "Definition");
        }
    }
}
