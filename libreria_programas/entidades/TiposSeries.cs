using System.ComponentModel.DataAnnotations.Schema;

namespace libreria_programas.entidades
{
    public class TiposSeries
    {
        public int Id { get; set; }
        public String? Nombre { get; set; }

        [NotMapped] public List<Series>? Series { get; set; }
    }
}