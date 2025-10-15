using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataEntity.Migrations
{
    /// <inheritdoc />
    public partial class _002_Sklad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Datum",
                table: "Materialy",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Komentar",
                table: "Materialy",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "MernaJednotkaId",
                table: "Materialy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MnozDoPal",
                table: "Materialy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MnozPoj",
                table: "Materialy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "MerneJednotky",
                columns: table => new
                {
                    MernaJednotkaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Popis = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MerneJednotky", x => x.MernaJednotkaId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Materialy_MernaJednotkaId",
                table: "Materialy",
                column: "MernaJednotkaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Materialy_MerneJednotky_MernaJednotkaId",
                table: "Materialy",
                column: "MernaJednotkaId",
                principalTable: "MerneJednotky",
                principalColumn: "MernaJednotkaId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Materialy_MerneJednotky_MernaJednotkaId",
                table: "Materialy");

            migrationBuilder.DropTable(
                name: "MerneJednotky");

            migrationBuilder.DropIndex(
                name: "IX_Materialy_MernaJednotkaId",
                table: "Materialy");

            migrationBuilder.DropColumn(
                name: "Datum",
                table: "Materialy");

            migrationBuilder.DropColumn(
                name: "Komentar",
                table: "Materialy");

            migrationBuilder.DropColumn(
                name: "MernaJednotkaId",
                table: "Materialy");

            migrationBuilder.DropColumn(
                name: "MnozDoPal",
                table: "Materialy");

            migrationBuilder.DropColumn(
                name: "MnozPoj",
                table: "Materialy");
        }
    }
}
