using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExoRecapDevSecOps.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Livres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Auteur = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Annee = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Livres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Membres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Membres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Prets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LivreId = table.Column<int>(type: "int", nullable: false),
                    MembreId = table.Column<int>(type: "int", nullable: false),
                    DateEmprunt = table.Column<DateTime>(type: "date", nullable: false),
                    DateRetour = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prets_Livres_LivreId",
                        column: x => x.LivreId,
                        principalTable: "Livres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Prets_Membres_MembreId",
                        column: x => x.MembreId,
                        principalTable: "Membres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Livres",
                columns: new[] { "Id", "Annee", "Auteur", "Titre" },
                values: new object[,]
                {
                    { 1, 1862, "Victor Hugo", "Les Misérables" },
                    { 2, 1955, "Georges Simenon", "Maigret tend un piège" },
                    { 3, 1999, "Amélie Nothomb", "Stupeur et tremblements" },
                    { 4, 1951, "Isaac Asimov", "Fondation" },
                    { 5, 1943, "Antoine de Saint-Exupéry", "Le Petit Prince" }
                });

            migrationBuilder.InsertData(
                table: "Membres",
                columns: new[] { "Id", "Email", "Nom" },
                values: new object[,]
                {
                    { 1, "alice@mail.be", "Alice" },
                    { 2, "bob@mail.be", "Bob" },
                    { 3, "chloe@mail.be", "Chloé" }
                });

            migrationBuilder.InsertData(
                table: "Prets",
                columns: new[] { "Id", "DateEmprunt", "DateRetour", "LivreId", "MembreId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 2, new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 1 },
                    { 3, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Membres_Email",
                table: "Membres",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prets_LivreId",
                table: "Prets",
                column: "LivreId");

            migrationBuilder.CreateIndex(
                name: "IX_Prets_MembreId",
                table: "Prets",
                column: "MembreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Prets");

            migrationBuilder.DropTable(
                name: "Livres");

            migrationBuilder.DropTable(
                name: "Membres");
        }
    }
}
