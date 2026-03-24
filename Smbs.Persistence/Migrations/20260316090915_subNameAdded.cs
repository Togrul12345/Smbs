using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smbs.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class subNameAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Users",
                newName: "UserUserName");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "Users",
                newName: "UserPasswordHash");

            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Users",
                newName: "UserLastName");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "Users",
                newName: "UserFirstName");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Users",
                newName: "UserEmail");

            migrationBuilder.RenameColumn(
                name: "WorkOpportunity",
                table: "Trainings",
                newName: "TrainingWorkOpportunity");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Trainings",
                newName: "TrainingType");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Trainings",
                newName: "TrainingTitle");

            migrationBuilder.RenameColumn(
                name: "Schedule",
                table: "Trainings",
                newName: "TrainingSchedule");

            migrationBuilder.RenameColumn(
                name: "Language",
                table: "Trainings",
                newName: "TrainingLanguage");

            migrationBuilder.RenameColumn(
                name: "GroupSize",
                table: "Trainings",
                newName: "TrainingGroupSize");

            migrationBuilder.RenameColumn(
                name: "Duration",
                table: "Trainings",
                newName: "TrainingDuration");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Trainings",
                newName: "TrainingDescription");

            migrationBuilder.RenameColumn(
                name: "CoveredTopics",
                table: "Trainings",
                newName: "TrainingCoveredTopics");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Trainings",
                newName: "TrainingAddress");

            migrationBuilder.RenameColumn(
                name: "About",
                table: "Trainings",
                newName: "TrainingAbout");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "SocialMedias",
                newName: "SocialMediaName");

            migrationBuilder.RenameColumn(
                name: "Icon",
                table: "SocialMedias",
                newName: "SocialMediaIcon");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Services",
                newName: "ServiceTitle");

            migrationBuilder.RenameColumn(
                name: "Icon",
                table: "Services",
                newName: "ServiceIcon");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Services",
                newName: "ServiceDescription");

            migrationBuilder.RenameColumn(
                name: "Surname",
                table: "ProgramDownloadings",
                newName: "ProgramDownloadingSurname");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "ProgramDownloadings",
                newName: "ProgramDownloadingPhoneNumber");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ProgramDownloadings",
                newName: "ProgramDownloadingName");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "ProgramDownloadings",
                newName: "ProgramDownloadingEmail");

            migrationBuilder.RenameColumn(
                name: "BrochureTitle",
                table: "ProgramDownloadings",
                newName: "ProgramDownloadingBrochureTitle");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Policies",
                newName: "PolicyTitle");

            migrationBuilder.RenameColumn(
                name: "Icon",
                table: "Policies",
                newName: "PolicyIcon");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "Policies",
                newName: "PolicyContent");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "MissionAndVisions",
                newName: "MissionAndVisionTitle");

            migrationBuilder.RenameColumn(
                name: "Icon",
                table: "MissionAndVisions",
                newName: "MissionAndVisionIcon");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "MissionAndVisions",
                newName: "MissionAndVisionContent");

            migrationBuilder.RenameColumn(
                name: "Subject",
                table: "Messages",
                newName: "MessageSubject");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Messages",
                newName: "MessagePhoneNumber");

            migrationBuilder.RenameColumn(
                name: "NameAndSurname",
                table: "Messages",
                newName: "MessageNameAndSurname");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Messages",
                newName: "MessageEmail");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "Messages",
                newName: "MessageContent");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "LandingPages",
                newName: "LandingPageTitle");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "LandingPages",
                newName: "LandingPageDescription");

            migrationBuilder.RenameColumn(
                name: "Button",
                table: "LandingPages",
                newName: "LandingPageButton");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "HeroSections",
                newName: "HeroSectionTitle");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "HeroSections",
                newName: "HeroSectionDescription");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Contacts",
                newName: "ContactPhoneNumber");

            migrationBuilder.RenameColumn(
                name: "Location",
                table: "Contacts",
                newName: "ContactLocation");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Contacts",
                newName: "ContactEmail");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Blogs",
                newName: "BlogTitle");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Blogs",
                newName: "BlogDescription");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Applyments",
                newName: "ApplymentType");

            migrationBuilder.RenameColumn(
                name: "TrainingName",
                table: "Applyments",
                newName: "ApplymentTrainingName");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Applyments",
                newName: "ApplymentPhoneNumber");

            migrationBuilder.RenameColumn(
                name: "NameAndSurname",
                table: "Applyments",
                newName: "ApplymentNameAndSurname");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Applyments",
                newName: "ApplymentEmail");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Advices",
                newName: "AdviceTitle");

            migrationBuilder.RenameColumn(
                name: "Duration",
                table: "Advices",
                newName: "AdviceDuration");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Advices",
                newName: "AdviceDescription");

            migrationBuilder.RenameColumn(
                name: "Created",
                table: "Advices",
                newName: "AdviceCreated");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "Advices",
                newName: "AdviceContent");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "AboutUs",
                newName: "AboutUsTitle");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "AboutUs",
                newName: "AboutUsContent");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserUserName",
                table: "Users",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "UserPasswordHash",
                table: "Users",
                newName: "PasswordHash");

            migrationBuilder.RenameColumn(
                name: "UserLastName",
                table: "Users",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "UserFirstName",
                table: "Users",
                newName: "FirstName");

            migrationBuilder.RenameColumn(
                name: "UserEmail",
                table: "Users",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "TrainingWorkOpportunity",
                table: "Trainings",
                newName: "WorkOpportunity");

            migrationBuilder.RenameColumn(
                name: "TrainingType",
                table: "Trainings",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "TrainingTitle",
                table: "Trainings",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "TrainingSchedule",
                table: "Trainings",
                newName: "Schedule");

            migrationBuilder.RenameColumn(
                name: "TrainingLanguage",
                table: "Trainings",
                newName: "Language");

            migrationBuilder.RenameColumn(
                name: "TrainingGroupSize",
                table: "Trainings",
                newName: "GroupSize");

            migrationBuilder.RenameColumn(
                name: "TrainingDuration",
                table: "Trainings",
                newName: "Duration");

            migrationBuilder.RenameColumn(
                name: "TrainingDescription",
                table: "Trainings",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "TrainingCoveredTopics",
                table: "Trainings",
                newName: "CoveredTopics");

            migrationBuilder.RenameColumn(
                name: "TrainingAddress",
                table: "Trainings",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "TrainingAbout",
                table: "Trainings",
                newName: "About");

            migrationBuilder.RenameColumn(
                name: "SocialMediaName",
                table: "SocialMedias",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "SocialMediaIcon",
                table: "SocialMedias",
                newName: "Icon");

            migrationBuilder.RenameColumn(
                name: "ServiceTitle",
                table: "Services",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "ServiceIcon",
                table: "Services",
                newName: "Icon");

            migrationBuilder.RenameColumn(
                name: "ServiceDescription",
                table: "Services",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "ProgramDownloadingSurname",
                table: "ProgramDownloadings",
                newName: "Surname");

            migrationBuilder.RenameColumn(
                name: "ProgramDownloadingPhoneNumber",
                table: "ProgramDownloadings",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "ProgramDownloadingName",
                table: "ProgramDownloadings",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "ProgramDownloadingEmail",
                table: "ProgramDownloadings",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "ProgramDownloadingBrochureTitle",
                table: "ProgramDownloadings",
                newName: "BrochureTitle");

            migrationBuilder.RenameColumn(
                name: "PolicyTitle",
                table: "Policies",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "PolicyIcon",
                table: "Policies",
                newName: "Icon");

            migrationBuilder.RenameColumn(
                name: "PolicyContent",
                table: "Policies",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "MissionAndVisionTitle",
                table: "MissionAndVisions",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "MissionAndVisionIcon",
                table: "MissionAndVisions",
                newName: "Icon");

            migrationBuilder.RenameColumn(
                name: "MissionAndVisionContent",
                table: "MissionAndVisions",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "MessageSubject",
                table: "Messages",
                newName: "Subject");

            migrationBuilder.RenameColumn(
                name: "MessagePhoneNumber",
                table: "Messages",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "MessageNameAndSurname",
                table: "Messages",
                newName: "NameAndSurname");

            migrationBuilder.RenameColumn(
                name: "MessageEmail",
                table: "Messages",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "MessageContent",
                table: "Messages",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "LandingPageTitle",
                table: "LandingPages",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "LandingPageDescription",
                table: "LandingPages",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "LandingPageButton",
                table: "LandingPages",
                newName: "Button");

            migrationBuilder.RenameColumn(
                name: "HeroSectionTitle",
                table: "HeroSections",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "HeroSectionDescription",
                table: "HeroSections",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "ContactPhoneNumber",
                table: "Contacts",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "ContactLocation",
                table: "Contacts",
                newName: "Location");

            migrationBuilder.RenameColumn(
                name: "ContactEmail",
                table: "Contacts",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "BlogTitle",
                table: "Blogs",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "BlogDescription",
                table: "Blogs",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "ApplymentType",
                table: "Applyments",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "ApplymentTrainingName",
                table: "Applyments",
                newName: "TrainingName");

            migrationBuilder.RenameColumn(
                name: "ApplymentPhoneNumber",
                table: "Applyments",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "ApplymentNameAndSurname",
                table: "Applyments",
                newName: "NameAndSurname");

            migrationBuilder.RenameColumn(
                name: "ApplymentEmail",
                table: "Applyments",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "AdviceTitle",
                table: "Advices",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "AdviceDuration",
                table: "Advices",
                newName: "Duration");

            migrationBuilder.RenameColumn(
                name: "AdviceDescription",
                table: "Advices",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "AdviceCreated",
                table: "Advices",
                newName: "Created");

            migrationBuilder.RenameColumn(
                name: "AdviceContent",
                table: "Advices",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "AboutUsTitle",
                table: "AboutUs",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "AboutUsContent",
                table: "AboutUs",
                newName: "Content");
        }
    }
}
