using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smbs.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class IdAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Trainings",
                newName: "TrainingId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Students",
                newName: "StudentId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "SocialMedias",
                newName: "SocialMediaId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Services",
                newName: "ServiceId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ProgramDownloadings",
                newName: "ProgramDownloadingId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Policies",
                newName: "PolicyId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "MissionAndVisions",
                newName: "MissionAndVisionId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Messages",
                newName: "MessageId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "LandingPages",
                newName: "LandingPageId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Instructors",
                newName: "InstructorId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "HeroSections",
                newName: "HeroSectionId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Contacts",
                newName: "ContactId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Blogs",
                newName: "BlogId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Applyments",
                newName: "ApplymentId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Advices",
                newName: "AdviceId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "AboutUs",
                newName: "AboutUsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TrainingId",
                table: "Trainings",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "StudentId",
                table: "Students",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "SocialMediaId",
                table: "SocialMedias",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ServiceId",
                table: "Services",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ProgramDownloadingId",
                table: "ProgramDownloadings",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "PolicyId",
                table: "Policies",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "MissionAndVisionId",
                table: "MissionAndVisions",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "MessageId",
                table: "Messages",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "LandingPageId",
                table: "LandingPages",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "InstructorId",
                table: "Instructors",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "HeroSectionId",
                table: "HeroSections",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ContactId",
                table: "Contacts",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "BlogId",
                table: "Blogs",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ApplymentId",
                table: "Applyments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "AdviceId",
                table: "Advices",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "AboutUsId",
                table: "AboutUs",
                newName: "Id");
        }
    }
}
