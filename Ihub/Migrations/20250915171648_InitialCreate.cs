using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ihub.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Calendrier",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JourDeSemaine = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NomActivite = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calendrier", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Ingredients = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ValeursNutritives",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlatId = table.Column<int>(type: "int", nullable: false),
                    Calories = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Lipides = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Satures = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Trans = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    SaturesEtTrans = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Glucides = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Fibres = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Sucres = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Proteines = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Cholesterol = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Sodium = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Potassium = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Calcium = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Fer = table.Column<decimal>(type: "decimal(10,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValeursNutritives", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ValeursNutritives_Plats_PlatId",
                        column: x => x.PlatId,
                        principalTable: "Plats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ValeursNutritives_PlatId",
                table: "ValeursNutritives",
                column: "PlatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Calendrier");

            migrationBuilder.DropTable(
                name: "ValeursNutritives");

            migrationBuilder.DropTable(
                name: "Plats");
        }
    }
}
