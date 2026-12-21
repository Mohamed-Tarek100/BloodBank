using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BloodBank.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class adddonorhealth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DonorProfileHealths",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DonorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HasDonatedBefore = table.Column<bool>(type: "bit", nullable: false),
                    PreviousDonationCount = table.Column<int>(type: "int", nullable: true),
                    HasAnemia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TakesMedicationRegularly = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HasChronicDisease = table.Column<bool>(type: "bit", nullable: false),
                    ChronicDiseaseDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WasPreventedFromDonating = table.Column<bool>(type: "bit", nullable: false),
                    PreventionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasAllergy = table.Column<bool>(type: "bit", nullable: false),
                    AllergyDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HadRecentSurgery = table.Column<bool>(type: "bit", nullable: false),
                    SurgeryDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PregnancyStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonorProfileHealths", x => x.Id)
                        .Annotation("SqlServer:Clustered", false);
                    table.ForeignKey(
                        name: "FK_DonorProfileHealths_Donors_DonorId",
                        column: x => x.DonorId,
                        principalTable: "Donors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DonorProfileHealths_DonorId",
                table: "DonorProfileHealths",
                column: "DonorId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DonorProfileHealths");
        }
    }
}
