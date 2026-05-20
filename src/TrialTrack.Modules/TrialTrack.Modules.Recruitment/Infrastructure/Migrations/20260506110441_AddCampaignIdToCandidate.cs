using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrialTrack.Modules.Recruitment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCampaignIdToCandidate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CampaignID",
                table: "Candidates",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_CampaignID",
                table: "Candidates",
                column: "CampaignID");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidates_Campaigns_CampaignID",
                table: "Candidates",
                column: "CampaignID",
                principalTable: "Campaigns",
                principalColumn: "CampaignID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Candidates_Campaigns_CampaignID",
                table: "Candidates");

            migrationBuilder.DropIndex(
                name: "IX_Candidates_CampaignID",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "CampaignID",
                table: "Candidates");
        }
    }
}
