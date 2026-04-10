using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquityYouthApp.Migrations
{
    /// <inheritdoc />
    public partial class CreateTrainingSessionAttend : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TrainingSessionId",
                table: "TrainingModules",
                newName: "TrainingModuleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TrainingModuleId",
                table: "TrainingModules",
                newName: "TrainingSessionId");
        }
    }
}
