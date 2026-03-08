using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Added_InventoryUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTracking_Tenant_TenantId",
                schema: "InventoryTracking",
                table: "InventoryTracking");

            migrationBuilder.CreateTable(
                name: "InventoryUsers",
                schema: "InventoryTracking",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "newsequentialid()"),
                    AddDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getdate()"),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AddUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdateUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeleteUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryUsers", x => new { x.InventoryId, x.UserId });
                    table.ForeignKey(
                        name: "FK_InventoryUsers_InventoryTracking_InventoryId",
                        column: x => x.InventoryId,
                        principalSchema: "InventoryTracking",
                        principalTable: "InventoryTracking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryUsers_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Auth",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryUsers_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "Auth",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryUsers_TenantId",
                schema: "InventoryTracking",
                table: "InventoryUsers",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryUsers_UserId",
                schema: "InventoryTracking",
                table: "InventoryUsers",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTracking_Tenant_TenantId",
                schema: "InventoryTracking",
                table: "InventoryTracking",
                column: "TenantId",
                principalSchema: "Auth",
                principalTable: "Tenant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTracking_Tenant_TenantId",
                schema: "InventoryTracking",
                table: "InventoryTracking");

            migrationBuilder.DropTable(
                name: "InventoryUsers",
                schema: "InventoryTracking");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTracking_Tenant_TenantId",
                schema: "InventoryTracking",
                table: "InventoryTracking",
                column: "TenantId",
                principalSchema: "Auth",
                principalTable: "Tenant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
