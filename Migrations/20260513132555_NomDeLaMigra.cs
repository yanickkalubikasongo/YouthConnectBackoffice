using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquityYouthApp.Migrations
{
    /// <inheritdoc />
    public partial class NomDeLaMigra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entrepreneurs_Psis_PsiId",
                table: "Entrepreneurs");

            migrationBuilder.AlterColumn<int>(
                name: "PsiId",
                table: "Entrepreneurs",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Entrepreneurs_Psis_PsiId",
                table: "Entrepreneurs",
                column: "PsiId",
                principalTable: "Psis",
                principalColumn: "PsiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entrepreneurs_Psis_PsiId",
                table: "Entrepreneurs");

            migrationBuilder.AlterColumn<int>(
                name: "PsiId",
                table: "Entrepreneurs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Entrepreneurs_Psis_PsiId",
                table: "Entrepreneurs",
                column: "PsiId",
                principalTable: "Psis",
                principalColumn: "PsiId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
