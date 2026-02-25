using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CyberPortal.Automation.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleAiEnrichmentAndBudgetLedger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"Articles\" ADD COLUMN IF NOT EXISTS \"AiEntitiesJson\" text;");
            migrationBuilder.Sql("ALTER TABLE \"Articles\" ADD COLUMN IF NOT EXISTS \"AiRecommendation\" text;");
            migrationBuilder.Sql("ALTER TABLE \"Articles\" ADD COLUMN IF NOT EXISTS \"AiSummary\" text;");

            migrationBuilder.CreateTable(
                name: "AiDailyUsages",
                columns: table => new
                {
                    UsageDateUtc = table.Column<DateOnly>(type: "date", nullable: false),
                    SpentUsd = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    ReservedUsd = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiDailyUsages", x => x.UsageDateUtc);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiDailyUsages");

            migrationBuilder.Sql("ALTER TABLE \"Articles\" DROP COLUMN IF EXISTS \"AiEntitiesJson\";");
            migrationBuilder.Sql("ALTER TABLE \"Articles\" DROP COLUMN IF EXISTS \"AiRecommendation\";");
            migrationBuilder.Sql("ALTER TABLE \"Articles\" DROP COLUMN IF EXISTS \"AiSummary\";");
        }
    }
}
