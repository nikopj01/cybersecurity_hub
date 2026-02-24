using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CyberPortal.Api.Migrations
{
    /// <inheritdoc />
    public partial class Phase4CoreEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"Articles\" ADD COLUMN IF NOT EXISTS \"AiSummary\" text;");
            migrationBuilder.Sql("ALTER TABLE \"Articles\" ADD COLUMN IF NOT EXISTS \"AiRecommendation\" text;");
            migrationBuilder.Sql("ALTER TABLE \"Articles\" ADD COLUMN IF NOT EXISTS \"AiEntitiesJson\" text;");

            migrationBuilder.CreateTable(
                name: "BookmarkItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookmarkItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookmarkItems_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("ALTER TABLE \"Cves\" ADD COLUMN IF NOT EXISTS \"AiSummary\" text;");
            migrationBuilder.Sql("ALTER TABLE \"Cves\" ADD COLUMN IF NOT EXISTS \"AiRecommendation\" text;");
            migrationBuilder.Sql("ALTER TABLE \"Cves\" ADD COLUMN IF NOT EXISTS \"AiEntitiesJson\" text;");

            migrationBuilder.CreateTable(
                name: "TechStackItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Vendor = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Product = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Version = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechStackItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechStackItems_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlertInboxItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CveId = table.Column<Guid>(type: "uuid", nullable: false),
                    Message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Severity = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertInboxItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlertInboxItems_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlertInboxItems_Cves_CveId",
                        column: x => x.CveId,
                        principalTable: "Cves",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlertInboxItems_CveId",
                table: "AlertInboxItems",
                column: "CveId");

            migrationBuilder.CreateIndex(
                name: "IX_AlertInboxItems_UserId",
                table: "AlertInboxItems",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookmarkItems_UserId_ItemType_ItemId",
                table: "BookmarkItems",
                columns: new[] { "UserId", "ItemType", "ItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TechStackItems_UserId",
                table: "TechStackItems",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlertInboxItems");

            migrationBuilder.DropTable(
                name: "BookmarkItems");

            migrationBuilder.DropTable(
                name: "TechStackItems");

            migrationBuilder.Sql("ALTER TABLE \"Articles\" DROP COLUMN IF EXISTS \"AiSummary\";");
            migrationBuilder.Sql("ALTER TABLE \"Articles\" DROP COLUMN IF EXISTS \"AiRecommendation\";");
            migrationBuilder.Sql("ALTER TABLE \"Articles\" DROP COLUMN IF EXISTS \"AiEntitiesJson\";");
            migrationBuilder.Sql("ALTER TABLE \"Cves\" DROP COLUMN IF EXISTS \"AiSummary\";");
            migrationBuilder.Sql("ALTER TABLE \"Cves\" DROP COLUMN IF EXISTS \"AiRecommendation\";");
            migrationBuilder.Sql("ALTER TABLE \"Cves\" DROP COLUMN IF EXISTS \"AiEntitiesJson\";");
        }
    }
}
