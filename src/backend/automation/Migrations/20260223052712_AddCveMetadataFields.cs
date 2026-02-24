using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CyberPortal.Automation.Migrations
{
    /// <inheritdoc />
    public partial class AddCveMetadataFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CveProgram",
                table: "Cves",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductStatusJson",
                table: "Cves",
                type: "text",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "ReferencesJson",
                table: "Cves",
                type: "text",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CveProgram",
                table: "Cves");

            migrationBuilder.DropColumn(
                name: "ProductStatusJson",
                table: "Cves");

            migrationBuilder.DropColumn(
                name: "ReferencesJson",
                table: "Cves");
        }
    }
}
