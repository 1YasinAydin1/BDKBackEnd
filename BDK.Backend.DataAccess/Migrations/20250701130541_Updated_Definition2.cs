using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Updated_Definition2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Definition_UpdateUserId",
                schema: "Definition",
                table: "Definition",
                column: "UpdateUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Definition_User_UpdateUserId",
                schema: "Definition",
                table: "Definition",
                column: "UpdateUserId",
                principalSchema: "Auth",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Definition_User_UpdateUserId",
                schema: "Definition",
                table: "Definition");

            migrationBuilder.DropIndex(
                name: "IX_Definition_UpdateUserId",
                schema: "Definition",
                table: "Definition");
        }
    }
}
