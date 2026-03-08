using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Added_InventoryReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InventoryReport",
                schema: "InventoryTracking",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "newsequentialid()"),
                    Increase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Decrease = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InventoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_InventoryReport", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryReport_InventoryTracking_InventoryId",
                        column: x => x.InventoryId,
                        principalSchema: "InventoryTracking",
                        principalTable: "InventoryTracking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryReport_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Auth",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReport_InventoryId",
                schema: "InventoryTracking",
                table: "InventoryReport",
                column: "InventoryId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReport_TenantId",
                schema: "InventoryTracking",
                table: "InventoryReport",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryReport",
                schema: "InventoryTracking");
        }
    }
}
