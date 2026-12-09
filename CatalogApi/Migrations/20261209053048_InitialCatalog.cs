using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CatalogApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    InStock = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "InStock", "Price", "Title" },
                values: new object[,]
                {
                    { 1, "Периферия", "Компактная модель 75% с тактильными переключателями.", true, 5900m, "Механическая клавиатура" },
                    { 2, "Периферия", "Эргономичная мышь с бесшумными кликами и долгим зарядом.", true, 2490m, "Беспроводная мышь" },
                    { 3, "Мониторы", "IPS матрица, 144 Гц, время отклика 1 мс.", true, 18990m, "Монитор 27\" IPS" },
                    { 4, "Аудио", "Закрытый тип, частотный диапазон 20-20000 Гц.", false, 7500m, "Студийные наушники" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
