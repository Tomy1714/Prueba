using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using libreria_programas.entidades;

namespace libreria_programas.interfaces
{
    public interface IConexion
    {
        string? StringConexion { get; set; }
        DbSet<Series>? Series { get; set; }
        DbSet<TiposSeries>? TiposSeries { get; set; }
        EntityEntry<T> Entry<T>(T entity) where T : class;
        int SaveChanges();
    }
}