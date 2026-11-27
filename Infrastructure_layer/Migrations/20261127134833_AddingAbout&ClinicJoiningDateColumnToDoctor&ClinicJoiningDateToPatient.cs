using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure_layer.Migrations
{
    /// <inheritdoc />
    public partial class AddingAboutClinicJoiningDateColumnToDoctorClinicJoiningDateToPatient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "ClinicJoiningDate",
                table: "Patient",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<string>(
                name: "About",
                table: "Doctor",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "ClinicJoiningDate",
                table: "Doctor",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClinicJoiningDate",
                table: "Patient");

            migrationBuilder.DropColumn(
                name: "About",
                table: "Doctor");

            migrationBuilder.DropColumn(
                name: "ClinicJoiningDate",
                table: "Doctor");
        }
    }
}
