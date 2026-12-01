using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PirateToken.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Inventories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SolidGoldKasaneTeto = table.Column<int>(type: "INTEGER", nullable: false),
                    GoldLamborghiniUrusSE = table.Column<int>(type: "INTEGER", nullable: false),
                    RogueWaveAndTidewalker = table.Column<int>(type: "INTEGER", nullable: false),
                    SeaShanty = table.Column<int>(type: "INTEGER", nullable: false),
                    OscarsWraps = table.Column<int>(type: "INTEGER", nullable: false),
                    PirateShopAccess = table.Column<int>(type: "INTEGER", nullable: false),
                    ExtractionAccelerator = table.Column<int>(type: "INTEGER", nullable: false),
                    PortableExtractor = table.Column<int>(type: "INTEGER", nullable: false),
                    GoldenFirework = table.Column<int>(type: "INTEGER", nullable: false),
                    SpriteLocator = table.Column<int>(type: "INTEGER", nullable: false),
                    LuckyLocator = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventories", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inventories");
        }
    }
}
