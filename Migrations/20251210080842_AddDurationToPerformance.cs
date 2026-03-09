using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lavrova_LR2.Migrations
{
    /// <inheritdoc />
    public partial class AddDurationToPerformance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DurationMinutes",
                table: "Performances",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationMinutes",
                table: "Performances");
        }
    }
}
