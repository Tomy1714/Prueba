using libreria_programas.entidades;

namespace presentaciones_libreria.interfaces
{
    public interface ITiposSeriesNegocio
    {
        List<TiposSeries> Consultar();
        TiposSeries Guardar(TiposSeries entidad);
        TiposSeries Eliminar(TiposSeries entidad);
        TiposSeries Modificar(TiposSeries entidad);
    }
}