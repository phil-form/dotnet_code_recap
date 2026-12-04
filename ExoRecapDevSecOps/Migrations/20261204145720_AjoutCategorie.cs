using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExoRecapDevSecOps.Migrations
{
    /// <inheritdoc />
    public partial class AjoutCategorie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategorieId",
                table: "Livres",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Nom" },
                values: new object[,]
                {
                    { 1, "Roman" },
                    { 2, "Policier" },
                    { 3, "Science-fiction" }
                });

            migrationBuilder.UpdateData(
                table: "Livres",
                keyColumn: "Id",
                keyValue: 1,
                column: "CategorieId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Livres",
                keyColumn: "Id",
                keyValue: 2,
                column: "CategorieId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Livres",
                keyColumn: "Id",
                keyValue: 3,
                column: "CategorieId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Livres",
                keyColumn: "Id",
                keyValue: 4,
                column: "CategorieId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Livres",
                keyColumn: "Id",
                keyValue: 5,
                column: "CategorieId",
                value: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Livres_CategorieId",
                table: "Livres",
                column: "CategorieId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Nom",
                table: "Categories",
                column: "Nom",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Livres_Categories_CategorieId",
                table: "Livres",
                column: "CategorieId",
                principalTable: "Categories",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Livres_Categories_CategorieId",
                table: "Livres");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Livres_CategorieId",
                table: "Livres");

            migrationBuilder.DropColumn(
                name: "CategorieId",
                table: "Livres");
        }
    }
}
