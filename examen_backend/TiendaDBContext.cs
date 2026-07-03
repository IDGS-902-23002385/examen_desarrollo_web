using examen_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace examen_backend
{
    public class TiendaDBContext : DbContext
    {
        public TiendaDBContext(DbContextOptions<TiendaDBContext> options)
        : base(options)
        {
        }

        public DbSet<examen_backend.Models.Juego> Juegos { get; set; } = default!;
        public DbSet<examen_backend.Models.Categoria> Categorias { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Categoria>()
                .HasKey(c => c.idCategoria);

            modelBuilder.Entity<Juego>()
                .HasOne(j => j.Categoria)
                .WithMany(c => c.Juegos)
                .HasForeignKey(j => j.idCategoria)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { idCategoria = 1, nombre = "Xbox" },
                new Categoria { idCategoria = 2, nombre = "PlayStation" },
                new Categoria { idCategoria = 3, nombre = "PC" },
                new Categoria { idCategoria = 4, nombre = "Multiplataforma" }
            );
            modelBuilder.Entity<Juego>().HasData(
                new Juego
                {
                    id = 1,
                    nombre = "Grand Theft Auto VI",
                    precio = 69.99,
                    img = "https://media.vandal.net/i/620x685/6-2026/18/20266181662926_1.jpg",
                    idCategoria = 4 // Multiplataforma
                },
                new Juego
                {
                    id = 2,
                    nombre = "Gears of War: E-Day",
                    precio = 69.99,
                    img = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT2r2XMPNzG-Ztj0NxhyOtgd5aBzagTtGZxo4ufcgyrCzrK-OBZhZJpylo&s=10",
                    idCategoria = 1
                },
                new Juego
                {
                    id = 3,
                    nombre = "Resident Evil Requiem",
                    precio = 69.99,
                    img = "https://store-images.s-microsoft.com/image/apps.65104.14157056169306105.30ae0432-c36b-42e7-9bbb-f85189243ca3.8e302653-b1b3-4ef9-b328-6a0822123e0c",
                    idCategoria = 4
                },
                new Juego
                {
                    id = 4,
                    nombre = "Halo Campaign Evolved",
                    precio = 59.99,
                    img = "https://upload.wikimedia.org/wikipedia/en/0/0d/Halo_Campaign_Evolved_Key_Art.png",
                    idCategoria = 1
                },
                new Juego
                {
                    id = 5,
                    nombre = "God of War Ragnarök",
                    precio = 49.99,
                    img = "https://static.wikia.nocookie.net/godofwar/images/c/ca/Portada_God_of_War_Ragnarok.png/revision/latest?cb=20211008000423&path-prefix=es",
                    idCategoria = 2
                },
                new Juego
                {
                    id = 6,
                    nombre = "Marvel's Spider-Man 2",
                    precio = 59.99,
                    img = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSHRImSop5sP5SXBb5t24K19GC8wIP_1xQTtN9i0GVXercS3fmiIUEKcBTB&s=10",
                    idCategoria = 2
                },
                new Juego
                {
                    id = 9,
                    nombre = "Cyberpunk 2077: Phantom Liberty",
                    precio = 29.99,
                    img = "https://store-images.s-microsoft.com/image/apps.63567.13687136405930807.a178e713-8574-42ad-906f-96bc60c0a3a5.69bfb6ec-cbfb-45cc-9216-22e8f1aa9078",
                    idCategoria = 3
                },
                new Juego
                {
                    id = 10,
                    nombre = "Forza Horizon 5",
                    precio = 39.99,
                    img = "https://image.api.playstation.com/vulcan/ap/rnd/202501/2717/42b3ee6b1b2094212231b0b0a82824f687fc5c4dc9bde31c.png",
                    idCategoria = 1
                }
            );
        }
    }
}