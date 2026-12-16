using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tahaqaq.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialReferenceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "locales",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    labels = table.Column<string>(type: "jsonb", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_locales", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "veracity_ratings",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    labels = table.Column<string>(type: "jsonb", nullable: false),
                    descriptions = table.Column<string>(type: "jsonb", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_veracity_ratings", x => x.code);
                });

            migrationBuilder.InsertData(
                table: "locales",
                columns: new[] { "code", "is_active", "labels", "position" },
                values: new object[,]
                {
                    { "AR", true, "{\"ar\":\"\\u0627\\u0644\\u0639\\u0631\\u0628\\u064A\\u0629\",\"en\":\"Arabic\"}", 0 },
                    { "EN", true, "{\"ar\":\"\\u0627\\u0644\\u0625\\u0646\\u062C\\u0644\\u064A\\u0632\\u064A\\u0629\",\"en\":\"English\"}", 1 }
                });

            migrationBuilder.InsertData(
                table: "veracity_ratings",
                columns: new[] { "code", "descriptions", "is_active", "labels", "position" },
                values: new object[,]
                {
                    { "FALSE", "{\"ar\":\"\\u0627\\u0644\\u0627\\u062F\\u0639\\u0627\\u0621 \\u063A\\u064A\\u0631 \\u062F\\u0642\\u064A\\u0642 \\u0648\\u062A\\u0646\\u0627\\u0642\\u0636\\u0647 \\u0627\\u0644\\u0623\\u062F\\u0644\\u0629 \\u0627\\u0644\\u0645\\u062A\\u0627\\u062D\\u0629.\",\"en\":\"The claim is inaccurate and contradicted by the available evidence.\"}", true, "{\"ar\":\"\\u062E\\u0627\\u0637\\u0626\",\"en\":\"False\"}", 4 },
                    { "HALF_TRUE", "{\"ar\":\"\\u0627\\u0644\\u0627\\u062F\\u0639\\u0627\\u0621 \\u064A\\u062A\\u0636\\u0645\\u0646 \\u0639\\u0646\\u0627\\u0635\\u0631 \\u0635\\u062D\\u064A\\u062D\\u0629 \\u0648\\u0623\\u062E\\u0631\\u0649 \\u063A\\u064A\\u0631 \\u062F\\u0642\\u064A\\u0642\\u0629.\",\"en\":\"The claim contains both accurate and inaccurate elements.\"}", true, "{\"ar\":\"\\u0635\\u062D\\u064A\\u062D \\u062C\\u0632\\u0626\\u064A\\u0627\\u064B\",\"en\":\"Half True\"}", 2 },
                    { "MISLEADING", "{\"ar\":\"\\u0627\\u0644\\u0645\\u0639\\u0644\\u0648\\u0645\\u0627\\u062A \\u0635\\u062D\\u064A\\u062D\\u0629 \\u0641\\u064A \\u0638\\u0627\\u0647\\u0631\\u0647\\u0627 \\u0644\\u0643\\u0646\\u0647\\u0627 \\u0645\\u0642\\u062F\\u064E\\u0651\\u0645\\u0629 \\u0628\\u0637\\u0631\\u064A\\u0642\\u0629 \\u062A\\u0642\\u0648\\u062F \\u0625\\u0644\\u0649 \\u0627\\u0633\\u062A\\u0646\\u062A\\u0627\\u062C \\u062E\\u0627\\u0637\\u0626.\",\"en\":\"The information is technically accurate but framed so as to lead to a false conclusion.\"}", true, "{\"ar\":\"\\u0645\\u0636\\u0644\\u0644\",\"en\":\"Misleading\"}", 5 },
                    { "MOSTLY_FALSE", "{\"ar\":\"\\u0627\\u0644\\u0627\\u062F\\u0639\\u0627\\u0621 \\u064A\\u062D\\u062A\\u0648\\u064A \\u0639\\u0644\\u0649 \\u0639\\u0646\\u0635\\u0631 \\u0645\\u0646 \\u0627\\u0644\\u062D\\u0642\\u064A\\u0642\\u0629 \\u0644\\u0643\\u0646\\u0647 \\u0645\\u0636\\u0644\\u0644 \\u0641\\u064A \\u062C\\u0648\\u0647\\u0631\\u0647.\",\"en\":\"The claim contains an element of truth but is misleading in substance.\"}", true, "{\"ar\":\"\\u062E\\u0627\\u0637\\u0626 \\u0641\\u064A \\u0645\\u0639\\u0638\\u0645\\u0647\",\"en\":\"Mostly False\"}", 3 },
                    { "MOSTLY_TRUE", "{\"ar\":\"\\u0627\\u0644\\u0627\\u062F\\u0639\\u0627\\u0621 \\u062F\\u0642\\u064A\\u0642 \\u0641\\u064A \\u062C\\u0648\\u0647\\u0631\\u0647 \\u0645\\u0639 \\u062D\\u0627\\u062C\\u0629 \\u0625\\u0644\\u0649 \\u062A\\u0648\\u0636\\u064A\\u062D \\u0623\\u0648 \\u062A\\u0641\\u0635\\u064A\\u0644 \\u0625\\u0636\\u0627\\u0641\\u064A.\",\"en\":\"The claim is accurate in substance but needs clarification or additional context.\"}", true, "{\"ar\":\"\\u0635\\u062D\\u064A\\u062D \\u0641\\u064A \\u0645\\u0639\\u0638\\u0645\\u0647\",\"en\":\"Mostly True\"}", 1 },
                    { "SATIRE", "{\"ar\":\"\\u0627\\u0644\\u0645\\u062D\\u062A\\u0648\\u0649 \\u0633\\u0627\\u062E\\u0631 \\u0641\\u064A \\u0623\\u0635\\u0644\\u0647 \\u0648\\u0644\\u064A\\u0633 \\u0627\\u0644\\u0645\\u0642\\u0635\\u0648\\u062F \\u0645\\u0646\\u0647 \\u0623\\u0646 \\u064A\\u064F\\u0641\\u0647\\u0645 \\u0639\\u0644\\u0649 \\u0623\\u0646\\u0647 \\u062E\\u0628\\u0631.\",\"en\":\"The content originated as satire and was not intended to be read as news.\"}", true, "{\"ar\":\"\\u0633\\u062E\\u0631\\u064A\\u0629\",\"en\":\"Satire\"}", 6 },
                    { "TRUE", "{\"ar\":\"\\u0627\\u0644\\u0627\\u062F\\u0639\\u0627\\u0621 \\u062F\\u0642\\u064A\\u0642 \\u0648\\u0645\\u062F\\u0639\\u0648\\u0645 \\u0628\\u0627\\u0644\\u0623\\u062F\\u0644\\u0629 \\u0627\\u0644\\u0645\\u062A\\u0627\\u062D\\u0629.\",\"en\":\"The claim is accurate and supported by the available evidence.\"}", true, "{\"ar\":\"\\u0635\\u062D\\u064A\\u062D\",\"en\":\"True\"}", 0 },
                    { "UNVERIFIABLE", "{\"ar\":\"\\u0644\\u0627 \\u062A\\u062A\\u0648\\u0641\\u0631 \\u0623\\u062F\\u0644\\u0629 \\u0643\\u0627\\u0641\\u064A\\u0629 \\u0644\\u062A\\u0623\\u0643\\u064A\\u062F \\u0627\\u0644\\u0627\\u062F\\u0639\\u0627\\u0621 \\u0623\\u0648 \\u0646\\u0641\\u064A\\u0647.\",\"en\":\"There is insufficient evidence available to confirm or refute the claim.\"}", true, "{\"ar\":\"\\u063A\\u064A\\u0631 \\u0642\\u0627\\u0628\\u0644 \\u0644\\u0644\\u062A\\u062D\\u0642\\u0642\",\"en\":\"Unverifiable\"}", 7 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "locales");

            migrationBuilder.DropTable(
                name: "veracity_ratings");
        }
    }
}
