using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquityYouthApp.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkshopSessionRelatio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WorkshopSessions",
                columns: table => new
                {
                    WorkshopSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkshopSessions", x => x.WorkshopSessionId);
                    table.ForeignKey(
                        name: "FK_WorkshopSessions_Workshops_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshops",
                        principalColumn: "WorkshopId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EntrepreneurWorkshopSessions",
                columns: table => new
                {
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopModeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrepreneurWorkshopSessions", x => new { x.EntrepreneurId, x.WorkshopSessionId });
                    table.ForeignKey(
                        name: "FK_EntrepreneurWorkshopSessions_Entrepreneurs_EntrepreneurId",
                        column: x => x.EntrepreneurId,
                        principalTable: "Entrepreneurs",
                        principalColumn: "EntrepreneurId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntrepreneurWorkshopSessions_WorkshopModes_WorkshopModeId",
                        column: x => x.WorkshopModeId,
                        principalTable: "WorkshopModes",
                        principalColumn: "WorkshopModeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntrepreneurWorkshopSessions_WorkshopSessions_WorkshopSessionId",
                        column: x => x.WorkshopSessionId,
                        principalTable: "WorkshopSessions",
                        principalColumn: "WorkshopSessionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkshopSessionAttendances",
                columns: table => new
                {
                    AttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Minutes = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkshopSessionAttendances", x => x.AttendanceId);
                    table.ForeignKey(
                        name: "FK_WorkshopSessionAttendances_EntrepreneurWorkshopSessions_EntrepreneurId_WorkshopSessionId",
                        columns: x => new { x.EntrepreneurId, x.WorkshopSessionId },
                        principalTable: "EntrepreneurWorkshopSessions",
                        principalColumns: new[] { "EntrepreneurId", "WorkshopSessionId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "BusinessSectors",
                keyColumn: "SectorId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "BusinessSectors",
                keyColumn: "SectorId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "BusinessSectors",
                keyColumn: "SectorId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a6"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a7"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a8"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a6"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "EmploymentStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "EmploymentStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "EmploymentStatusId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "EmploymentStatusId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0001-4f5e-8b2c-111111111111"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0002-4f5e-8b2c-222222222222"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0003-4f5e-8b2c-333333333333"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0004-4f5e-8b2c-444444444444"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0005-4f5e-8b2c-555555555555"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0006-4f5e-8b2c-666666666666"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0007-4f5e-8b2c-777777777777"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0001-4f6e-8c3d-111111111111"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0002-4f6e-8c3d-222222222222"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0003-4f6e-8c3d-333333333333"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0004-4f6e-8c3d-444444444444"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0005-4f6e-8c3d-555555555555"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0006-4f6e-8c3d-666666666666"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0007-4f6e-8c3d-777777777777"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0008-4f6e-8c3d-888888888888"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0009-4f6e-8c3d-999999999999"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0010-4f6e-8c3d-101010101010"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0011-4f6e-8c3d-111111111112"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0012-4f6e-8c3d-121212121212"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0013-4f6e-8c3d-131313131313"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0014-4f6e-8c3d-141414141414"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0015-4f6e-8c3d-151515151515"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0016-4f6e-8c3d-161616161616"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0017-4f6e-8c3d-171717171717"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0018-4f6e-8c3d-181818181818"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0019-4f6e-8c3d-191919191919"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0020-4f6e-8c3d-202020202020"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0021-4f6e-8c3d-212121212121"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0022-4f6e-8c3d-222222222223"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0023-4f6e-8c3d-232323232323"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0024-4f6e-8c3d-242424242424"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0025-4f6e-8c3d-252525252525"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0026-4f6e-8c3d-262626262626"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0027-4f6e-8c3d-272727272727"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0028-4f6e-8c3d-282828282828"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0029-4f6e-8c3d-292929292929"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0030-4f6e-8c3d-303030303030"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0031-4f6e-8c3d-313131313131"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0032-4f6e-8c3d-323232323232"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0033-4f6e-8c3d-333333333334"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0034-4f6e-8c3d-343434343434"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0035-4f6e-8c3d-353535353535"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0036-4f6e-8c3d-363636363636"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0037-4f6e-8c3d-373737373737"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0038-4f6e-8c3d-383838383838"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0039-4f6e-8c3d-393939393939"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0040-4f6e-8c3d-404040404040"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0041-4f6e-8c3d-414141414141"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0042-4f6e-8c3d-424242424242"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0043-4f6e-8c3d-434343434343"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0044-4f6e-8c3d-444444444445"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0045-4f6e-8c3d-454545454545"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0046-4f6e-8c3d-464646464646"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0047-4f6e-8c3d-474747474747"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0048-4f6e-8c3d-484848484848"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0049-4f6e-8c3d-494949494949"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0050-4f6e-8c3d-505050505050"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0051-4f6e-8c3d-515151515151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0052-4f6e-8c3d-525252525252"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0053-4f6e-8c3d-535353535353"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0054-4f6e-8c3d-545454545454"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0055-4f6e-8c3d-555555555556"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0056-4f6e-8c3d-565656565656"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0057-4f6e-8c3d-575757575757"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0058-4f6e-8c3d-585858585858"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0059-4f6e-8c3d-595959595959"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0060-4f6e-8c3d-606060606060"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0061-4f6e-8c3d-616161616161"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0062-4f6e-8c3d-626262626262"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0063-4f6e-8c3d-636363636363"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0064-4f6e-8c3d-646464646464"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0065-4f6e-8c3d-656565656565"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0066-4f6e-8c3d-666666666667"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0067-4f6e-8c3d-676767676767"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0068-4f6e-8c3d-686868686868"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0069-4f6e-8c3d-696969696969"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0070-4f6e-8c3d-707070707070"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0071-4f6e-8c3d-717171717171"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0072-4f6e-8c3d-727272727272"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0073-4f6e-8c3d-737373737373"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0074-4f6e-8c3d-747474747474"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0075-4f6e-8c3d-757575757575"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0076-4f6e-8c3d-767676767676"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0077-4f6e-8c3d-777777777778"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0078-4f6e-8c3d-787878787878"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0079-4f6e-8c3d-797979797979"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0080-4f6e-8c3d-808080808080"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0081-4f6e-8c3d-818181818181"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0082-4f6e-8c3d-828282828282"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0083-4f6e-8c3d-838383838383"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0084-4f6e-8c3d-848484848484"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0085-4f6e-8c3d-858585858585"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0086-4f6e-8c3d-868686868686"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0087-4f6e-8c3d-878787878787"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0088-4f6e-8c3d-888888888889"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0089-4f6e-8c3d-898989898989"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0090-4f6e-8c3d-909090909090"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0091-4f6e-8c3d-919191919191"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0092-4f6e-8c3d-929292929292"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0093-4f6e-8c3d-939393939393"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0094-4f6e-8c3d-949494949494"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0095-4f6e-8c3d-959595959595"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0096-4f6e-8c3d-969696969696"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0097-4f6e-8c3d-979797979797"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0098-4f6e-8c3d-989898989898"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "OwnershipTypes",
                keyColumn: "OwnershipTypeId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "OwnershipTypes",
                keyColumn: "OwnershipTypeId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "ProjectStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "ProjectStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "ProjectStatusId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "ProjectStatusId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0001-4f5e-8a1b-111111111111"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0002-4f5e-8a1b-222222222222"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0003-4f5e-8a1b-333333333333"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0004-4f5e-8a1b-444444444444"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0005-4f5e-8a1b-555555555555"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0006-4f5e-8a1b-666666666666"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0007-4f5e-8a1b-777777777777"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0008-4f5e-8a1b-888888888888"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0009-4f5e-8a1b-999999999999"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0010-4f5e-8a1b-101010101010"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0011-4f5e-8a1b-111111111110"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0012-4f5e-8a1b-121212121212"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0013-4f5e-8a1b-131313131313"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0014-4f5e-8a1b-141414141414"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0015-4f5e-8a1b-151515151515"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0016-4f5e-8a1b-161616161616"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0017-4f5e-8a1b-171717171717"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0018-4f5e-8a1b-181818181818"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0019-4f5e-8a1b-191919191919"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0020-4f5e-8a1b-202020202020"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0021-4f5e-8a1b-212121212121"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0022-4f5e-8a1b-222222222222"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0023-4f5e-8a1b-232323232323"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0024-4f5e-8a1b-242424242424"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0025-4f5e-8a1b-252525252525"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0026-4f5e-8a1b-262626262626"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "TrainingModes",
                keyColumn: "TrainingModeId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "TrainingModes",
                keyColumn: "TrainingModeId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "TrainingModes",
                keyColumn: "TrainingModeId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "TrainingStatus",
                keyColumn: "TrainingStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "TrainingStatus",
                keyColumn: "TrainingStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "WorkshopModes",
                keyColumn: "WorkshopModeId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "WorkshopModes",
                keyColumn: "WorkshopModeId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "WorkshopModes",
                keyColumn: "WorkshopModeId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "WorkshopStatus",
                keyColumn: "WorkshopStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.UpdateData(
                table: "WorkshopStatus",
                keyColumn: "WorkshopStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 9));

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshopSessions_EntrepreneurId_WorkshopSessionId",
                table: "EntrepreneurWorkshopSessions",
                columns: new[] { "EntrepreneurId", "WorkshopSessionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshopSessions_WorkshopModeId",
                table: "EntrepreneurWorkshopSessions",
                column: "WorkshopModeId");

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshopSessions_WorkshopSessionId",
                table: "EntrepreneurWorkshopSessions",
                column: "WorkshopSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopSessionAttendances_EntrepreneurId_WorkshopSessionId",
                table: "WorkshopSessionAttendances",
                columns: new[] { "EntrepreneurId", "WorkshopSessionId" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopSessions_WorkshopId",
                table: "WorkshopSessions",
                column: "WorkshopId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkshopSessionAttendances");

            migrationBuilder.DropTable(
                name: "EntrepreneurWorkshopSessions");

            migrationBuilder.DropTable(
                name: "WorkshopSessions");

            migrationBuilder.UpdateData(
                table: "BusinessSectors",
                keyColumn: "SectorId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "BusinessSectors",
                keyColumn: "SectorId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "BusinessSectors",
                keyColumn: "SectorId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a6"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a7"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a8"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Educations",
                keyColumn: "EducationId",
                keyValue: new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a6"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "EmploymentStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "EmploymentStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "EmploymentStatusId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "EmploymentStatusId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0001-4f5e-8b2c-111111111111"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0002-4f5e-8b2c-222222222222"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0003-4f5e-8b2c-333333333333"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0004-4f5e-8b2c-444444444444"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0005-4f5e-8b2c-555555555555"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0006-4f5e-8b2c-666666666666"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "EntrepreneurStatuses",
                keyColumn: "EntrepreneurStatusId",
                keyValue: new Guid("2b3c4d5e-0007-4f5e-8b2c-777777777777"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "MaritalStatusId",
                keyValue: new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0001-4f6e-8c3d-111111111111"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0002-4f6e-8c3d-222222222222"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0003-4f6e-8c3d-333333333333"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0004-4f6e-8c3d-444444444444"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0005-4f6e-8c3d-555555555555"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0006-4f6e-8c3d-666666666666"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0007-4f6e-8c3d-777777777777"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0008-4f6e-8c3d-888888888888"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0009-4f6e-8c3d-999999999999"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0010-4f6e-8c3d-101010101010"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0011-4f6e-8c3d-111111111112"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0012-4f6e-8c3d-121212121212"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0013-4f6e-8c3d-131313131313"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0014-4f6e-8c3d-141414141414"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0015-4f6e-8c3d-151515151515"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0016-4f6e-8c3d-161616161616"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0017-4f6e-8c3d-171717171717"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0018-4f6e-8c3d-181818181818"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0019-4f6e-8c3d-191919191919"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0020-4f6e-8c3d-202020202020"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0021-4f6e-8c3d-212121212121"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0022-4f6e-8c3d-222222222223"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0023-4f6e-8c3d-232323232323"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0024-4f6e-8c3d-242424242424"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0025-4f6e-8c3d-252525252525"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0026-4f6e-8c3d-262626262626"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0027-4f6e-8c3d-272727272727"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0028-4f6e-8c3d-282828282828"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0029-4f6e-8c3d-292929292929"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0030-4f6e-8c3d-303030303030"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0031-4f6e-8c3d-313131313131"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0032-4f6e-8c3d-323232323232"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0033-4f6e-8c3d-333333333334"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0034-4f6e-8c3d-343434343434"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0035-4f6e-8c3d-353535353535"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0036-4f6e-8c3d-363636363636"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0037-4f6e-8c3d-373737373737"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0038-4f6e-8c3d-383838383838"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0039-4f6e-8c3d-393939393939"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0040-4f6e-8c3d-404040404040"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0041-4f6e-8c3d-414141414141"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0042-4f6e-8c3d-424242424242"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0043-4f6e-8c3d-434343434343"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0044-4f6e-8c3d-444444444445"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0045-4f6e-8c3d-454545454545"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0046-4f6e-8c3d-464646464646"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0047-4f6e-8c3d-474747474747"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0048-4f6e-8c3d-484848484848"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0049-4f6e-8c3d-494949494949"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0050-4f6e-8c3d-505050505050"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0051-4f6e-8c3d-515151515151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0052-4f6e-8c3d-525252525252"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0053-4f6e-8c3d-535353535353"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0054-4f6e-8c3d-545454545454"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0055-4f6e-8c3d-555555555556"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0056-4f6e-8c3d-565656565656"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0057-4f6e-8c3d-575757575757"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0058-4f6e-8c3d-585858585858"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0059-4f6e-8c3d-595959595959"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0060-4f6e-8c3d-606060606060"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0061-4f6e-8c3d-616161616161"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0062-4f6e-8c3d-626262626262"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0063-4f6e-8c3d-636363636363"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0064-4f6e-8c3d-646464646464"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0065-4f6e-8c3d-656565656565"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0066-4f6e-8c3d-666666666667"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0067-4f6e-8c3d-676767676767"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0068-4f6e-8c3d-686868686868"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0069-4f6e-8c3d-696969696969"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0070-4f6e-8c3d-707070707070"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0071-4f6e-8c3d-717171717171"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0072-4f6e-8c3d-727272727272"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0073-4f6e-8c3d-737373737373"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0074-4f6e-8c3d-747474747474"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0075-4f6e-8c3d-757575757575"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0076-4f6e-8c3d-767676767676"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0077-4f6e-8c3d-777777777778"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0078-4f6e-8c3d-787878787878"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0079-4f6e-8c3d-797979797979"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0080-4f6e-8c3d-808080808080"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0081-4f6e-8c3d-818181818181"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0082-4f6e-8c3d-828282828282"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0083-4f6e-8c3d-838383838383"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0084-4f6e-8c3d-848484848484"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0085-4f6e-8c3d-858585858585"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0086-4f6e-8c3d-868686868686"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0087-4f6e-8c3d-878787878787"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0088-4f6e-8c3d-888888888889"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0089-4f6e-8c3d-898989898989"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0090-4f6e-8c3d-909090909090"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0091-4f6e-8c3d-919191919191"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0092-4f6e-8c3d-929292929292"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0093-4f6e-8c3d-939393939393"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0094-4f6e-8c3d-949494949494"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0095-4f6e-8c3d-959595959595"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0096-4f6e-8c3d-969696969696"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0097-4f6e-8c3d-979797979797"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Nationalities",
                keyColumn: "NationalityId",
                keyValue: new Guid("3a1b4c5d-0098-4f6e-8c3d-989898989898"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "OwnershipTypes",
                keyColumn: "OwnershipTypeId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "OwnershipTypes",
                keyColumn: "OwnershipTypeId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "ProjectStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "ProjectStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "ProjectStatusId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "ProjectStatusId",
                keyValue: new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0001-4f5e-8a1b-111111111111"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0002-4f5e-8a1b-222222222222"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0003-4f5e-8a1b-333333333333"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0004-4f5e-8a1b-444444444444"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0005-4f5e-8a1b-555555555555"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0006-4f5e-8a1b-666666666666"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0007-4f5e-8a1b-777777777777"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0008-4f5e-8a1b-888888888888"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0009-4f5e-8a1b-999999999999"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0010-4f5e-8a1b-101010101010"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0011-4f5e-8a1b-111111111110"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0012-4f5e-8a1b-121212121212"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0013-4f5e-8a1b-131313131313"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0014-4f5e-8a1b-141414141414"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0015-4f5e-8a1b-151515151515"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0016-4f5e-8a1b-161616161616"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0017-4f5e-8a1b-171717171717"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0018-4f5e-8a1b-181818181818"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0019-4f5e-8a1b-191919191919"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0020-4f5e-8a1b-202020202020"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0021-4f5e-8a1b-212121212121"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0022-4f5e-8a1b-222222222222"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0023-4f5e-8a1b-232323232323"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0024-4f5e-8a1b-242424242424"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0025-4f5e-8a1b-252525252525"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "Provinces",
                keyColumn: "ProvinceId",
                keyValue: new Guid("a1b2c3d4-0026-4f5e-8a1b-262626262626"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "TrainingModes",
                keyColumn: "TrainingModeId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "TrainingModes",
                keyColumn: "TrainingModeId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "TrainingModes",
                keyColumn: "TrainingModeId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "TrainingStatus",
                keyColumn: "TrainingStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "TrainingStatus",
                keyColumn: "TrainingStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "WorkshopModes",
                keyColumn: "WorkshopModeId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "WorkshopModes",
                keyColumn: "WorkshopModeId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "WorkshopModes",
                keyColumn: "WorkshopModeId",
                keyValue: new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "WorkshopStatus",
                keyColumn: "WorkshopStatusId",
                keyValue: new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));

            migrationBuilder.UpdateData(
                table: "WorkshopStatus",
                keyColumn: "WorkshopStatusId",
                keyValue: new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"),
                column: "CreatedAt",
                value: new DateOnly(2026, 4, 8));
        }
    }
}
