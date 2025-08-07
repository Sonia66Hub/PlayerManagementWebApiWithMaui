using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlayerManagement.Migrations
{
    /// <inheritdoc />
    public partial class one : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Duration",
                table: "TrainerSkills",
                newName: "Experience");

            migrationBuilder.RenameColumn(
                name: "IsFresher",
                table: "Trainers",
                newName: "IsExperienced");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Trainers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Trainers");

            migrationBuilder.RenameColumn(
                name: "Experience",
                table: "TrainerSkills",
                newName: "Duration");

            migrationBuilder.RenameColumn(
                name: "IsExperienced",
                table: "Trainers",
                newName: "IsFresher");
        }
    }
}
