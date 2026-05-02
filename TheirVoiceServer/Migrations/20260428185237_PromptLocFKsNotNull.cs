using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheirVoiceServer.Migrations
{
    /// <inheritdoc />
    public partial class PromptLocFKsNotNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQLite cannot ALTER COLUMN — rebuild the table to add NOT NULL on PromptId and LangId.
            // The trigger referencing this table is dropped with it and must be recreated.
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trigger_update_text_promptloc;");
            migrationBuilder.Sql(@"
                CREATE TABLE ""PromptLoc_new"" (
                    ""Id""        INTEGER NOT NULL CONSTRAINT ""PK_PromptLoc"" PRIMARY KEY AUTOINCREMENT,
                    ""PromptId""  INTEGER NOT NULL,
                    ""LangId""    INTEGER NOT NULL,
                    ""Text""      TEXT    NOT NULL,
                    ""Available"" INTEGER NOT NULL,
                    CONSTRAINT ""FK_PromptLoc_Prompt_PromptId""   FOREIGN KEY (""PromptId"") REFERENCES ""Prompt""   (""Id"") ON DELETE CASCADE,
                    CONSTRAINT ""FK_PromptLoc_Language_LangId""   FOREIGN KEY (""LangId"")  REFERENCES ""Language"" (""Id"") ON DELETE CASCADE
                );");
            migrationBuilder.Sql(@"
                INSERT INTO ""PromptLoc_new"" (""Id"", ""PromptId"", ""LangId"", ""Text"", ""Available"")
                SELECT ""Id"", ""PromptId"", ""LangId"", COALESCE(""Text"", ''), ""Available""
                FROM ""PromptLoc"";");
            migrationBuilder.Sql(@"DROP TABLE ""PromptLoc"";");
            migrationBuilder.Sql(@"ALTER TABLE ""PromptLoc_new"" RENAME TO ""PromptLoc"";");
            migrationBuilder.Sql(@"CREATE INDEX ""IX_PromptLoc_PromptId"" ON ""PromptLoc"" (""PromptId"");");
            migrationBuilder.Sql(@"CREATE INDEX ""IX_PromptLoc_LangId""   ON ""PromptLoc"" (""LangId"");");
            migrationBuilder.Sql(@"
                CREATE TRIGGER trigger_update_text_promptloc
                AFTER UPDATE OF Text ON PromptLoc
                FOR EACH ROW
                WHEN EXISTS (
                    SELECT 1 FROM Prompt p
                    WHERE p.Id = NEW.PromptId AND p.Name = '_test_outreacher'
                )
                BEGIN
                    UPDATE PromptTestLogging
                       SET FullLogNextTime = 1
                     WHERE PromptId = NEW.PromptId AND LangId = NEW.LangId AND FullLogNextTime <> 1;
                    INSERT INTO PromptTestLogging (PromptId, LangId, FullLogNextTime)
                        SELECT NEW.PromptId, NEW.LangId, 1
                        WHERE NOT EXISTS (
                            SELECT 1 FROM PromptTestLogging
                            WHERE PromptId = NEW.PromptId AND LangId = NEW.LangId
                        );
                END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trigger_update_text_promptloc;");
            migrationBuilder.Sql(@"
                CREATE TABLE ""PromptLoc_old"" (
                    ""Id""        INTEGER PRIMARY KEY AUTOINCREMENT,
                    ""PromptId""  INTEGER,
                    ""LangId""    INTEGER,
                    ""Text""      TEXT,
                    ""Available"" INTEGER,
                    FOREIGN KEY (""PromptId"") REFERENCES ""Prompt""   (""Id""),
                    FOREIGN KEY (""LangId"")  REFERENCES ""Language"" (""Id"")
                );");
            migrationBuilder.Sql(@"
                INSERT INTO ""PromptLoc_old"" (""Id"", ""PromptId"", ""LangId"", ""Text"", ""Available"")
                SELECT ""Id"", ""PromptId"", ""LangId"", ""Text"", ""Available"" FROM ""PromptLoc"";");
            migrationBuilder.Sql(@"DROP TABLE ""PromptLoc"";");
            migrationBuilder.Sql(@"ALTER TABLE ""PromptLoc_old"" RENAME TO ""PromptLoc"";");
            migrationBuilder.Sql(@"
                CREATE TRIGGER trigger_update_text_promptloc
                AFTER UPDATE OF Text ON PromptLoc
                FOR EACH ROW
                WHEN EXISTS (
                    SELECT 1 FROM Prompt p
                    WHERE p.Id = NEW.PromptId AND p.Name = '_test_outreacher'
                )
                BEGIN
                    UPDATE PromptTestLogging
                       SET FullLogNextTime = 1
                     WHERE PromptId = NEW.PromptId AND LangId = NEW.LangId AND FullLogNextTime <> 1;
                    INSERT INTO PromptTestLogging (PromptId, LangId, FullLogNextTime)
                        SELECT NEW.PromptId, NEW.LangId, 1
                        WHERE NOT EXISTS (
                            SELECT 1 FROM PromptTestLogging
                            WHERE PromptId = NEW.PromptId AND LangId = NEW.LangId
                        );
                END;");
        }
    }
}
