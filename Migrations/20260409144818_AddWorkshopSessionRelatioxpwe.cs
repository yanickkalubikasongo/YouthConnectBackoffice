using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquityYouthApp.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkshopSessionRelatioxpwe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkshopAttendances");

            migrationBuilder.DropTable(
                name: "EntrepreneurWorkshops");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "WorkshopSessionAttendances",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "WorkshopTitle",
                table: "Workshops",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<Guid>(
                name: "WorkshopId",
                table: "EntrepreneurWorkshopSessions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshopSessions_WorkshopId",
                table: "EntrepreneurWorkshopSessions",
                column: "WorkshopId");

            migrationBuilder.AddForeignKey(
                name: "FK_EntrepreneurWorkshopSessions_Workshops_WorkshopId",
                table: "EntrepreneurWorkshopSessions",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "WorkshopId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntrepreneurWorkshopSessions_Workshops_WorkshopId",
                table: "EntrepreneurWorkshopSessions");

            migrationBuilder.DropIndex(
                name: "IX_EntrepreneurWorkshopSessions_WorkshopId",
                table: "EntrepreneurWorkshopSessions");

            migrationBuilder.DropColumn(
                name: "WorkshopId",
                table: "EntrepreneurWorkshopSessions");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "CreatedAt",
                table: "WorkshopSessionAttendances",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "WorkshopTitle",
                table: "Workshops",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateTable(
                name: "EntrepreneurWorkshops",
                columns: table => new
                {
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopModeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrepreneurWorkshops", x => new { x.EntrepreneurId, x.WorkshopId });
                    table.ForeignKey(
                        name: "FK_EntrepreneurWorkshops_Entrepreneurs_EntrepreneurId",
                        column: x => x.EntrepreneurId,
                        principalTable: "Entrepreneurs",
                        principalColumn: "EntrepreneurId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntrepreneurWorkshops_WorkshopModes_WorkshopModeId",
                        column: x => x.WorkshopModeId,
                        principalTable: "WorkshopModes",
                        principalColumn: "WorkshopModeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntrepreneurWorkshops_Workshops_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshops",
                        principalColumn: "WorkshopId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkshopAttendances",
                columns: table => new
                {
                    AttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    Minutes = table.Column<short>(type: "smallint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkshopAttendances", x => x.AttendanceId);
                    table.ForeignKey(
                        name: "FK_WorkshopAttendances_EntrepreneurWorkshops_EntrepreneurId_WorkshopId",
                        columns: x => new { x.EntrepreneurId, x.WorkshopId },
                        principalTable: "EntrepreneurWorkshops",
                        principalColumns: new[] { "EntrepreneurId", "WorkshopId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshops_EntrepreneurId_WorkshopId",
                table: "EntrepreneurWorkshops",
                columns: new[] { "EntrepreneurId", "WorkshopId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshops_WorkshopId",
                table: "EntrepreneurWorkshops",
                column: "WorkshopId");

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshops_WorkshopModeId",
                table: "EntrepreneurWorkshops",
                column: "WorkshopModeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopAttendances_EntrepreneurId_WorkshopId",
                table: "WorkshopAttendances",
                columns: new[] { "EntrepreneurId", "WorkshopId" });
        }
    }
}
