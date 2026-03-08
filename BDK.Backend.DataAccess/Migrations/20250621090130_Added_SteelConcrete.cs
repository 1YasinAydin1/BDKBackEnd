using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Added_SteelConcrete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "SteelConcrete");

            migrationBuilder.CreateTable(
                name: "SteelConcrete",
                schema: "SteelConcrete",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "newsequentialid()"),
                    SteelOrConcrete = table.Column<byte>(type: "tinyint", nullable: false),
                    Tonaj = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Size = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Diameter = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FileManagementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_SteelConcrete", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SteelConcrete_Definition_LocationId",
                        column: x => x.LocationId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SteelConcrete_Definition_TypeId",
                        column: x => x.TypeId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SteelConcrete_FileManagement_FileManagementId",
                        column: x => x.FileManagementId,
                        principalSchema: "FileManagement",
                        principalTable: "FileManagement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SteelConcrete_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Auth",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SteelConcrete_FileManagementId",
                schema: "SteelConcrete",
                table: "SteelConcrete",
                column: "FileManagementId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SteelConcrete_LocationId",
                schema: "SteelConcrete",
                table: "SteelConcrete",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_SteelConcrete_TenantId",
                schema: "SteelConcrete",
                table: "SteelConcrete",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SteelConcrete_TypeId",
                schema: "SteelConcrete",
                table: "SteelConcrete",
                column: "TypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SteelConcrete",
                schema: "SteelConcrete");
        }
    }
}
