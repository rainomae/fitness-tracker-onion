using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.DAL.EF.Migrations
{
    /// <inheritdoc />
    public partial class AddCoachTraineeIsAccepted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAccepted",
                table: "CoachTraineeRelations",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            // Set all existing relations as accepted
            migrationBuilder.Sql(
                "UPDATE \"CoachTraineeRelations\" SET \"IsAccepted\" = true WHERE \"EndTime\" IS NULL AND \"DeleteTime\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAccepted",
                table: "CoachTraineeRelations");
        }
    }
}
