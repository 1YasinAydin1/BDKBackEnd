using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Added_LocationColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LocationId",
                schema: "ProgressPayment",
                table: "ProgressPayment",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "LocationId",
                schema: "Expense",
                table: "Expense",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ProgressPayment_LocationId",
                schema: "ProgressPayment",
                table: "ProgressPayment",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Expense_LocationId",
                schema: "Expense",
                table: "Expense",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Expense_Definition_LocationId",
                schema: "Expense",
                table: "Expense",
                column: "LocationId",
                principalSchema: "Definition",
                principalTable: "Definition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProgressPayment_Definition_LocationId",
                schema: "ProgressPayment",
                table: "ProgressPayment",
                column: "LocationId",
                principalSchema: "Definition",
                principalTable: "Definition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expense_Definition_LocationId",
                schema: "Expense",
                table: "Expense");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgressPayment_Definition_LocationId",
                schema: "ProgressPayment",
                table: "ProgressPayment");

            migrationBuilder.DropIndex(
                name: "IX_ProgressPayment_LocationId",
                schema: "ProgressPayment",
                table: "ProgressPayment");

            migrationBuilder.DropIndex(
                name: "IX_Expense_LocationId",
                schema: "Expense",
                table: "Expense");

            migrationBuilder.DropColumn(
                name: "LocationId",
                schema: "ProgressPayment",
                table: "ProgressPayment");

            migrationBuilder.DropColumn(
                name: "LocationId",
                schema: "Expense",
                table: "Expense");
        }
    }
}
