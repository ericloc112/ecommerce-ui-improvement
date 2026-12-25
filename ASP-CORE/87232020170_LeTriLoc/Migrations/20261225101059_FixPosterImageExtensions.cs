using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _87232020170_LeTriLoc.Migrations
{
    /// <inheritdoc />
    public partial class FixPosterImageExtensions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [Movies] " +
                "SET [PicturePath] = LEFT([PicturePath], LEN([PicturePath]) - 3) + N'jpg' " +
                "WHERE [PicturePath] IN (" +
                "N'/images/poster-hai-trinh.svg', " +
                "N'/images/poster-dao-trong-suong.svg', " +
                "N'/images/poster-tin-hieu-sao-bang.svg', " +
                "N'/images/poster-thanh-pho-ngay-mai.svg', " +
                "N'/images/poster-mua-ha.svg');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [Movies] " +
                "SET [PicturePath] = LEFT([PicturePath], LEN([PicturePath]) - 3) + N'svg' " +
                "WHERE [PicturePath] IN (" +
                "N'/images/poster-hai-trinh.jpg', " +
                "N'/images/poster-dao-trong-suong.jpg', " +
                "N'/images/poster-tin-hieu-sao-bang.jpg', " +
                "N'/images/poster-thanh-pho-ngay-mai.jpg', " +
                "N'/images/poster-mua-ha.jpg');");
        }
    }
}
