using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure_layer.Migrations
{
    /// <inheritdoc />
    public partial class AddingIsDeletedToAllTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Reservation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Patient",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "DoctorWorkingHours",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Doctor",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ClinicWorkingHours",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ClinicUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ClinicReservations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ClinicPatients",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ClinicDoctor",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Clinic",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Reservation");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Patient");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "DoctorWorkingHours");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Doctor");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ClinicWorkingHours");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ClinicUsers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ClinicReservations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ClinicPatients");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ClinicDoctor");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Clinic");
        }
    }
}
