using libreria_programas.entidades;

namespace libreria_programas.interfaces
{
    public interface ITiposSeriesNegocio
    {
        List<TiposSeries> Consultar();
        TiposSeries Guardar(TiposSeries entidad);
        TiposSeries Eliminar(int Id);
        TiposSeries Modificar(TiposSeries entidad);
    }
}