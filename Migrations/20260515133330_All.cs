using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EquityYouthApp.Migrations
{
    /// <inheritdoc />
    public partial class All : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlacklistedTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsLogout = table.Column<bool>(type: "bit", nullable: false),
                    ExpireAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlacklistedTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BusinessSectors",
                columns: table => new
                {
                    SectorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    EntrepreneurStatusName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrepreneurStatuses", x => x.EntrepreneurStatusId);
                });

            migrationBuilder.CreateTable(
                name: "IpLoginAttempts",
                columns: table => new
                {
                    IpLoginAttemptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttemptAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IpLoginAttempts", x => x.IpLoginAttemptId);
                });

            migrationBuilder.CreateTable(
                name: "MaritalStatuses",
                columns: table => new
                {
                    MaritalStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaritalStatusName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nationalities", x => x.NationalityId);
                });

            migrationBuilder.CreateTable(
                name: "ProjectStatuses",
                columns: table => new
                {
                    ProjectStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectStatusName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provinces", x => x.ProvinceId);
                });

            migrationBuilder.CreateTable(
                name: "Psis",
                columns: table => new
                {
                    PsiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PsiName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPasswordActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailedLoginAttempts = table.Column<int>(type: "int", nullable: false),
                    LockoutEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PasswordResetToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordResetTokenExpireAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Psis", x => x.PsiId);
                });

            migrationBuilder.CreateTable(
                name: "Spouses",
                columns: table => new
                {
                    SpouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SpouseFullName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Spouses", x => x.SpouseId);
                });

            migrationBuilder.CreateTable(
                name: "Trainers",
                columns: table => new
                {
                    TrainerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainers", x => x.TrainerId);
                });

            migrationBuilder.CreateTable(
                name: "TrainingModes",
                columns: table => new
                {
                    TrainingModeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingModeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                name: "LoginHistories",
                columns: table => new
                {
                    LoginHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PsiId = table.Column<int>(type: "int", nullable: false),
                    LoginAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginHistories", x => x.LoginHistoryId);
                    table.ForeignKey(
                        name: "FK_LoginHistories_Psis_PsiId",
                        column: x => x.PsiId,
                        principalTable: "Psis",
                        principalColumn: "PsiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Entrepreneurs",
                columns: table => new
                {
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailEntrepreneur = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    AddressEntrepreneur = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GenderEntrepreneur = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    ProvinceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NationalityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EducationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaritalStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PsiId = table.Column<int>(type: "int", nullable: true),
                    EmploymentStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SpouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.ForeignKey(
                        name: "FK_Entrepreneurs_Psis_PsiId",
                        column: x => x.PsiId,
                        principalTable: "Psis",
                        principalColumn: "PsiId");
                    table.ForeignKey(
                        name: "FK_Entrepreneurs_Spouses_SpouseId",
                        column: x => x.SpouseId,
                        principalTable: "Spouses",
                        principalColumn: "SpouseId");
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    AddressReference = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AddressUpdatedAt = table.Column<DateOnly>(type: "date", nullable: false),
                    EmployeeCount = table.Column<short>(type: "smallint", nullable: false),
                    CityOfEstablishmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    YearOfCreation = table.Column<short>(type: "smallint", nullable: false),
                    BusinessActivity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CompanyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.CompanyId);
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
                });

            migrationBuilder.CreateTable(
                name: "EntrepreneurEntrepreneurStatuses",
                columns: table => new
                {
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrepreneurEntrepreneurStatuses", x => new { x.EntrepreneurId, x.EntrepreneurStatusId });
                    table.ForeignKey(
                        name: "FK_EntrepreneurEntrepreneurStatuses_EntrepreneurStatuses_EntrepreneurStatusId",
                        column: x => x.EntrepreneurStatusId,
                        principalTable: "EntrepreneurStatuses",
                        principalColumn: "EntrepreneurStatusId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntrepreneurEntrepreneurStatuses_Entrepreneurs_EntrepreneurId",
                        column: x => x.EntrepreneurId,
                        principalTable: "Entrepreneurs",
                        principalColumn: "EntrepreneurId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EntrepreneurLocations",
                columns: table => new
                {
                    EntrepreneurLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurLocationLatitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    EntrepreneurLocationLongitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    EntrepreneurLocationAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrepreneurLocations", x => x.EntrepreneurLocationId);
                    table.ForeignKey(
                        name: "FK_EntrepreneurLocations_Entrepreneurs_EntrepreneurId",
                        column: x => x.EntrepreneurId,
                        principalTable: "Entrepreneurs",
                        principalColumn: "EntrepreneurId",
                        onDelete: ReferentialAction.Cascade);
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
                    NumberOfDays = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    NumberOfDays = table.Column<int>(type: "int", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                name: "CompanyLocation",
                columns: table => new
                {
                    CompanyLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyLocationLatitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    CompanyLocationLongitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    CompanyLocationAddress = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyLocation", x => x.CompanyLocationId);
                    table.ForeignKey(
                        name: "FK_CompanyLocation_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FundingProposalProjectStatuses",
                columns: table => new
                {
                    ProjectStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FundingProposalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundingProposalProjectStatuses", x => new { x.FundingProposalId, x.ProjectStatusId });
                    table.ForeignKey(
                        name: "FK_FundingProposalProjectStatuses_FundingProposals_FundingProposalId",
                        column: x => x.FundingProposalId,
                        principalTable: "FundingProposals",
                        principalColumn: "FundingProposalId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FundingProposalProjectStatuses_ProjectStatuses_ProjectStatusId",
                        column: x => x.ProjectStatusId,
                        principalTable: "ProjectStatuses",
                        principalColumn: "ProjectStatusId",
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
                name: "TrainerTrainingSessions",
                columns: table => new
                {
                    TrainerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainerTrainingSessions", x => new { x.TrainerId, x.TrainingSessionId });
                    table.ForeignKey(
                        name: "FK_TrainerTrainingSessions_Trainers_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "Trainers",
                        principalColumn: "TrainerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrainerTrainingSessions_TrainingSessions_TrainingSessionId",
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
                name: "TrainerWorkshopSessions",
                columns: table => new
                {
                    TrainerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkshopSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainerWorkshopSessions", x => new { x.TrainerId, x.WorkshopSessionId });
                    table.ForeignKey(
                        name: "FK_TrainerWorkshopSessions_Trainers_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "Trainers",
                        principalColumn: "TrainerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrainerWorkshopSessions_WorkshopSessions_WorkshopSessionId",
                        column: x => x.WorkshopSessionId,
                        principalTable: "WorkshopSessions",
                        principalColumn: "WorkshopSessionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrainingSessionAttendances",
                columns: table => new
                {
                    AttendanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntrepreneurId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Minutes = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingSessionAttendances", x => x.AttendanceId);
                    table.ForeignKey(
                        name: "FK_TrainingSessionAttendances_EntrepreneurTrainingSessions_EntrepreneurId_TrainingSessionId",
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
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                table: "CompanyTypes",
                columns: new[] { "CompanyTypeId", "CompanyTypeName", "CreatedAt", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), "Boutique", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), "Commerce en ligne", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), "Food truck", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), "Étalage", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), "Garage", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a6"), "Imprimerie", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a7"), "Autre", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a8"), "Pharmacie", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                table: "Educations",
                columns: new[] { "EducationId", "CreatedAt", "EducationName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Graduat", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Licence", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Primaires", null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Autres", null },
                    { new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Diplôme d’État", null },
                    { new Guid("ea504c3e-231d-4711-af21-d5a687bcb2a6"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Sans", null }
                });

            migrationBuilder.InsertData(
                table: "EmploymentStatuses",
                columns: new[] { "EmploymentStatusId", "CreatedAt", "EmploymentStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Auto-entrepreneur", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Chômeur", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Employé", null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Etudiant", null }
                });

            migrationBuilder.InsertData(
                table: "EntrepreneurStatuses",
                columns: new[] { "EntrepreneurStatusId", "CreatedAt", "EntrepreneurStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("2b3c4d5e-0001-4f5e-8b2c-111111111111"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Approved", null },
                    { new Guid("2b3c4d5e-0002-4f5e-8b2c-222222222222"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Certified", null },
                    { new Guid("2b3c4d5e-0003-4f5e-8b2c-333333333333"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Bank account opened", null },
                    { new Guid("2b3c4d5e-0005-4f5e-8b2c-555555555555"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Trained", null },
                    { new Guid("2b3c4d5e-0007-4f5e-8b2c-777777777777"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Enrolled", null }
                });

            migrationBuilder.InsertData(
                table: "MaritalStatuses",
                columns: new[] { "MaritalStatusId", "CreatedAt", "MaritalStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Célibataire", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Divorcé·e", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Marié·e", null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Séparé·e", null },
                    { new Guid("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Veuf·ve", null }
                });

            migrationBuilder.InsertData(
                table: "Nationalities",
                columns: new[] { "NationalityId", "CreatedAt", "NationalityName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("3a1b4c5d-0001-4f6e-8c3d-111111111111"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Algérien / Algérienne", null },
                    { new Guid("3a1b4c5d-0002-4f6e-8c3d-222222222222"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Allemand / Allemande", null },
                    { new Guid("3a1b4c5d-0003-4f6e-8c3d-333333333333"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Américain / Américaine (États-Unis)", null },
                    { new Guid("3a1b4c5d-0004-4f6e-8c3d-444444444444"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Anglais / Anglaise", null },
                    { new Guid("3a1b4c5d-0005-4f6e-8c3d-555555555555"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Angolais / Angolaise", null },
                    { new Guid("3a1b4c5d-0006-4f6e-8c3d-666666666666"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Argentin / Argentine", null },
                    { new Guid("3a1b4c5d-0007-4f6e-8c3d-777777777777"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Australien / Australienne", null },
                    { new Guid("3a1b4c5d-0008-4f6e-8c3d-888888888888"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Autrichien / Autrichienne", null },
                    { new Guid("3a1b4c5d-0009-4f6e-8c3d-999999999999"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Bangladais / Bangladaise", null },
                    { new Guid("3a1b4c5d-0010-4f6e-8c3d-101010101010"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Belge / Belge", null },
                    { new Guid("3a1b4c5d-0011-4f6e-8c3d-111111111112"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Béninois / Béninoise", null },
                    { new Guid("3a1b4c5d-0012-4f6e-8c3d-121212121212"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Botswanais / Botswanaise", null },
                    { new Guid("3a1b4c5d-0013-4f6e-8c3d-131313131313"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Brésilien / Brésilienne", null },
                    { new Guid("3a1b4c5d-0014-4f6e-8c3d-141414141414"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Burundais / Burundaise", null },
                    { new Guid("3a1b4c5d-0015-4f6e-8c3d-151515151515"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Burkinabé / Burkinabée", null },
                    { new Guid("3a1b4c5d-0016-4f6e-8c3d-161616161616"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Cambodgien / Cambodgienne", null },
                    { new Guid("3a1b4c5d-0017-4f6e-8c3d-171717171717"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Camerounais / Camerounaise", null },
                    { new Guid("3a1b4c5d-0018-4f6e-8c3d-181818181818"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Canadien / Canadienne", null },
                    { new Guid("3a1b4c5d-0019-4f6e-8c3d-191919191919"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Centrafricain / Centrafricaine", null },
                    { new Guid("3a1b4c5d-0020-4f6e-8c3d-202020202020"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Chilien / Chilienne", null },
                    { new Guid("3a1b4c5d-0021-4f6e-8c3d-212121212121"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Chinois / Chinoise", null },
                    { new Guid("3a1b4c5d-0022-4f6e-8c3d-222222222223"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Colombien / Colombienne", null },
                    { new Guid("3a1b4c5d-0023-4f6e-8c3d-232323232323"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Comorien / Comorienne", null },
                    { new Guid("3a1b4c5d-0024-4f6e-8c3d-242424242424"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Congolais / Congolaise (Congo-Brazzaville)", null },
                    { new Guid("3a1b4c5d-0025-4f6e-8c3d-252525252525"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Congolais / Congolaise (RDC)", null },
                    { new Guid("3a1b4c5d-0026-4f6e-8c3d-262626262626"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Coréen / Coréenne", null },
                    { new Guid("3a1b4c5d-0027-4f6e-8c3d-272727272727"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Cubain / Cubaine", null },
                    { new Guid("3a1b4c5d-0028-4f6e-8c3d-282828282828"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Danois / Danoise", null },
                    { new Guid("3a1b4c5d-0029-4f6e-8c3d-292929292929"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Djiboutien / Djiboutienne", null },
                    { new Guid("3a1b4c5d-0030-4f6e-8c3d-303030303030"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Égyptien / Égyptienne", null },
                    { new Guid("3a1b4c5d-0031-4f6e-8c3d-313131313131"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Émirati / Émiratie", null },
                    { new Guid("3a1b4c5d-0032-4f6e-8c3d-323232323232"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Équatorien / Équatorienne", null },
                    { new Guid("3a1b4c5d-0033-4f6e-8c3d-333333333334"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Espagnol / Espagnole", null },
                    { new Guid("3a1b4c5d-0034-4f6e-8c3d-343434343434"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Éthiopien / Éthiopienne", null },
                    { new Guid("3a1b4c5d-0035-4f6e-8c3d-353535353535"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Finlandais / Finlandaise", null },
                    { new Guid("3a1b4c5d-0036-4f6e-8c3d-363636363636"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Fidjien / Fidjienne", null },
                    { new Guid("3a1b4c5d-0037-4f6e-8c3d-373737373737"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Français / Française", null },
                    { new Guid("3a1b4c5d-0038-4f6e-8c3d-383838383838"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Gabonais / Gabonaise", null },
                    { new Guid("3a1b4c5d-0039-4f6e-8c3d-393939393939"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Ghanéen / Ghanéenne", null },
                    { new Guid("3a1b4c5d-0040-4f6e-8c3d-404040404040"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Grec / Grecque", null },
                    { new Guid("3a1b4c5d-0041-4f6e-8c3d-414141414141"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Guinéen / Guinéenne", null },
                    { new Guid("3a1b4c5d-0042-4f6e-8c3d-424242424242"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Haïtien / Haïtienne", null },
                    { new Guid("3a1b4c5d-0043-4f6e-8c3d-434343434343"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Hongrois / Hongroise", null },
                    { new Guid("3a1b4c5d-0044-4f6e-8c3d-444444444445"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Indien / Indienne", null },
                    { new Guid("3a1b4c5d-0045-4f6e-8c3d-454545454545"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Indonésien / Indonésienne", null },
                    { new Guid("3a1b4c5d-0046-4f6e-8c3d-464646464646"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Irakien / Irakienne", null },
                    { new Guid("3a1b4c5d-0047-4f6e-8c3d-474747474747"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Iranien / Iranienne", null },
                    { new Guid("3a1b4c5d-0048-4f6e-8c3d-484848484848"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Irlandais / Irlandaise", null },
                    { new Guid("3a1b4c5d-0049-4f6e-8c3d-494949494949"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Italien / Italienne", null },
                    { new Guid("3a1b4c5d-0050-4f6e-8c3d-505050505050"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Ivoirien / Ivoirienne", null },
                    { new Guid("3a1b4c5d-0051-4f6e-8c3d-515151515151"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Japonais / Japonaise", null },
                    { new Guid("3a1b4c5d-0052-4f6e-8c3d-525252525252"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Jordanien / Jordanienne", null },
                    { new Guid("3a1b4c5d-0053-4f6e-8c3d-535353535353"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Kenyan / Kényane", null },
                    { new Guid("3a1b4c5d-0054-4f6e-8c3d-545454545454"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Koweïtien / Koweïtienne", null },
                    { new Guid("3a1b4c5d-0055-4f6e-8c3d-555555555556"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Libanais / Libanaise", null },
                    { new Guid("3a1b4c5d-0056-4f6e-8c3d-565656565656"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Libyen / Libyenne", null },
                    { new Guid("3a1b4c5d-0057-4f6e-8c3d-575757575757"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Malien / Malienne", null },
                    { new Guid("3a1b4c5d-0058-4f6e-8c3d-585858585858"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Marocain / Marocaine", null },
                    { new Guid("3a1b4c5d-0059-4f6e-8c3d-595959595959"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Mauritanien / Mauritanienne", null },
                    { new Guid("3a1b4c5d-0060-4f6e-8c3d-606060606060"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Malagasy / Malgache", null },
                    { new Guid("3a1b4c5d-0061-4f6e-8c3d-616161616161"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Mexicain / Mexicaine", null },
                    { new Guid("3a1b4c5d-0062-4f6e-8c3d-626262626262"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Mozambicain / Mozambicaine", null },
                    { new Guid("3a1b4c5d-0063-4f6e-8c3d-636363636363"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Namibien / Namibienne", null },
                    { new Guid("3a1b4c5d-0064-4f6e-8c3d-646464646464"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Néerlandais / Néerlandaise", null },
                    { new Guid("3a1b4c5d-0065-4f6e-8c3d-656565656565"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Néo-Zélandais / Néo-Zélandaise", null },
                    { new Guid("3a1b4c5d-0066-4f6e-8c3d-666666666667"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Nigérian / Nigériane", null },
                    { new Guid("3a1b4c5d-0067-4f6e-8c3d-676767676767"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Nigérien / Nigérienne", null },
                    { new Guid("3a1b4c5d-0068-4f6e-8c3d-686868686868"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Norvégien / Norvégienne", null },
                    { new Guid("3a1b4c5d-0069-4f6e-8c3d-696969696969"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Ougandais / Ougandaise", null },
                    { new Guid("3a1b4c5d-0070-4f6e-8c3d-707070707070"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Pakistanais / Pakistanaise", null },
                    { new Guid("3a1b4c5d-0071-4f6e-8c3d-717171717171"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Péruvien / Péruvienne", null },
                    { new Guid("3a1b4c5d-0072-4f6e-8c3d-727272727272"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Philippin / Philippine", null },
                    { new Guid("3a1b4c5d-0073-4f6e-8c3d-737373737373"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Polonais / Polonaise", null },
                    { new Guid("3a1b4c5d-0074-4f6e-8c3d-747474747474"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Portugais / Portugaise", null },
                    { new Guid("3a1b4c5d-0075-4f6e-8c3d-757575757575"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Qatarien / Qatarienne", null },
                    { new Guid("3a1b4c5d-0076-4f6e-8c3d-767676767676"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Roumain / Roumaine", null },
                    { new Guid("3a1b4c5d-0077-4f6e-8c3d-777777777778"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Russe / Russe", null },
                    { new Guid("3a1b4c5d-0078-4f6e-8c3d-787878787878"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Rwandais / Rwandaise", null },
                    { new Guid("3a1b4c5d-0079-4f6e-8c3d-797979797979"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Saoudien / Saoudienne", null },
                    { new Guid("3a1b4c5d-0080-4f6e-8c3d-808080808080"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Sénégalais / Sénégalaise", null },
                    { new Guid("3a1b4c5d-0081-4f6e-8c3d-818181818181"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Serbe / Serbe", null },
                    { new Guid("3a1b4c5d-0082-4f6e-8c3d-828282828282"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Somalien / Somalienne", null },
                    { new Guid("3a1b4c5d-0083-4f6e-8c3d-838383838383"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Soudanais / Soudanaise", null },
                    { new Guid("3a1b4c5d-0084-4f6e-8c3d-848484848484"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Sud-Africain / Sud-Africaine", null },
                    { new Guid("3a1b4c5d-0085-4f6e-8c3d-858585858585"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Suédois / Suédoise", null },
                    { new Guid("3a1b4c5d-0086-4f6e-8c3d-868686868686"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Suisse / Suisse", null },
                    { new Guid("3a1b4c5d-0087-4f6e-8c3d-878787878787"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Syrien / Syrienne", null },
                    { new Guid("3a1b4c5d-0088-4f6e-8c3d-888888888889"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Tchadien / Tchadienne", null },
                    { new Guid("3a1b4c5d-0089-4f6e-8c3d-898989898989"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Tanzanien / Tanzanienne", null },
                    { new Guid("3a1b4c5d-0090-4f6e-8c3d-909090909090"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Thaïlandais / Thaïlandaise", null },
                    { new Guid("3a1b4c5d-0091-4f6e-8c3d-919191919191"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Togolais / Togolaise", null },
                    { new Guid("3a1b4c5d-0092-4f6e-8c3d-929292929292"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Tunisien / Tunisienne", null },
                    { new Guid("3a1b4c5d-0093-4f6e-8c3d-939393939393"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Turc / Turque", null },
                    { new Guid("3a1b4c5d-0094-4f6e-8c3d-949494949494"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Ukrainien / Ukrainienne", null },
                    { new Guid("3a1b4c5d-0095-4f6e-8c3d-959595959595"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Vénézuélien / Vénézuélienne", null },
                    { new Guid("3a1b4c5d-0096-4f6e-8c3d-969696969696"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Vietnamien / Vietnamienne", null },
                    { new Guid("3a1b4c5d-0097-4f6e-8c3d-979797979797"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Zambien / Zambienne", null },
                    { new Guid("3a1b4c5d-0098-4f6e-8c3d-989898989898"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Zimbabwéen / Zimbabwéenne", null }
                });

            migrationBuilder.InsertData(
                table: "ProjectStatuses",
                columns: new[] { "ProjectStatusId", "CreatedAt", "ProjectStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Approved", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Under review", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Rejected", null },
                    { new Guid("86bf26ac-428a-4c37-8266-1b65c59ab151"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Submitted", null }
                });

            migrationBuilder.InsertData(
                table: "Provinces",
                columns: new[] { "ProvinceId", "CreatedAt", "ProvinceName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-0001-4f5e-8a1b-111111111111"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Bas-Uele", null },
                    { new Guid("a1b2c3d4-0002-4f5e-8a1b-222222222222"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Équateur", null },
                    { new Guid("a1b2c3d4-0003-4f5e-8a1b-333333333333"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Haut-Katanga", null },
                    { new Guid("a1b2c3d4-0004-4f5e-8a1b-444444444444"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Haut-Lomami", null },
                    { new Guid("a1b2c3d4-0005-4f5e-8a1b-555555555555"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Haut-Uele", null },
                    { new Guid("a1b2c3d4-0006-4f5e-8a1b-666666666666"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Ituri", null },
                    { new Guid("a1b2c3d4-0007-4f5e-8a1b-777777777777"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Kasaï", null },
                    { new Guid("a1b2c3d4-0008-4f5e-8a1b-888888888888"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Kasaï-Central", null },
                    { new Guid("a1b2c3d4-0009-4f5e-8a1b-999999999999"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Kasaï-Oriental", null },
                    { new Guid("a1b2c3d4-0010-4f5e-8a1b-101010101010"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Kinshasa", null },
                    { new Guid("a1b2c3d4-0011-4f5e-8a1b-111111111110"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Kongo-Central", null },
                    { new Guid("a1b2c3d4-0012-4f5e-8a1b-121212121212"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Kwango", null },
                    { new Guid("a1b2c3d4-0013-4f5e-8a1b-131313131313"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Kwilu", null },
                    { new Guid("a1b2c3d4-0014-4f5e-8a1b-141414141414"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Lomami", null },
                    { new Guid("a1b2c3d4-0015-4f5e-8a1b-151515151515"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Lualaba", null },
                    { new Guid("a1b2c3d4-0016-4f5e-8a1b-161616161616"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Mai-Ndombe", null },
                    { new Guid("a1b2c3d4-0017-4f5e-8a1b-171717171717"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Maniema", null },
                    { new Guid("a1b2c3d4-0018-4f5e-8a1b-181818181818"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Mongala", null },
                    { new Guid("a1b2c3d4-0019-4f5e-8a1b-191919191919"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Nord-Kivu", null },
                    { new Guid("a1b2c3d4-0020-4f5e-8a1b-202020202020"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Nord-Ubangi", null },
                    { new Guid("a1b2c3d4-0021-4f5e-8a1b-212121212121"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Sankuru", null },
                    { new Guid("a1b2c3d4-0022-4f5e-8a1b-222222222222"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Sud-Kivu", null },
                    { new Guid("a1b2c3d4-0023-4f5e-8a1b-232323232323"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Sud-Ubangi", null },
                    { new Guid("a1b2c3d4-0024-4f5e-8a1b-242424242424"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Tanganyika", null },
                    { new Guid("a1b2c3d4-0025-4f5e-8a1b-252525252525"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Tshopo", null },
                    { new Guid("a1b2c3d4-0026-4f5e-8a1b-262626262626"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Tshuapa", null }
                });

            migrationBuilder.InsertData(
                table: "TrainingModes",
                columns: new[] { "TrainingModeId", "CreatedAt", "TrainingModeName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "In-person", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Online", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Hybrid", null }
                });

            migrationBuilder.InsertData(
                table: "TrainingStatuses",
                columns: new[] { "TrainingStatusId", "CreatedAt", "TrainingStatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Completed", null },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "In Progress", null },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), "Initiated", null }
                });

            migrationBuilder.InsertData(
                table: "WorkshopModes",
                columns: new[] { "WorkshopModeId", "CreatedAt", "UpdatedAt", "WorkshopModeName" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null, "In-person" },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null, "Online" },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null, "Hybrid" }
                });

            migrationBuilder.InsertData(
                table: "WorkshopStatuses",
                columns: new[] { "WorkshopStatusId", "CreatedAt", "UpdatedAt", "WorkshopStatusName" },
                values: new object[,]
                {
                    { new Guid("6fc93195-aa23-4e12-9dde-6a532008332d"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null, "Completed" },
                    { new Guid("7f8c1de3-396d-4774-a408-342ac008bb04"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null, "In Progress" },
                    { new Guid("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), null, "Initiated" }
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "CityId", "CityName", "CreatedAt", "ProvinceId", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("b1b2c3d4-0001-4f5e-8a1b-111111111111"), "Buta", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0001-4f5e-8a1b-111111111111"), null },
                    { new Guid("b1b2c3d4-0002-4f5e-8a1b-111111111112"), "Aketi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0001-4f5e-8a1b-111111111111"), null },
                    { new Guid("b1b2c3d4-0003-4f5e-8a1b-222222222223"), "Mbandaka", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0002-4f5e-8a1b-222222222222"), null },
                    { new Guid("b1b2c3d4-0004-4f5e-8a1b-222222222224"), "Gemena", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0002-4f5e-8a1b-222222222222"), null },
                    { new Guid("b1b2c3d4-0005-4f5e-8a1b-222222222225"), "Bosobolo", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0002-4f5e-8a1b-222222222222"), null },
                    { new Guid("b1b2c3d4-0006-4f5e-8a1b-333333333335"), "Lubumbashi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0003-4f5e-8a1b-333333333333"), null },
                    { new Guid("b1b2c3d4-0007-4f5e-8a1b-333333333336"), "Likasi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0003-4f5e-8a1b-333333333333"), null },
                    { new Guid("b1b2c3d4-0008-4f5e-8a1b-333333333337"), "Kolwezi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0003-4f5e-8a1b-333333333333"), null },
                    { new Guid("b1b2c3d4-0009-4f5e-8a1b-333333333338"), "Kasumbalesa", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0003-4f5e-8a1b-333333333333"), null },
                    { new Guid("b1b2c3d4-0010-4f5e-8a1b-444444444447"), "Kamina", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0004-4f5e-8a1b-444444444444"), null },
                    { new Guid("b1b2c3d4-0011-4f5e-8a1b-444444444448"), "Malemba-Nkulu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0004-4f5e-8a1b-444444444444"), null },
                    { new Guid("b1b2c3d4-0012-4f5e-8a1b-555555555559"), "Isiro", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0005-4f5e-8a1b-555555555555"), null },
                    { new Guid("b1b2c3d4-0013-4f5e-8a1b-555555555560"), "Wamba", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0005-4f5e-8a1b-555555555555"), null },
                    { new Guid("b1b2c3d4-0014-4f5e-8a1b-666666666667"), "Bunia", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0006-4f5e-8a1b-666666666666"), null },
                    { new Guid("b1b2c3d4-0015-4f5e-8a1b-666666666668"), "Aru", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0006-4f5e-8a1b-666666666666"), null },
                    { new Guid("b1b2c3d4-0016-4f5e-8a1b-666666666669"), "Mahagi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0006-4f5e-8a1b-666666666666"), null },
                    { new Guid("b1b2c3d4-0017-4f5e-8a1b-777777777718"), "Tshikapa", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0007-4f5e-8a1b-777777777777"), null },
                    { new Guid("b1b2c3d4-0018-4f5e-8a1b-777777777719"), "Ilebo", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0007-4f5e-8a1b-777777777777"), null },
                    { new Guid("b1b2c3d4-0019-4f5e-8a1b-888888888819"), "Kananga", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0008-4f5e-8a1b-888888888888"), null },
                    { new Guid("b1b2c3d4-0020-4f5e-8a1b-888888888820"), "Luebo", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0008-4f5e-8a1b-888888888888"), null },
                    { new Guid("b1b2c3d4-0021-4f5e-8a1b-999999999920"), "Mbuji-Mayi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0009-4f5e-8a1b-999999999999"), null },
                    { new Guid("b1b2c3d4-0022-4f5e-8a1b-999999999921"), "Mwene-Ditu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0009-4f5e-8a1b-999999999999"), null },
                    { new Guid("b1b2c3d4-0023-4f5e-8a1b-101010101011"), "Kinshasa", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0010-4f5e-8a1b-101010101010"), null },
                    { new Guid("b1b2c3d4-0024-4f5e-8a1b-111111111112"), "Matadi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0011-4f5e-8a1b-111111111110"), null },
                    { new Guid("b1b2c3d4-0025-4f5e-8a1b-111111111113"), "Boma", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0011-4f5e-8a1b-111111111110"), null },
                    { new Guid("b1b2c3d4-0026-4f5e-8a1b-111111111114"), "Moanda", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0011-4f5e-8a1b-111111111110"), null },
                    { new Guid("b1b2c3d4-0027-4f5e-8a1b-121212121213"), "Kenge", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0012-4f5e-8a1b-121212121212"), null },
                    { new Guid("b1b2c3d4-0028-4f5e-8a1b-121212121214"), "Popokabaka", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0012-4f5e-8a1b-121212121212"), null },
                    { new Guid("b1b2c3d4-0029-4f5e-8a1b-131313131314"), "Bandundu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0013-4f5e-8a1b-131313131313"), null },
                    { new Guid("b1b2c3d4-0030-4f5e-8a1b-131313131315"), "Kikwit", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0013-4f5e-8a1b-131313131313"), null },
                    { new Guid("b1b2c3d4-0031-4f5e-8a1b-131313131316"), "Idiofa", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0013-4f5e-8a1b-131313131313"), null },
                    { new Guid("b1b2c3d4-0032-4f5e-8a1b-141414141415"), "Kabinda", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0014-4f5e-8a1b-141414141414"), null },
                    { new Guid("b1b2c3d4-0033-4f5e-8a1b-141414141416"), "Kamiji", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0014-4f5e-8a1b-141414141414"), null },
                    { new Guid("b1b2c3d4-0034-4f5e-8a1b-151515151517"), "Kolwezi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0015-4f5e-8a1b-151515151515"), null },
                    { new Guid("b1b2c3d4-0035-4f5e-8a1b-151515151518"), "Likasi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0015-4f5e-8a1b-151515151515"), null },
                    { new Guid("b1b2c3d4-0036-4f5e-8a1b-161616161617"), "Inongo", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0016-4f5e-8a1b-161616161616"), null },
                    { new Guid("b1b2c3d4-0037-4f5e-8a1b-161616161618"), "Kutu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0016-4f5e-8a1b-161616161616"), null },
                    { new Guid("b1b2c3d4-0038-4f5e-8a1b-171717171719"), "Kindu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0017-4f5e-8a1b-171717171717"), null },
                    { new Guid("b1b2c3d4-0039-4f5e-8a1b-171717171720"), "Pangi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0017-4f5e-8a1b-171717171717"), null },
                    { new Guid("b1b2c3d4-0040-4f5e-8a1b-181818181821"), "Lisala", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0018-4f5e-8a1b-181818181818"), null },
                    { new Guid("b1b2c3d4-0041-4f5e-8a1b-181818181822"), "Bumba", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0018-4f5e-8a1b-181818181818"), null },
                    { new Guid("b1b2c3d4-0042-4f5e-8a1b-191919191923"), "Goma", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0019-4f5e-8a1b-191919191919"), null },
                    { new Guid("b1b2c3d4-0043-4f5e-8a1b-191919191924"), "Beni", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0019-4f5e-8a1b-191919191919"), null },
                    { new Guid("b1b2c3d4-0044-4f5e-8a1b-191919191925"), "Butembo", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0019-4f5e-8a1b-191919191919"), null },
                    { new Guid("b1b2c3d4-0045-4f5e-8a1b-191919191926"), "Masisi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0019-4f5e-8a1b-191919191919"), null },
                    { new Guid("b1b2c3d4-0046-4f5e-8a1b-202020202021"), "Gbadolite", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0020-4f5e-8a1b-202020202020"), null },
                    { new Guid("b1b2c3d4-0047-4f5e-8a1b-202020202022"), "Bosobolo", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0020-4f5e-8a1b-202020202020"), null },
                    { new Guid("b1b2c3d4-0047-4f5e-8a1b-202020202027"), "Kalemie", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0024-4f5e-8a1b-242424242424"), null },
                    { new Guid("b1b2c3d4-0048-4f5e-8a1b-202020202028"), "Kongolo", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0024-4f5e-8a1b-242424242424"), null },
                    { new Guid("b1b2c3d4-0048-4f5e-8a1b-212121212123"), "Lusambo", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0021-4f5e-8a1b-212121212121"), null },
                    { new Guid("b1b2c3d4-0049-4f5e-8a1b-202020202029"), "Manono", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0024-4f5e-8a1b-242424242424"), null },
                    { new Guid("b1b2c3d4-0049-4f5e-8a1b-212121212124"), "Kole", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0021-4f5e-8a1b-212121212121"), null },
                    { new Guid("b1b2c3d4-0050-4f5e-8a1b-202020202030"), "Nyunzu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0024-4f5e-8a1b-242424242424"), null },
                    { new Guid("b1b2c3d4-0050-4f5e-8a1b-222222222225"), "Bukavu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0022-4f5e-8a1b-222222222222"), null },
                    { new Guid("b1b2c3d4-0051-4f5e-8a1b-222222222226"), "Uvira", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0022-4f5e-8a1b-222222222222"), null },
                    { new Guid("b1b2c3d4-0052-4f5e-8a1b-222222222227"), "Baraka", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0022-4f5e-8a1b-222222222222"), null },
                    { new Guid("b1b2c3d4-0053-4f5e-8a1b-222222222228"), "Fizi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0022-4f5e-8a1b-222222222222"), null },
                    { new Guid("b1b2c3d4-0054-4f5e-8a1b-232323232324"), "Gemena", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0023-4f5e-8a1b-232323232323"), null },
                    { new Guid("b1b2c3d4-0055-4f5e-8a1b-232323232325"), "Libenge", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0023-4f5e-8a1b-232323232323"), null },
                    { new Guid("b1b2c3d4-0056-4f5e-8a1b-232323232326"), "Zongo", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0023-4f5e-8a1b-232323232323"), null },
                    { new Guid("b1b2c3d4-0057-4f5e-8a1b-262626262627"), "Kisangani", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0025-4f5e-8a1b-252525252525"), null },
                    { new Guid("b1b2c3d4-0058-4f5e-8a1b-262626262628"), "Ubundu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0025-4f5e-8a1b-252525252525"), null },
                    { new Guid("b1b2c3d4-0059-4f5e-8a1b-262626262629"), "Isangi", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0025-4f5e-8a1b-252525252525"), null },
                    { new Guid("b1b2c3d4-0060-4f5e-8a1b-262626262630"), "Banalia", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0025-4f5e-8a1b-252525252525"), null },
                    { new Guid("b1b2c3d4-0061-4f5e-8a1b-262626262631"), "Boende", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0026-4f5e-8a1b-262626262626"), null },
                    { new Guid("b1b2c3d4-0062-4f5e-8a1b-262626262632"), "Bokungu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0026-4f5e-8a1b-262626262626"), null },
                    { new Guid("b1b2c3d4-0063-4f5e-8a1b-262626262633"), "Djolu", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0026-4f5e-8a1b-262626262626"), null },
                    { new Guid("b1b2c3d4-0064-4f5e-8a1b-262626262634"), "Ikela", new DateTime(2026, 4, 16, 9, 30, 0, 0, DateTimeKind.Utc), new Guid("a1b2c3d4-0026-4f5e-8a1b-262626262626"), null }
                });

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
                name: "IX_Companies_SectorId",
                table: "Companies",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyLocation_CompanyId",
                table: "CompanyLocation",
                column: "CompanyId",
                unique: true);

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
                name: "IX_EntrepreneurEntrepreneurStatuses_EntrepreneurId_EntrepreneurStatusId",
                table: "EntrepreneurEntrepreneurStatuses",
                columns: new[] { "EntrepreneurId", "EntrepreneurStatusId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurEntrepreneurStatuses_EntrepreneurStatusId",
                table: "EntrepreneurEntrepreneurStatuses",
                column: "EntrepreneurStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_EntrepreneurLocations_EntrepreneurId",
                table: "EntrepreneurLocations",
                column: "EntrepreneurId",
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
                name: "IX_Entrepreneurs_PsiId",
                table: "Entrepreneurs",
                column: "PsiId");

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
                name: "IX_FundingProposalProjectStatuses_ProjectStatusId_FundingProposalId",
                table: "FundingProposalProjectStatuses",
                columns: new[] { "ProjectStatusId", "FundingProposalId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FundingProposals_EntrepreneurId",
                table: "FundingProposals",
                column: "EntrepreneurId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoginHistories_PsiId",
                table: "LoginHistories",
                column: "PsiId");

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
                name: "IX_Psis_Email",
                table: "Psis",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainerTrainingSessions_TrainerId_TrainingSessionId",
                table: "TrainerTrainingSessions",
                columns: new[] { "TrainerId", "TrainingSessionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainerTrainingSessions_TrainingSessionId",
                table: "TrainerTrainingSessions",
                column: "TrainingSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerWorkshopSessions_TrainerId_WorkshopSessionId",
                table: "TrainerWorkshopSessions",
                columns: new[] { "TrainerId", "WorkshopSessionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainerWorkshopSessions_WorkshopSessionId",
                table: "TrainerWorkshopSessions",
                column: "WorkshopSessionId");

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
                name: "IX_TrainingSessionAttendances_EntrepreneurId_TrainingSessionId",
                table: "TrainingSessionAttendances",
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
                name: "BlacklistedTokens");

            migrationBuilder.DropTable(
                name: "CompanyLocation");

            migrationBuilder.DropTable(
                name: "EntrepreneurEntrepreneurStatuses");

            migrationBuilder.DropTable(
                name: "EntrepreneurLocations");

            migrationBuilder.DropTable(
                name: "FundingProposalProjectStatuses");

            migrationBuilder.DropTable(
                name: "IpLoginAttempts");

            migrationBuilder.DropTable(
                name: "LoginHistories");

            migrationBuilder.DropTable(
                name: "TrainerTrainingSessions");

            migrationBuilder.DropTable(
                name: "TrainerWorkshopSessions");

            migrationBuilder.DropTable(
                name: "TrainingSessionAttendances");

            migrationBuilder.DropTable(
                name: "WorkshopSessionAttendances");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "EntrepreneurStatuses");

            migrationBuilder.DropTable(
                name: "FundingProposals");

            migrationBuilder.DropTable(
                name: "ProjectStatuses");

            migrationBuilder.DropTable(
                name: "Trainers");

            migrationBuilder.DropTable(
                name: "EntrepreneurTrainingSessions");

            migrationBuilder.DropTable(
                name: "EntrepreneurWorkshopSessions");

            migrationBuilder.DropTable(
                name: "BusinessSectors");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "CompanyTypes");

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
                name: "MaritalStatuses");

            migrationBuilder.DropTable(
                name: "Nationalities");

            migrationBuilder.DropTable(
                name: "Provinces");

            migrationBuilder.DropTable(
                name: "Psis");

            migrationBuilder.DropTable(
                name: "Spouses");

            migrationBuilder.DropTable(
                name: "Workshops");

            migrationBuilder.DropTable(
                name: "TrainingStatuses");

            migrationBuilder.DropTable(
                name: "WorkshopStatuses");
        }
    }
}
