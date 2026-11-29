using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure_layer.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIsClosedFromClinicWorkingHours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsClosed",
                table: "ClinicWorkingHours");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsClosed",
                table: "ClinicWorkingHours",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
