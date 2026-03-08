using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Added_Periodic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "PeriodicInspection");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsuranceExitDate",
                schema: "Definition",
                table: "EmployeeDefinition",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateTable(
                name: "PeriodicInspection",
                schema: "PeriodicInspection",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "newsequentialid()"),
                    LocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileManagementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FixtureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubFixtureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PeriodicStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodicFinishDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_PeriodicInspection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PeriodicInspection_Definition_FixtureId",
                        column: x => x.FixtureId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PeriodicInspection_Definition_LocationId",
                        column: x => x.LocationId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PeriodicInspection_Definition_SubFixtureId",
                        column: x => x.SubFixtureId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PeriodicInspection_FileManagement_FileManagementId",
                        column: x => x.FileManagementId,
                        principalSchema: "FileManagement",
                        principalTable: "FileManagement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PeriodicInspection_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Auth",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PeriodicInspection_FileManagementId",
                schema: "PeriodicInspection",
                table: "PeriodicInspection",
                column: "FileManagementId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PeriodicInspection_FixtureId",
                schema: "PeriodicInspection",
                table: "PeriodicInspection",
                column: "FixtureId");

            migrationBuilder.CreateIndex(
                name: "IX_PeriodicInspection_LocationId",
                schema: "PeriodicInspection",
                table: "PeriodicInspection",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_PeriodicInspection_SubFixtureId",
                schema: "PeriodicInspection",
                table: "PeriodicInspection",
                column: "SubFixtureId");

            migrationBuilder.CreateIndex(
                name: "IX_PeriodicInspection_TenantId",
                schema: "PeriodicInspection",
                table: "PeriodicInspection",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PeriodicInspection",
                schema: "PeriodicInspection");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsuranceExitDate",
                schema: "Definition",
                table: "EmployeeDefinition",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
