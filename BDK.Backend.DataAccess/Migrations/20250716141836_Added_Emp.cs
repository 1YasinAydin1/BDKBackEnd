using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Added_Emp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeDefinitionId",
                schema: "FileManagement",
                table: "FileManagement",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InsuranceExitDate",
                schema: "Definition",
                table: "EmployeeDefinition",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileManagement_EmployeeDefinitionId",
                schema: "FileManagement",
                table: "FileManagement",
                column: "EmployeeDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_FileManagement_EmployeeDefinition_EmployeeDefinitionId",
                schema: "FileManagement",
                table: "FileManagement",
                column: "EmployeeDefinitionId",
                principalSchema: "Definition",
                principalTable: "EmployeeDefinition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileManagement_EmployeeDefinition_EmployeeDefinitionId",
                schema: "FileManagement",
                table: "FileManagement");

            migrationBuilder.DropIndex(
                name: "IX_FileManagement_EmployeeDefinitionId",
                schema: "FileManagement",
                table: "FileManagement");

            migrationBuilder.DropColumn(
                name: "EmployeeDefinitionId",
                schema: "FileManagement",
                table: "FileManagement");

            migrationBuilder.DropColumn(
                name: "InsuranceExitDate",
                schema: "Definition",
                table: "EmployeeDefinition");
        }
    }
}
