using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SatelliteScheduler.Api.Migrations
{
    /// <inheritdoc />
    public partial class RenameSatelliteColumnsToPascalCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "noradId",
                table: "Satellites",
                newName: "NoradId");

            migrationBuilder.RenameIndex(
                name: "IX_Satellites_noradId",
                table: "Satellites",
                newName: "IX_Satellites_NoradId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NoradId",
                table: "Satellites",
                newName: "noradId");

            migrationBuilder.RenameIndex(
                name: "IX_Satellites_NoradId",
                table: "Satellites",
                newName: "IX_Satellites_noradId");
        }
    }
}
