using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheCityGuidebook.Migrations
{
    /// <inheritdoc />
    public partial class AddTermSlug : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Terms",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Terms_Slug",
                table: "Terms",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Terms_Slug",
                table: "Terms");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Terms");
        }
    }
}
