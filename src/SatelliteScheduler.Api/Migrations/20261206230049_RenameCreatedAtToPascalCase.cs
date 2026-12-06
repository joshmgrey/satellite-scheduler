using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SatelliteScheduler.Api.Migrations
{
    /// <inheritdoc />
    public partial class RenameCreatedAtToPascalCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "createdAt",
                table: "Satellites",
                newName: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Satellites",
                newName: "createdAt");
        }
    }
}
