using libreria_programas.interfaces;
using libreria_programas.entidades;
using Microsoft.EntityFrameworkCore;

namespace libreria_programas.implementaciones
{
    public class Conexion : DbContext, IConexion
    {
        public string? StringConexion { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(this.StringConexion!, p => { });
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }
        public DbSet<Series>? Series { get; set; }
        public DbSet<TiposSeries>? TiposSeries { get; set; }
    }
}
