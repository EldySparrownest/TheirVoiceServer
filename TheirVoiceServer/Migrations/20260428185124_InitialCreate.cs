using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheirVoiceServer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Language",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "varchar", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Language", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Meta",
                columns: table => new
                {
                    Key = table.Column<string>(type: "varchar", nullable: false),
                    Value = table.Column<string>(type: "varchar", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meta", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "Prompt",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "varchar", nullable: false),
                    EndConvoAbility = table.Column<int>(type: "INTEGER", nullable: false),
                    ActiveIfAvailable = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prompt", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PromptLoc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PromptId = table.Column<int>(type: "INTEGER", nullable: false),
                    LangId = table.Column<int>(type: "INTEGER", nullable: false),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    Available = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromptLoc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromptLoc_Language_LangId",
                        column: x => x.LangId,
                        principalTable: "Language",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PromptLoc_Prompt_PromptId",
                        column: x => x.PromptId,
                        principalTable: "Prompt",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PromptTestLogging",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PromptId = table.Column<int>(type: "INTEGER", nullable: false),
                    LangId = table.Column<int>(type: "INTEGER", nullable: false),
                    FullLogNextTime = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromptTestLogging", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromptTestLogging_Language_LangId",
                        column: x => x.LangId,
                        principalTable: "Language",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PromptTestLogging_Prompt_PromptId",
                        column: x => x.PromptId,
                        principalTable: "Prompt",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PromptLoc_LangId",
                table: "PromptLoc",
                column: "LangId");

            migrationBuilder.CreateIndex(
                name: "IX_PromptLoc_PromptId",
                table: "PromptLoc",
                column: "PromptId");

            migrationBuilder.CreateIndex(
                name: "IX_PromptTestLogging_LangId",
                table: "PromptTestLogging",
                column: "LangId");

            migrationBuilder.CreateIndex(
                name: "IX_PromptTestLogging_PromptId",
                table: "PromptTestLogging",
                column: "PromptId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Meta");

            migrationBuilder.DropTable(
                name: "PromptLoc");

            migrationBuilder.DropTable(
                name: "PromptTestLogging");

            migrationBuilder.DropTable(
                name: "Language");

            migrationBuilder.DropTable(
                name: "Prompt");
        }
    }
}
