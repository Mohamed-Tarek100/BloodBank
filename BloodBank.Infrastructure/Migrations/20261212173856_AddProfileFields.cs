using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BloodBank.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "BirthDate",
                table: "Patients",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChronicConditions",
                table: "Patients",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentMedication",
                table: "Patients",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyContact",
                table: "Patients",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Patients",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ProfileCompletedAt",
                table: "Patients",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Availability",
                table: "Donors",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "available");

            migrationBuilder.AddColumn<decimal>(
                name: "BaseDistanceKm",
                table: "Donors",
                type: "decimal(6,2)",
                nullable: true,
                defaultValue: 5m);

            migrationBuilder.AddColumn<DateOnly>(
                name: "BirthDate",
                table: "Donors",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChronicConditions",
                table: "Donors",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentMedication",
                table: "Donors",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyContact",
                table: "Donors",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EmergencyNotifications",
                table: "Donors",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Donors",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "LastDonationDate",
                table: "Donors",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxDistanceKm",
                table: "Donors",
                type: "int",
                nullable: false,
                defaultValue: 20);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ProfileCompletedAt",
                table: "Donors",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResponseRate",
                table: "Donors",
                type: "int",
                nullable: false,
                defaultValue: 50);

            migrationBuilder.AddColumn<decimal>(
                name: "WeightKg",
                table: "Donors",
                type: "decimal(5,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BirthDate",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "ChronicConditions",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "CurrentMedication",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "EmergencyContact",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "ProfileCompletedAt",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Availability",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "BaseDistanceKm",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "BirthDate",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "ChronicConditions",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "CurrentMedication",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "EmergencyContact",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "EmergencyNotifications",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "LastDonationDate",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "MaxDistanceKm",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "ProfileCompletedAt",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "ResponseRate",
                table: "Donors");

            migrationBuilder.DropColumn(
                name: "WeightKg",
                table: "Donors");
        }
    }
}
