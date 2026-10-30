using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Route_Assignment_15.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEntitiesConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizerProfile_EventOrganizers_OrganizerId",
                table: "OrganizerProfile");

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizerProfile_EventOrganizers_OrganizerId",
                table: "OrganizerProfile",
                column: "OrganizerId",
                principalTable: "EventOrganizers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizerProfile_EventOrganizers_OrganizerId",
                table: "OrganizerProfile");

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizerProfile_EventOrganizers_OrganizerId",
                table: "OrganizerProfile",
                column: "OrganizerId",
                principalTable: "EventOrganizers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
