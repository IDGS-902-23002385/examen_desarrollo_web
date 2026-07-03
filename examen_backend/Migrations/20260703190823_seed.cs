using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace examen_backend.Migrations
{
    /// <inheritdoc />
    public partial class seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Juego_Categoria_idCategoria",
                table: "Juego");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Juego",
                table: "Juego");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categoria",
                table: "Categoria");

            migrationBuilder.RenameTable(
                name: "Juego",
                newName: "Juegos");

            migrationBuilder.RenameTable(
                name: "Categoria",
                newName: "Categorias");

            migrationBuilder.RenameIndex(
                name: "IX_Juego_idCategoria",
                table: "Juegos",
                newName: "IX_Juegos_idCategoria");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Juegos",
                table: "Juegos",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categorias",
                table: "Categorias",
                column: "idCategoria");

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "idCategoria", "nombre" },
                values: new object[,]
                {
                    { 1, "Xbox" },
                    { 2, "PlayStation" },
                    { 3, "PC" },
                    { 4, "Multiplataforma" }
                });

            migrationBuilder.InsertData(
                table: "Juegos",
                columns: new[] { "id", "idCategoria", "img", "nombre", "precio" },
                values: new object[,]
                {
                    { 1, 4, "https://media.vandal.net/i/620x685/6-2026/18/20266181662926_1.jpg", "Grand Theft Auto VI", 69.989999999999995 },
                    { 2, 1, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT2r2XMPNzG-Ztj0NxhyOtgd5aBzagTtGZxo4ufcgyrCzrK-OBZhZJpylo&s=10", "Gears of War: E-Day", 69.989999999999995 },
                    { 3, 4, "https://store-images.s-microsoft.com/image/apps.65104.14157056169306105.30ae0432-c36b-42e7-9bbb-f85189243ca3.8e302653-b1b3-4ef9-b328-6a0822123e0c", "Resident Evil Requiem", 69.989999999999995 },
                    { 4, 1, "https://upload.wikimedia.org/wikipedia/en/0/0d/Halo_Campaign_Evolved_Key_Art.png", "Halo Campaign Evolved", 59.990000000000002 },
                    { 5, 2, "https://static.wikia.nocookie.net/godofwar/images/c/ca/Portada_God_of_War_Ragnarok.png/revision/latest?cb=20211008000423&path-prefix=es", "God of War Ragnarök", 49.990000000000002 },
                    { 6, 2, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSHRImSop5sP5SXBb5t24K19GC8wIP_1xQTtN9i0GVXercS3fmiIUEKcBTB&s=10", "Marvel's Spider-Man 2", 59.990000000000002 },
                    { 9, 3, "https://store-images.s-microsoft.com/image/apps.63567.13687136405930807.a178e713-8574-42ad-906f-96bc60c0a3a5.69bfb6ec-cbfb-45cc-9216-22e8f1aa9078", "Cyberpunk 2077: Phantom Liberty", 29.989999999999998 },
                    { 10, 1, "https://image.api.playstation.com/vulcan/ap/rnd/202501/2717/42b3ee6b1b2094212231b0b0a82824f687fc5c4dc9bde31c.png", "Forza Horizon 5", 39.990000000000002 }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Juegos_Categorias_idCategoria",
                table: "Juegos",
                column: "idCategoria",
                principalTable: "Categorias",
                principalColumn: "idCategoria",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Juegos_Categorias_idCategoria",
                table: "Juegos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Juegos",
                table: "Juegos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categorias",
                table: "Categorias");

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "idCategoria",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "idCategoria",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "idCategoria",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "idCategoria",
                keyValue: 4);

            migrationBuilder.RenameTable(
                name: "Juegos",
                newName: "Juego");

            migrationBuilder.RenameTable(
                name: "Categorias",
                newName: "Categoria");

            migrationBuilder.RenameIndex(
                name: "IX_Juegos_idCategoria",
                table: "Juego",
                newName: "IX_Juego_idCategoria");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Juego",
                table: "Juego",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categoria",
                table: "Categoria",
                column: "idCategoria");

            migrationBuilder.AddForeignKey(
                name: "FK_Juego_Categoria_idCategoria",
                table: "Juego",
                column: "idCategoria",
                principalTable: "Categoria",
                principalColumn: "idCategoria",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
