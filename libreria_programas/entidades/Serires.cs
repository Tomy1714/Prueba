using System.ComponentModel.DataAnnotations.Schema;

namespace libreria_programas.entidades
{
    public class Series
    {
        public int Id { get; set; }
        public String? Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public bool EnEmision { get; set; }
        public int Capitulos { get; set; }
        public int Temporadas { get; set; }
        public int TipoSerie { get; set; }

        [ForeignKey("TipoSerie")] public TiposSeries? _TipoSerie { get; set; }
    }
}