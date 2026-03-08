using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Added_Inventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "InventoryTracking");

            migrationBuilder.CreateTable(
                name: "InventoryTracking",
                schema: "InventoryTracking",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "newsequentialid()"),
                    LocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MainProductTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubProductTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnitOfMeasurement = table.Column<byte>(type: "tinyint", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_InventoryTracking", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryTracking_Definition_DefinitionId",
                        column: x => x.DefinitionId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InventoryTracking_Definition_LocationId",
                        column: x => x.LocationId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryTracking_Definition_MainProductTypeId",
                        column: x => x.MainProductTypeId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryTracking_Definition_SubProductTypeId",
                        column: x => x.SubProductTypeId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryTracking_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Auth",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTracking_DefinitionId",
                schema: "InventoryTracking",
                table: "InventoryTracking",
                column: "DefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTracking_LocationId",
                schema: "InventoryTracking",
                table: "InventoryTracking",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTracking_MainProductTypeId",
                schema: "InventoryTracking",
                table: "InventoryTracking",
                column: "MainProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTracking_SubProductTypeId",
                schema: "InventoryTracking",
                table: "InventoryTracking",
                column: "SubProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTracking_TenantId",
                schema: "InventoryTracking",
                table: "InventoryTracking",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryTracking",
                schema: "InventoryTracking");
        }
    }
}
