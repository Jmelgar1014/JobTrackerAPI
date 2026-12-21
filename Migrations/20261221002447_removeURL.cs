using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobTrackerApi.Migrations
{
    /// <inheritdoc />
    public partial class removeURL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobLnk",
                table: "Applications");

            migrationBuilder.AddColumn<string>(
                name: "JobLink",
                table: "Applications",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobLink",
                table: "Applications");

            migrationBuilder.AddColumn<string>(
                name: "JobLnk",
                table: "Applications",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
