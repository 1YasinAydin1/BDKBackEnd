using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BDK.Backend.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Added_Emp_Timesheet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "TimeSheet");

            migrationBuilder.CreateTable(
                name: "EmployeeDefinition",
                schema: "Definition",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "newsequentialid()"),
                    FirstName = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    InsuranceEntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    Tc = table.Column<string>(type: "varchar(11)", nullable: false),
                    LocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeDefinition", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeDefinition_Definition_LocationId",
                        column: x => x.LocationId,
                        principalSchema: "Definition",
                        principalTable: "Definition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeDefinition_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Auth",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TimeSheet",
                schema: "TimeSheet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "newsequentialid()"),
                    EmployeeDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TimeSheetStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    DayDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Shift = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_TimeSheet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeSheet_EmployeeDefinition_EmployeeDefinitionId",
                        column: x => x.EmployeeDefinitionId,
                        principalSchema: "Definition",
                        principalTable: "EmployeeDefinition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TimeSheet_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Auth",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDefinition_LocationId",
                schema: "Definition",
                table: "EmployeeDefinition",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDefinition_TenantId",
                schema: "Definition",
                table: "EmployeeDefinition",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeSheet_EmployeeDefinitionId_DayDate",
                schema: "TimeSheet",
                table: "TimeSheet",
                columns: new[] { "EmployeeDefinitionId", "DayDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TimeSheet_TenantId",
                schema: "TimeSheet",
                table: "TimeSheet",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TimeSheet",
                schema: "TimeSheet");

            migrationBuilder.DropTable(
                name: "EmployeeDefinition",
                schema: "Definition");
        }
    }
}
