using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CyberPortal.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCveMetadataFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Cves" ADD COLUMN IF NOT EXISTS "CveProgram" character varying(256);
                ALTER TABLE "Cves" ADD COLUMN IF NOT EXISTS "ProductStatusJson" text NOT NULL DEFAULT '[]';
                ALTER TABLE "Cves" ADD COLUMN IF NOT EXISTS "ReferencesJson" text NOT NULL DEFAULT '[]';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Cves" DROP COLUMN IF EXISTS "CveProgram";
                ALTER TABLE "Cves" DROP COLUMN IF EXISTS "ProductStatusJson";
                ALTER TABLE "Cves" DROP COLUMN IF EXISTS "ReferencesJson";
                """);
        }
    }
}
