using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _87232020170_LeTriLoc.Migrations
{
    public partial class ArchiveLegacyCatalog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Movies",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Genres",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.Sql("UPDATE [Movies] SET [IsActive] = 0;");
            migrationBuilder.Sql("UPDATE [Genres] SET [IsActive] = 0;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Genres");
        }
    }
}
