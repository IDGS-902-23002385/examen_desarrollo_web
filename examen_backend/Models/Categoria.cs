using System.Text.Json.Serialization;

namespace examen_backend.Models
{
    public class Categoria
    {
        public int idCategoria {  get; set; }
        public string nombre { get;set; }=String.Empty;
        [JsonIgnore]
        public virtual ICollection<Juego> Juegos { get; set; } = new List<Juego>();
    }
}
