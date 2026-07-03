namespace examen_backend.Models
{
    public class Juego
    {
        public int id { get; set; }
        public string nombre { get; set; } = String.Empty;
        public double precio { get; set; }
        public string img { get; set; }=String.Empty;
        public int idCategoria { get; set; }

        public virtual Categoria Categoria { get; set; } = null!;
    }
}
