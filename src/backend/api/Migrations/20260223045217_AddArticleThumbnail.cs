using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CyberPortal.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleThumbnail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"Articles\" ADD COLUMN IF NOT EXISTS \"ThumbnailUrl\" character varying(2048);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"Articles\" DROP COLUMN IF EXISTS \"ThumbnailUrl\";");
        }
    }
}
