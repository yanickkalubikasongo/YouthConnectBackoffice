using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EquityYouthApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Banks",
                columns: table => new
                {
                    BankId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banks", x => x.BankId);
                });

            migrationBuilder.CreateTable(
                name: "BusinessSectors",
                columns: table => new
                {
                    SectorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectorName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessSectors", x => x.SectorId);
                });

            migrationBuilder.CreateTable(
                name: "CompanyTypes",
                columns: table => new
                {
                    CompanyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyTypeName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyTypes", x => x.CompanyTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Educations",
                columns: table => new
                {
                    EducationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EducationName = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Educations", x => x.EducationId);
                });

            migrationBuilder.CreateTable(
                name: "EmploymentStatuses",
                columns: table => new
                {
                    EmploymentStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmploymentStatusName = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmploymentStatuses", x => x.EmploymentStatusId);
                });

            migrationBuilder.CreateTable(
                name: "EntrepreneurStatuses",
                columns: table => new
                {
                    EntrepreneurStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurStatusName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrepreneurStatuses", x => x.EntrepreneurStatusId);
                });

            migrationBuilder.CreateTable(
                name: "MaritalStatuses",
                columns: table => new
                {
                    MaritalStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaritalStatusName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaritalStatuses", x => x.MaritalStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Nationalities",
                columns: table => new
                {
                    NationalityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NationalityName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nationalities", x => x.NationalityId);
                });

            migrationBuilder.CreateTable(
                name: "OwnershipTypes",
                columns: table => new
                {
                    OwnershipTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnershipTypeName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnershipTypes", x => x.OwnershipTypeId);
                });

            migrationBuilder.CreateTable(
                name: "ProjectStatuses",
                columns: table => new
                {
                    ProjectStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectStatusName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectStatuses", x => x.ProjectStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Provinces",
                columns: table => new
                {
                    ProvinceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProvinceName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provinces", x => x.ProvinceId);
                });

            migrationBuilder.CreateTable(
                name: "TrainingModes",
                columns: table => new
                {
                    TrainingModeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingModeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingModes", x => x.TrainingModeId);
                });

            migrationBuilder.CreateTable(
                name: "TrainingStatuses",
                columns: table => new
                {
                    TrainingStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingStatusName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingStatuses", x => x.TrainingStatusId);
                });

            migrationBuilder.CreateTable(
                name: "WorkshopModes",
                columns: table => new
                {
                    WorkshopModeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopModeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkshopModes", x => x.WorkshopModeId);
                });

            migrationBuilder.CreateTable(
                name: "WorkshopStatuses",
                columns: table => new
                {
                    WorkshopStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopStatusName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkshopStatuses", x => x.WorkshopStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    CityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProvinceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.CityId);
                    table.ForeignKey(
                        name: "FK_Cities_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "ProvinceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Entrepreneurs",
                columns: table => new
                {
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Nickname = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FaxNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    DependentsCount = table.Column<int>(type: "int", nullable: false),
                    EmailEntrepreneur = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    AddressEntrepreneur = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GenderEntrepreneur = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    ProvinceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurItinerary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NationalityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EducationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaritalStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmploymentStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SpouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entrepreneurs", x => x.EntrepreneurId);
                    table.ForeignKey(
                        name: "FK_Entrepreneurs_Educations_EducationId",
                        column: x => x.EducationId,
                        principalTable: "Educations",
                        principalColumn: "EducationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrepreneurs_EmploymentStatuses_EmploymentStatusId",
                        column: x => x.EmploymentStatusId,
                        principalTable: "EmploymentStatuses",
                        principalColumn: "EmploymentStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrepreneurs_EntrepreneurStatuses_EntrepreneurStatusId",
                        column: x => x.EntrepreneurStatusId,
                        principalTable: "EntrepreneurStatuses",
                        principalColumn: "EntrepreneurStatusId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Entrepreneurs_Entrepreneurs_SpouseId",
                        column: x => x.SpouseId,
                        principalTable: "Entrepreneurs",
                        principalColumn: "EntrepreneurId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrepreneurs_MaritalStatuses_MaritalStatusId",
                        column: x => x.MaritalStatusId,
                        principalTable: "MaritalStatuses",
                        principalColumn: "MaritalStatusId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrepreneurs_Nationalities_NationalityId",
                        column: x => x.NationalityId,
                        principalTable: "Nationalities",
                        principalColumn: "NationalityId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrepreneurs_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "ProvinceId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrainingModules",
                columns: table => new
                {
                    TrainingModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    UnitOfTime = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    MaximumParticipantTrainingModule = table.Column<int>(type: "int", nullable: false),
                    TrainingStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingModules", x => x.TrainingModuleId);
                    table.ForeignKey(
                        name: "FK_TrainingModules_TrainingStatuses_TrainingStatusId",
                        column: x => x.TrainingStatusId,
                        principalTable: "TrainingStatuses",
                        principalColumn: "TrainingStatusId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Workshops",
                columns: table => new
                {
                    WorkshopId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    UnitOfTime = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    WorkshopStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    MaximumParticipantWorkshop = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workshops", x => x.WorkshopId);
                    table.ForeignKey(
                        name: "FK_Workshops_WorkshopStatuses_WorkshopStatusId",
                        column: x => x.WorkshopStatusId,
                        principalTable: "WorkshopStatuses",
                        principalColumn: "WorkshopStatusId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OtherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Acronym = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TaxNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CompanyAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    AddressReference = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    AddressUpdatedAt = table.Column<DateOnly>(type: "date", nullable: false),
                    EmployeeCount = table.Column<short>(type: "smallint", nullable: false),
                    CityOfEstablishmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    YearOfCreation = table.Column<short>(type: "smallint", nullable: false),
                    CompanyItinerary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BusinessActivity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CompanyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnershipTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.CompanyId);
                    table.ForeignKey(
                        name: "FK_Companies_Banks_BankId",
                        column: x => x.BankId,
                        principalTable: "Banks",
                        principalColumn: "BankId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Companies_BusinessSectors_SectorId",
                        column: x => x.SectorId,
                        principalTable: "BusinessSectors",
                        principalColumn: "SectorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Companies_Cities_CityOfEstablishmentId",
                        column: x => x.CityOfEstablishmentId,
                        principalTable: "Cities",
                        principalColumn: "CityId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Companies_CompanyTypes_CompanyTypeId",
                        column: x => x.CompanyTypeId,
                        principalTable: "CompanyTypes",
                        principalColumn: "CompanyTypeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Companies_Entrepreneurs_EntrepreneurId",
                        column: x => x.EntrepreneurId,
                        principalTable: "Entrepreneurs",
                        principalColumn: "EntrepreneurId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Companies_OwnershipTypes_OwnershipTypeId",
                        column: x => x.OwnershipTypeId,
                        principalTable: "OwnershipTypes",
                        principalColumn: "OwnershipTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FundingProposals",
                columns: table => new
                {
                    FundingProposalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FundingProposalName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FundingProposalDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    RequestedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProjectedJobs = table.Column<short>(type: "smallint", nullable: false),
                    EstimatedRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundingProposals", x => x.FundingProposalId);
                    table.ForeignKey(
                        name: "FK_FundingProposals_Entrepreneurs_EntrepreneurId",
                        column: x => x.EntrepreneurId,
                        principalTable: "Entrepreneurs",
                        principalColumn: "EntrepreneurId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FundingProposals_ProjectStatuses_ProjectStatusId",
                        column: x => x.ProjectStatusId,
                        principalTable: "ProjectStatuses",
                        principalColumn: "ProjectStatusId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrainingSessions",
                columns: table => new
                {
                    TrainingSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionOrder = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainingModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_TrainingSessions", x => x.TrainingSessionId);
                    table.ForeignKey(
                        name: "FK_TrainingSessions_TrainingModules_TrainingModuleId",
                        column: x => x.TrainingModuleId,
                        principalTable: "TrainingModules",
                        principalColumn: "TrainingModuleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkshopSessions",
                columns: table => new
                {
                    WorkshopSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionOrder = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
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
                name: "EntrepreneurTrainingSessions",
                columns: table => new
                {
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingModeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrepreneurTrainingSessions", x => new { x.EntrepreneurId, x.TrainingSessionId });
                    table.ForeignKey(
                        name: "FK_EntrepreneurTrainingSessions_Entrepreneurs_EntrepreneurId",
                        column: x => x.EntrepreneurId,
                        principalTable: "Entrepreneurs",
                        principalColumn: "EntrepreneurId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntrepreneurTrainingSessions_TrainingModes_TrainingModeId",
                        column: x => x.TrainingModeId,
                        principalTable: "TrainingModes",
                        principalColumn: "TrainingModeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntrepreneurTrainingSessions_TrainingSessions_TrainingSessionId",
                        column: x => x.TrainingSessionId,
                        principalTable: "TrainingSessions",
                        principalColumn: "TrainingSessionId",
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
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WorkshopId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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
                    table.ForeignKey(
                        name: "FK_EntrepreneurWorkshopSessions_Workshops_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshops",
                        principalColumn: "WorkshopId");
                });

            migrationBuilder.CreateTable(
                name: "TrainingSessionAttendance",
                columns: table => new
                {
                    AttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Minutes = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateOnly>(type: "date", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingSessionAttendance", x => x.AttendanceId);
                    table.ForeignKey(
                        name: "FK_TrainingSessionAttendance_EntrepreneurTrainingSessions_EntrepreneurId_TrainingSessionId",
                        columns: x => new { x.EntrepreneurId, x.TrainingSessionId },
                        principalTable: "EntrepreneurTrainingSessions",
                        principalColumns: new[] { "EntrepreneurId", "TrainingSessionId" },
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

            migrationBuilder.InsertData(
                table: "BusinessSectors",
                columns: new[] { "SectorId", "CreatedAt", "SectorName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), "Commerce", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), "Services", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateOnly(2026, 4, 15), "Production", null }
                });

            migrationBuilder.InsertData(
                table: "CompanyTypes",
                columns: new[] { "CompanyTypeId", "CompanyTypeName", "CreatedAt", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), "Boutique", new DateOnly(2026, 4, 15), null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), "Commerce en ligne", new DateOnly(2026, 4, 15), null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), "Food truck", new DateOnly(2026, 4, 15), null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), "Étalage", new DateOnly(2026, 4, 15), null },
                    { new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), "Garage", new DateOnly(2026, 4, 15), null },
                    { new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a6"), "Imprimerie", new DateOnly(2026, 4, 15), null },
                    { new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a7"), "Autre", new DateOnly(2026, 4, 15), null },
                    { new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a8"), "Pharmacie", new DateOnly(2026, 4, 15), null }
                });

            migrationBuilder.InsertData(
                table: "Educations",
                columns: new[] { "EducationId", "CreatedAt", "EducationName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), "Graduat", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), "Licence", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateOnly(2026, 4, 15), "Primaires", null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), new DateOnly(2026, 4, 15), "Autres", null },
                    { new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), new DateOnly(2026, 4, 15), "Diplôme d’État", null },
                    { new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a6"), new DateOnly(2026, 4, 15), "Sans", null }
                });

            migrationBuilder.InsertData(
                table: "EmploymentStatuses",
                columns: new[] { "EmploymentStatusId", "CreatedAt", "EmploymentStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), "Auto-entrepreneur", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), "Chômeur", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateOnly(2026, 4, 15), "Employé", null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), new DateOnly(2026, 4, 15), "Etudiant", null }
                });

            migrationBuilder.InsertData(
                table: "EntrepreneurStatuses",
                columns: new[] { "EntrepreneurStatusId", "CreatedAt", "EntrepreneurStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("2b3c4d5e-0001-4f5e-8b2c-111111111111"), new DateOnly(2026, 4, 15), "Approuvé", null },
                    { new Guid("2b3c4d5e-0002-4f5e-8b2c-222222222222"), new DateOnly(2026, 4, 15), "Certifié", null },
                    { new Guid("2b3c4d5e-0003-4f5e-8b2c-333333333333"), new DateOnly(2026, 4, 15), "Compte ouvert", null },
                    { new Guid("2b3c4d5e-0004-4f5e-8b2c-444444444444"), new DateOnly(2026, 4, 15), "Dossier soumis", null },
                    { new Guid("2b3c4d5e-0005-4f5e-8b2c-555555555555"), new DateOnly(2026, 4, 15), "Formation compléte", null },
                    { new Guid("2b3c4d5e-0006-4f5e-8b2c-666666666666"), new DateOnly(2026, 4, 15), "Formation en cours", null },
                    { new Guid("2b3c4d5e-0007-4f5e-8b2c-777777777777"), new DateOnly(2026, 4, 15), "Inscrit", null }
                });

            migrationBuilder.InsertData(
                table: "MaritalStatuses",
                columns: new[] { "MaritalStatusId", "CreatedAt", "MaritalStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), "Célibataire", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), "Divorcé·e", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateOnly(2026, 4, 15), "Marié·e", null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), new DateOnly(2026, 4, 15), "Séparé·e", null },
                    { new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), new DateOnly(2026, 4, 15), "Veuf·ve", null }
                });

            migrationBuilder.InsertData(
                table: "Nationalities",
                columns: new[] { "NationalityId", "CreatedAt", "NationalityName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("3a1b4c5d-0001-4f6e-8c3d-111111111111"), new DateOnly(2026, 4, 15), "Algérien / Algérienne", null },
                    { new Guid("3a1b4c5d-0002-4f6e-8c3d-222222222222"), new DateOnly(2026, 4, 15), "Allemand / Allemande", null },
                    { new Guid("3a1b4c5d-0003-4f6e-8c3d-333333333333"), new DateOnly(2026, 4, 15), "Américain / Américaine (États-Unis)", null },
                    { new Guid("3a1b4c5d-0004-4f6e-8c3d-444444444444"), new DateOnly(2026, 4, 15), "Anglais / Anglaise", null },
                    { new Guid("3a1b4c5d-0005-4f6e-8c3d-555555555555"), new DateOnly(2026, 4, 15), "Angolais / Angolaise", null },
                    { new Guid("3a1b4c5d-0006-4f6e-8c3d-666666666666"), new DateOnly(2026, 4, 15), "Argentin / Argentine", null },
                    { new Guid("3a1b4c5d-0007-4f6e-8c3d-777777777777"), new DateOnly(2026, 4, 15), "Australien / Australienne", null },
                    { new Guid("3a1b4c5d-0008-4f6e-8c3d-888888888888"), new DateOnly(2026, 4, 15), "Autrichien / Autrichienne", null },
                    { new Guid("3a1b4c5d-0009-4f6e-8c3d-999999999999"), new DateOnly(2026, 4, 15), "Bangladais / Bangladaise", null },
                    { new Guid("3a1b4c5d-0010-4f6e-8c3d-101010101010"), new DateOnly(2026, 4, 15), "Belge / Belge", null },
                    { new Guid("3a1b4c5d-0011-4f6e-8c3d-111111111112"), new DateOnly(2026, 4, 15), "Béninois / Béninoise", null },
                    { new Guid("3a1b4c5d-0012-4f6e-8c3d-121212121212"), new DateOnly(2026, 4, 15), "Botswanais / Botswanaise", null },
                    { new Guid("3a1b4c5d-0013-4f6e-8c3d-131313131313"), new DateOnly(2026, 4, 15), "Brésilien / Brésilienne", null },
                    { new Guid("3a1b4c5d-0014-4f6e-8c3d-141414141414"), new DateOnly(2026, 4, 15), "Burundais / Burundaise", null },
                    { new Guid("3a1b4c5d-0015-4f6e-8c3d-151515151515"), new DateOnly(2026, 4, 15), "Burkinabé / Burkinabée", null },
                    { new Guid("3a1b4c5d-0016-4f6e-8c3d-161616161616"), new DateOnly(2026, 4, 15), "Cambodgien / Cambodgienne", null },
                    { new Guid("3a1b4c5d-0017-4f6e-8c3d-171717171717"), new DateOnly(2026, 4, 15), "Camerounais / Camerounaise", null },
                    { new Guid("3a1b4c5d-0018-4f6e-8c3d-181818181818"), new DateOnly(2026, 4, 15), "Canadien / Canadienne", null },
                    { new Guid("3a1b4c5d-0019-4f6e-8c3d-191919191919"), new DateOnly(2026, 4, 15), "Centrafricain / Centrafricaine", null },
                    { new Guid("3a1b4c5d-0020-4f6e-8c3d-202020202020"), new DateOnly(2026, 4, 15), "Chilien / Chilienne", null },
                    { new Guid("3a1b4c5d-0021-4f6e-8c3d-212121212121"), new DateOnly(2026, 4, 15), "Chinois / Chinoise", null },
                    { new Guid("3a1b4c5d-0022-4f6e-8c3d-222222222223"), new DateOnly(2026, 4, 15), "Colombien / Colombienne", null },
                    { new Guid("3a1b4c5d-0023-4f6e-8c3d-232323232323"), new DateOnly(2026, 4, 15), "Comorien / Comorienne", null },
                    { new Guid("3a1b4c5d-0024-4f6e-8c3d-242424242424"), new DateOnly(2026, 4, 15), "Congolais / Congolaise (Congo-Brazzaville)", null },
                    { new Guid("3a1b4c5d-0025-4f6e-8c3d-252525252525"), new DateOnly(2026, 4, 15), "Congolais / Congolaise (RDC)", null },
                    { new Guid("3a1b4c5d-0026-4f6e-8c3d-262626262626"), new DateOnly(2026, 4, 15), "Coréen / Coréenne", null },
                    { new Guid("3a1b4c5d-0027-4f6e-8c3d-272727272727"), new DateOnly(2026, 4, 15), "Cubain / Cubaine", null },
                    { new Guid("3a1b4c5d-0028-4f6e-8c3d-282828282828"), new DateOnly(2026, 4, 15), "Danois / Danoise", null },
                    { new Guid("3a1b4c5d-0029-4f6e-8c3d-292929292929"), new DateOnly(2026, 4, 15), "Djiboutien / Djiboutienne", null },
                    { new Guid("3a1b4c5d-0030-4f6e-8c3d-303030303030"), new DateOnly(2026, 4, 15), "Égyptien / Égyptienne", null },
                    { new Guid("3a1b4c5d-0031-4f6e-8c3d-313131313131"), new DateOnly(2026, 4, 15), "Émirati / Émiratie", null },
                    { new Guid("3a1b4c5d-0032-4f6e-8c3d-323232323232"), new DateOnly(2026, 4, 15), "Équatorien / Équatorienne", null },
                    { new Guid("3a1b4c5d-0033-4f6e-8c3d-333333333334"), new DateOnly(2026, 4, 15), "Espagnol / Espagnole", null },
                    { new Guid("3a1b4c5d-0034-4f6e-8c3d-343434343434"), new DateOnly(2026, 4, 15), "Éthiopien / Éthiopienne", null },
                    { new Guid("3a1b4c5d-0035-4f6e-8c3d-353535353535"), new DateOnly(2026, 4, 15), "Finlandais / Finlandaise", null },
                    { new Guid("3a1b4c5d-0036-4f6e-8c3d-363636363636"), new DateOnly(2026, 4, 15), "Fidjien / Fidjienne", null },
                    { new Guid("3a1b4c5d-0037-4f6e-8c3d-373737373737"), new DateOnly(2026, 4, 15), "Français / Française", null },
                    { new Guid("3a1b4c5d-0038-4f6e-8c3d-383838383838"), new DateOnly(2026, 4, 15), "Gabonais / Gabonaise", null },
                    { new Guid("3a1b4c5d-0039-4f6e-8c3d-393939393939"), new DateOnly(2026, 4, 15), "Ghanéen / Ghanéenne", null },
                    { new Guid("3a1b4c5d-0040-4f6e-8c3d-404040404040"), new DateOnly(2026, 4, 15), "Grec / Grecque", null },
                    { new Guid("3a1b4c5d-0041-4f6e-8c3d-414141414141"), new DateOnly(2026, 4, 15), "Guinéen / Guinéenne", null },
                    { new Guid("3a1b4c5d-0042-4f6e-8c3d-424242424242"), new DateOnly(2026, 4, 15), "Haïtien / Haïtienne", null },
                    { new Guid("3a1b4c5d-0043-4f6e-8c3d-434343434343"), new DateOnly(2026, 4, 15), "Hongrois / Hongroise", null },
                    { new Guid("3a1b4c5d-0044-4f6e-8c3d-444444444445"), new DateOnly(2026, 4, 15), "Indien / Indienne", null },
                    { new Guid("3a1b4c5d-0045-4f6e-8c3d-454545454545"), new DateOnly(2026, 4, 15), "Indonésien / Indonésienne", null },
                    { new Guid("3a1b4c5d-0046-4f6e-8c3d-464646464646"), new DateOnly(2026, 4, 15), "Irakien / Irakienne", null },
                    { new Guid("3a1b4c5d-0047-4f6e-8c3d-474747474747"), new DateOnly(2026, 4, 15), "Iranien / Iranienne", null },
                    { new Guid("3a1b4c5d-0048-4f6e-8c3d-484848484848"), new DateOnly(2026, 4, 15), "Irlandais / Irlandaise", null },
                    { new Guid("3a1b4c5d-0049-4f6e-8c3d-494949494949"), new DateOnly(2026, 4, 15), "Italien / Italienne", null },
                    { new Guid("3a1b4c5d-0050-4f6e-8c3d-505050505050"), new DateOnly(2026, 4, 15), "Ivoirien / Ivoirienne", null },
                    { new Guid("3a1b4c5d-0051-4f6e-8c3d-515151515151"), new DateOnly(2026, 4, 15), "Japonais / Japonaise", null },
                    { new Guid("3a1b4c5d-0052-4f6e-8c3d-525252525252"), new DateOnly(2026, 4, 15), "Jordanien / Jordanienne", null },
                    { new Guid("3a1b4c5d-0053-4f6e-8c3d-535353535353"), new DateOnly(2026, 4, 15), "Kenyan / Kényane", null },
                    { new Guid("3a1b4c5d-0054-4f6e-8c3d-545454545454"), new DateOnly(2026, 4, 15), "Koweïtien / Koweïtienne", null },
                    { new Guid("3a1b4c5d-0055-4f6e-8c3d-555555555556"), new DateOnly(2026, 4, 15), "Libanais / Libanaise", null },
                    { new Guid("3a1b4c5d-0056-4f6e-8c3d-565656565656"), new DateOnly(2026, 4, 15), "Libyen / Libyenne", null },
                    { new Guid("3a1b4c5d-0057-4f6e-8c3d-575757575757"), new DateOnly(2026, 4, 15), "Malien / Malienne", null },
                    { new Guid("3a1b4c5d-0058-4f6e-8c3d-585858585858"), new DateOnly(2026, 4, 15), "Marocain / Marocaine", null },
                    { new Guid("3a1b4c5d-0059-4f6e-8c3d-595959595959"), new DateOnly(2026, 4, 15), "Mauritanien / Mauritanienne", null },
                    { new Guid("3a1b4c5d-0060-4f6e-8c3d-606060606060"), new DateOnly(2026, 4, 15), "Malagasy / Malgache", null },
                    { new Guid("3a1b4c5d-0061-4f6e-8c3d-616161616161"), new DateOnly(2026, 4, 15), "Mexicain / Mexicaine", null },
                    { new Guid("3a1b4c5d-0062-4f6e-8c3d-626262626262"), new DateOnly(2026, 4, 15), "Mozambicain / Mozambicaine", null },
                    { new Guid("3a1b4c5d-0063-4f6e-8c3d-636363636363"), new DateOnly(2026, 4, 15), "Namibien / Namibienne", null },
                    { new Guid("3a1b4c5d-0064-4f6e-8c3d-646464646464"), new DateOnly(2026, 4, 15), "Néerlandais / Néerlandaise", null },
                    { new Guid("3a1b4c5d-0065-4f6e-8c3d-656565656565"), new DateOnly(2026, 4, 15), "Néo-Zélandais / Néo-Zélandaise", null },
                    { new Guid("3a1b4c5d-0066-4f6e-8c3d-666666666667"), new DateOnly(2026, 4, 15), "Nigérian / Nigériane", null },
                    { new Guid("3a1b4c5d-0067-4f6e-8c3d-676767676767"), new DateOnly(2026, 4, 15), "Nigérien / Nigérienne", null },
                    { new Guid("3a1b4c5d-0068-4f6e-8c3d-686868686868"), new DateOnly(2026, 4, 15), "Norvégien / Norvégienne", null },
                    { new Guid("3a1b4c5d-0069-4f6e-8c3d-696969696969"), new DateOnly(2026, 4, 15), "Ougandais / Ougandaise", null },
                    { new Guid("3a1b4c5d-0070-4f6e-8c3d-707070707070"), new DateOnly(2026, 4, 15), "Pakistanais / Pakistanaise", null },
                    { new Guid("3a1b4c5d-0071-4f6e-8c3d-717171717171"), new DateOnly(2026, 4, 15), "Péruvien / Péruvienne", null },
                    { new Guid("3a1b4c5d-0072-4f6e-8c3d-727272727272"), new DateOnly(2026, 4, 15), "Philippin / Philippine", null },
                    { new Guid("3a1b4c5d-0073-4f6e-8c3d-737373737373"), new DateOnly(2026, 4, 15), "Polonais / Polonaise", null },
                    { new Guid("3a1b4c5d-0074-4f6e-8c3d-747474747474"), new DateOnly(2026, 4, 15), "Portugais / Portugaise", null },
                    { new Guid("3a1b4c5d-0075-4f6e-8c3d-757575757575"), new DateOnly(2026, 4, 15), "Qatarien / Qatarienne", null },
                    { new Guid("3a1b4c5d-0076-4f6e-8c3d-767676767676"), new DateOnly(2026, 4, 15), "Roumain / Roumaine", null },
                    { new Guid("3a1b4c5d-0077-4f6e-8c3d-777777777778"), new DateOnly(2026, 4, 15), "Russe / Russe", null },
                    { new Guid("3a1b4c5d-0078-4f6e-8c3d-787878787878"), new DateOnly(2026, 4, 15), "Rwandais / Rwandaise", null },
                    { new Guid("3a1b4c5d-0079-4f6e-8c3d-797979797979"), new DateOnly(2026, 4, 15), "Saoudien / Saoudienne", null },
                    { new Guid("3a1b4c5d-0080-4f6e-8c3d-808080808080"), new DateOnly(2026, 4, 15), "Sénégalais / Sénégalaise", null },
                    { new Guid("3a1b4c5d-0081-4f6e-8c3d-818181818181"), new DateOnly(2026, 4, 15), "Serbe / Serbe", null },
                    { new Guid("3a1b4c5d-0082-4f6e-8c3d-828282828282"), new DateOnly(2026, 4, 15), "Somalien / Somalienne", null },
                    { new Guid("3a1b4c5d-0083-4f6e-8c3d-838383838383"), new DateOnly(2026, 4, 15), "Soudanais / Soudanaise", null },
                    { new Guid("3a1b4c5d-0084-4f6e-8c3d-848484848484"), new DateOnly(2026, 4, 15), "Sud-Africain / Sud-Africaine", null },
                    { new Guid("3a1b4c5d-0085-4f6e-8c3d-858585858585"), new DateOnly(2026, 4, 15), "Suédois / Suédoise", null },
                    { new Guid("3a1b4c5d-0086-4f6e-8c3d-868686868686"), new DateOnly(2026, 4, 15), "Suisse / Suisse", null },
                    { new Guid("3a1b4c5d-0087-4f6e-8c3d-878787878787"), new DateOnly(2026, 4, 15), "Syrien / Syrienne", null },
                    { new Guid("3a1b4c5d-0088-4f6e-8c3d-888888888889"), new DateOnly(2026, 4, 15), "Tchadien / Tchadienne", null },
                    { new Guid("3a1b4c5d-0089-4f6e-8c3d-898989898989"), new DateOnly(2026, 4, 15), "Tanzanien / Tanzanienne", null },
                    { new Guid("3a1b4c5d-0090-4f6e-8c3d-909090909090"), new DateOnly(2026, 4, 15), "Thaïlandais / Thaïlandaise", null },
                    { new Guid("3a1b4c5d-0091-4f6e-8c3d-919191919191"), new DateOnly(2026, 4, 15), "Togolais / Togolaise", null },
                    { new Guid("3a1b4c5d-0092-4f6e-8c3d-929292929292"), new DateOnly(2026, 4, 15), "Tunisien / Tunisienne", null },
                    { new Guid("3a1b4c5d-0093-4f6e-8c3d-939393939393"), new DateOnly(2026, 4, 15), "Turc / Turque", null },
                    { new Guid("3a1b4c5d-0094-4f6e-8c3d-949494949494"), new DateOnly(2026, 4, 15), "Ukrainien / Ukrainienne", null },
                    { new Guid("3a1b4c5d-0095-4f6e-8c3d-959595959595"), new DateOnly(2026, 4, 15), "Vénézuélien / Vénézuélienne", null },
                    { new Guid("3a1b4c5d-0096-4f6e-8c3d-969696969696"), new DateOnly(2026, 4, 15), "Vietnamien / Vietnamienne", null },
                    { new Guid("3a1b4c5d-0097-4f6e-8c3d-979797979797"), new DateOnly(2026, 4, 15), "Zambien / Zambienne", null },
                    { new Guid("3a1b4c5d-0098-4f6e-8c3d-989898989898"), new DateOnly(2026, 4, 15), "Zimbabwéen / Zimbabwéenne", null }
                });

            migrationBuilder.InsertData(
                table: "OwnershipTypes",
                columns: new[] { "OwnershipTypeId", "CreatedAt", "OwnershipTypeName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), "Collective", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), "Individuelle", null }
                });

            migrationBuilder.InsertData(
                table: "ProjectStatuses",
                columns: new[] { "ProjectStatusId", "CreatedAt", "ProjectStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), "Approuvé", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), "En revision", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateOnly(2026, 4, 15), "Rejeté", null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), new DateOnly(2026, 4, 15), "Soumis", null }
                });

            migrationBuilder.InsertData(
                table: "Provinces",
                columns: new[] { "ProvinceId", "CreatedAt", "ProvinceName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-0001-4f5e-8a1b-111111111111"), new DateOnly(2026, 4, 15), "Bas-Uele", null },
                    { new Guid("a1b2c3d4-0002-4f5e-8a1b-222222222222"), new DateOnly(2026, 4, 15), "Équateur", null },
                    { new Guid("a1b2c3d4-0003-4f5e-8a1b-333333333333"), new DateOnly(2026, 4, 15), "Haut-Katanga", null },
                    { new Guid("a1b2c3d4-0004-4f5e-8a1b-444444444444"), new DateOnly(2026, 4, 15), "Haut-Lomami", null },
                    { new Guid("a1b2c3d4-0005-4f5e-8a1b-555555555555"), new DateOnly(2026, 4, 15), "Haut-Uele", null },
                    { new Guid("a1b2c3d4-0006-4f5e-8a1b-666666666666"), new DateOnly(2026, 4, 15), "Ituri", null },
                    { new Guid("a1b2c3d4-0007-4f5e-8a1b-777777777777"), new DateOnly(2026, 4, 15), "Kasaï", null },
                    { new Guid("a1b2c3d4-0008-4f5e-8a1b-888888888888"), new DateOnly(2026, 4, 15), "Kasaï-Central", null },
                    { new Guid("a1b2c3d4-0009-4f5e-8a1b-999999999999"), new DateOnly(2026, 4, 15), "Kasaï-Oriental", null },
                    { new Guid("a1b2c3d4-0010-4f5e-8a1b-101010101010"), new DateOnly(2026, 4, 15), "Kinshasa", null },
                    { new Guid("a1b2c3d4-0011-4f5e-8a1b-111111111110"), new DateOnly(2026, 4, 15), "Kongo-Central", null },
                    { new Guid("a1b2c3d4-0012-4f5e-8a1b-121212121212"), new DateOnly(2026, 4, 15), "Kwango", null },
                    { new Guid("a1b2c3d4-0013-4f5e-8a1b-131313131313"), new DateOnly(2026, 4, 15), "Kwilu", null },
                    { new Guid("a1b2c3d4-0014-4f5e-8a1b-141414141414"), new DateOnly(2026, 4, 15), "Lomami", null },
                    { new Guid("a1b2c3d4-0015-4f5e-8a1b-151515151515"), new DateOnly(2026, 4, 15), "Lualaba", null },
                    { new Guid("a1b2c3d4-0016-4f5e-8a1b-161616161616"), new DateOnly(2026, 4, 15), "Mai-Ndombe", null },
                    { new Guid("a1b2c3d4-0017-4f5e-8a1b-171717171717"), new DateOnly(2026, 4, 15), "Maniema", null },
                    { new Guid("a1b2c3d4-0018-4f5e-8a1b-181818181818"), new DateOnly(2026, 4, 15), "Mongala", null },
                    { new Guid("a1b2c3d4-0019-4f5e-8a1b-191919191919"), new DateOnly(2026, 4, 15), "Nord-Kivu", null },
                    { new Guid("a1b2c3d4-0020-4f5e-8a1b-202020202020"), new DateOnly(2026, 4, 15), "Nord-Ubangi", null },
                    { new Guid("a1b2c3d4-0021-4f5e-8a1b-212121212121"), new DateOnly(2026, 4, 15), "Sankuru", null },
                    { new Guid("a1b2c3d4-0022-4f5e-8a1b-222222222222"), new DateOnly(2026, 4, 15), "Sud-Kivu", null },
                    { new Guid("a1b2c3d4-0023-4f5e-8a1b-232323232323"), new DateOnly(2026, 4, 15), "Sud-Ubangi", null },
                    { new Guid("a1b2c3d4-0024-4f5e-8a1b-242424242424"), new DateOnly(2026, 4, 15), "Tanganyika", null },
                    { new Guid("a1b2c3d4-0025-4f5e-8a1b-252525252525"), new DateOnly(2026, 4, 15), "Tshopo", null },
                    { new Guid("a1b2c3d4-0026-4f5e-8a1b-262626262626"), new DateOnly(2026, 4, 15), "Tshuapa", null }
                });

            migrationBuilder.InsertData(
                table: "TrainingModes",
                columns: new[] { "TrainingModeId", "CreatedAt", "TrainingModeName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), "In-person", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), "Online", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateOnly(2026, 4, 15), "Hybrid", null }
                });

            migrationBuilder.InsertData(
                table: "TrainingStatuses",
                columns: new[] { "TrainingStatusId", "CreatedAt", "TrainingStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), "Completed", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), "In Progress", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateOnly(2026, 4, 15), "Initiated", null }
                });

            migrationBuilder.InsertData(
                table: "WorkshopModes",
                columns: new[] { "WorkshopModeId", "CreatedAt", "UpdatedAt", "WorkshopModeName" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), null, "In-person" },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), null, "Online" },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateOnly(2026, 4, 15), null, "Hybrid" }
                });

            migrationBuilder.InsertData(
                table: "WorkshopStatuses",
                columns: new[] { "WorkshopStatusId", "CreatedAt", "UpdatedAt", "WorkshopStatusName" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateOnly(2026, 4, 15), null, "Completed" },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateOnly(2026, 4, 15), null, "In Progress" },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateOnly(2026, 4, 15), null, "Initiated" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Banks_BankName",
                table: "Banks",
                column: "BankName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cities_CityName_ProvinceId",
                table: "Cities",
                columns: new[] { "CityName", "ProvinceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cities_ProvinceId",
                table: "Cities",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_BankId",
                table: "Companies",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CityOfEstablishmentId",
                table: "Companies",
                column: "CityOfEstablishmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanyTypeId",
                table: "Companies",
                column: "CompanyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_EntrepreneurId",
                table: "Companies",
                column: "EntrepreneurId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Companies_OwnershipTypeId",
                table: "Companies",
                column: "OwnershipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_SectorId",
                table: "Companies",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyTypes_CompanyTypeName",
                table: "CompanyTypes",
                column: "CompanyTypeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Educations_EducationName",
                table: "Educations",
                column: "EducationName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmploymentStatuses_EmploymentStatusName",
                table: "EmploymentStatuses",
                column: "EmploymentStatusName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Entrepreneurs_EducationId",
                table: "Entrepreneurs",
                column: "EducationId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrepreneurs_EmploymentStatusId",
                table: "Entrepreneurs",
                column: "EmploymentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrepreneurs_EntrepreneurStatusId",
                table: "Entrepreneurs",
                column: "EntrepreneurStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrepreneurs_MaritalStatusId",
                table: "Entrepreneurs",
                column: "MaritalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrepreneurs_NationalityId",
                table: "Entrepreneurs",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrepreneurs_ProvinceId",
                table: "Entrepreneurs",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrepreneurs_SpouseId",
                table: "Entrepreneurs",
                column: "SpouseId",
                unique: true,
                filter: "[SpouseId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurStatuses_EntrepreneurStatusName",
                table: "EntrepreneurStatuses",
                column: "EntrepreneurStatusName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurTrainingSessions_EntrepreneurId_TrainingSessionId",
                table: "EntrepreneurTrainingSessions",
                columns: new[] { "EntrepreneurId", "TrainingSessionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurTrainingSessions_TrainingModeId",
                table: "EntrepreneurTrainingSessions",
                column: "TrainingModeId");

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurTrainingSessions_TrainingSessionId",
                table: "EntrepreneurTrainingSessions",
                column: "TrainingSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshopSessions_EntrepreneurId_WorkshopSessionId",
                table: "EntrepreneurWorkshopSessions",
                columns: new[] { "EntrepreneurId", "WorkshopSessionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshopSessions_WorkshopId",
                table: "EntrepreneurWorkshopSessions",
                column: "WorkshopId");

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshopSessions_WorkshopModeId",
                table: "EntrepreneurWorkshopSessions",
                column: "WorkshopModeId");

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurWorkshopSessions_WorkshopSessionId",
                table: "EntrepreneurWorkshopSessions",
                column: "WorkshopSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingProposals_EntrepreneurId",
                table: "FundingProposals",
                column: "EntrepreneurId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FundingProposals_ProjectStatusId",
                table: "FundingProposals",
                column: "ProjectStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_MaritalStatuses_MaritalStatusName",
                table: "MaritalStatuses",
                column: "MaritalStatusName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Nationalities_NationalityName",
                table: "Nationalities",
                column: "NationalityName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OwnershipTypes_OwnershipTypeName",
                table: "OwnershipTypes",
                column: "OwnershipTypeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectStatuses_ProjectStatusName",
                table: "ProjectStatuses",
                column: "ProjectStatusName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Provinces_ProvinceName",
                table: "Provinces",
                column: "ProvinceName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingModes_TrainingModeName",
                table: "TrainingModes",
                column: "TrainingModeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingModules_TrainingStatusId",
                table: "TrainingModules",
                column: "TrainingStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingModules_TrainingTitle",
                table: "TrainingModules",
                column: "TrainingTitle",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessionAttendance_EntrepreneurId_TrainingSessionId",
                table: "TrainingSessionAttendance",
                columns: new[] { "EntrepreneurId", "TrainingSessionId" });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessions_TrainingModuleId",
                table: "TrainingSessions",
                column: "TrainingModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingStatuses_TrainingStatusName",
                table: "TrainingStatuses",
                column: "TrainingStatusName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopModes_WorkshopModeName",
                table: "WorkshopModes",
                column: "WorkshopModeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Workshops_WorkshopStatusId",
                table: "Workshops",
                column: "WorkshopStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Workshops_WorkshopTitle",
                table: "Workshops",
                column: "WorkshopTitle",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopSessionAttendances_EntrepreneurId_WorkshopSessionId",
                table: "WorkshopSessionAttendances",
                columns: new[] { "EntrepreneurId", "WorkshopSessionId" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopSessions_WorkshopId",
                table: "WorkshopSessions",
                column: "WorkshopId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopStatuses_WorkshopStatusName",
                table: "WorkshopStatuses",
                column: "WorkshopStatusName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "FundingProposals");

            migrationBuilder.DropTable(
                name: "TrainingSessionAttendance");

            migrationBuilder.DropTable(
                name: "WorkshopSessionAttendances");

            migrationBuilder.DropTable(
                name: "Banks");

            migrationBuilder.DropTable(
                name: "BusinessSectors");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "CompanyTypes");

            migrationBuilder.DropTable(
                name: "OwnershipTypes");

            migrationBuilder.DropTable(
                name: "ProjectStatuses");

            migrationBuilder.DropTable(
                name: "EntrepreneurTrainingSessions");

            migrationBuilder.DropTable(
                name: "EntrepreneurWorkshopSessions");

            migrationBuilder.DropTable(
                name: "TrainingModes");

            migrationBuilder.DropTable(
                name: "TrainingSessions");

            migrationBuilder.DropTable(
                name: "Entrepreneurs");

            migrationBuilder.DropTable(
                name: "WorkshopModes");

            migrationBuilder.DropTable(
                name: "WorkshopSessions");

            migrationBuilder.DropTable(
                name: "TrainingModules");

            migrationBuilder.DropTable(
                name: "Educations");

            migrationBuilder.DropTable(
                name: "EmploymentStatuses");

            migrationBuilder.DropTable(
                name: "EntrepreneurStatuses");

            migrationBuilder.DropTable(
                name: "MaritalStatuses");

            migrationBuilder.DropTable(
                name: "Nationalities");

            migrationBuilder.DropTable(
                name: "Provinces");

            migrationBuilder.DropTable(
                name: "Workshops");

            migrationBuilder.DropTable(
                name: "TrainingStatuses");

            migrationBuilder.DropTable(
                name: "WorkshopStatuses");
        }
    }
}
