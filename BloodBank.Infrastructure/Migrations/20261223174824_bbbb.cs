using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BloodBank.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class bbbb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BloodRequest_AspNetUsers_PatientUserId",
                table: "BloodRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_BloodRequest_Hospitals_HospitalId",
                table: "BloodRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_DonorInvitation_BloodRequest_RequestId",
                table: "DonorInvitation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BloodRequest",
                table: "BloodRequest");

            migrationBuilder.RenameTable(
                name: "BloodRequest",
                newName: "BloodRequests");

            migrationBuilder.RenameIndex(
                name: "IX_BloodRequest_Status_NeededByUtc",
                table: "BloodRequests",
                newName: "IX_BloodRequests_Status_NeededByUtc");

            migrationBuilder.RenameIndex(
                name: "IX_BloodRequest_PatientUserId",
                table: "BloodRequests",
                newName: "IX_BloodRequests_PatientUserId");

            migrationBuilder.RenameIndex(
                name: "IX_BloodRequest_HospitalId_Status_Urgency_CreatedAtUtc",
                table: "BloodRequests",
                newName: "IX_BloodRequests_HospitalId_Status_Urgency_CreatedAtUtc");

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "BloodRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BloodRequests",
                table: "BloodRequests",
                column: "Id")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.AddForeignKey(
                name: "FK_BloodRequests_AspNetUsers_PatientUserId",
                table: "BloodRequests",
                column: "PatientUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BloodRequests_Hospitals_HospitalId",
                table: "BloodRequests",
                column: "HospitalId",
                principalTable: "Hospitals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DonorInvitation_BloodRequests_RequestId",
                table: "DonorInvitation",
                column: "RequestId",
                principalTable: "BloodRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BloodRequests_AspNetUsers_PatientUserId",
                table: "BloodRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_BloodRequests_Hospitals_HospitalId",
                table: "BloodRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_DonorInvitation_BloodRequests_RequestId",
                table: "DonorInvitation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BloodRequests",
                table: "BloodRequests");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "BloodRequests");

            migrationBuilder.RenameTable(
                name: "BloodRequests",
                newName: "BloodRequest");

            migrationBuilder.RenameIndex(
                name: "IX_BloodRequests_Status_NeededByUtc",
                table: "BloodRequest",
                newName: "IX_BloodRequest_Status_NeededByUtc");

            migrationBuilder.RenameIndex(
                name: "IX_BloodRequests_PatientUserId",
                table: "BloodRequest",
                newName: "IX_BloodRequest_PatientUserId");

            migrationBuilder.RenameIndex(
                name: "IX_BloodRequests_HospitalId_Status_Urgency_CreatedAtUtc",
                table: "BloodRequest",
                newName: "IX_BloodRequest_HospitalId_Status_Urgency_CreatedAtUtc");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BloodRequest",
                table: "BloodRequest",
                column: "Id")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.AddForeignKey(
                name: "FK_BloodRequest_AspNetUsers_PatientUserId",
                table: "BloodRequest",
                column: "PatientUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BloodRequest_Hospitals_HospitalId",
                table: "BloodRequest",
                column: "HospitalId",
                principalTable: "Hospitals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DonorInvitation_BloodRequest_RequestId",
                table: "DonorInvitation",
                column: "RequestId",
                principalTable: "BloodRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
