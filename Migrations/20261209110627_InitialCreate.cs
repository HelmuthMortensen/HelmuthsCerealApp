using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HelmuthsCerealApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "cereal",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    mfr = table.Column<string>(type: "text", nullable: true),
                    type = table.Column<string>(type: "text", nullable: true),
                    calories = table.Column<long>(type: "bigint", nullable: true),
                    protein = table.Column<long>(type: "bigint", nullable: true),
                    fat = table.Column<long>(type: "bigint", nullable: true),
                    sodium = table.Column<long>(type: "bigint", nullable: true),
                    fiber = table.Column<double>(type: "double precision", nullable: true),
                    carbo = table.Column<double>(type: "double precision", nullable: true),
                    sugars = table.Column<long>(type: "bigint", nullable: true),
                    potass = table.Column<long>(type: "bigint", nullable: true),
                    vitamins = table.Column<long>(type: "bigint", nullable: true),
                    shelf = table.Column<long>(type: "bigint", nullable: true),
                    weight = table.Column<double>(type: "double precision", nullable: true),
                    cups = table.Column<double>(type: "double precision", nullable: true),
                    rating = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cereal", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "uq_cereal_name",
                schema: "public",
                table: "cereal",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cereal",
                schema: "public");
        }
    }
}
