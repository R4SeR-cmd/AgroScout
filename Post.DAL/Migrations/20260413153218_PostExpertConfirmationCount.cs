using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Post.DAL.Migrations
{
    /// <inheritdoc />
    public partial class PostExpertConfirmationCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExpertConfirmationCount",
                table: "Posts",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpertConfirmationCount",
                table: "Posts");
        }
    }
}
