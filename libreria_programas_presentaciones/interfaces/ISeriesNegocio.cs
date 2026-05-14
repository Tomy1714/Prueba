using libreria_programas.entidades;

namespace presentaciones_libreria.interfaces
{
    public interface ISeriesNegocio
    {
        List<Series> Consultar();
        Task<Series> Guardar(Series entidad);
        Series Eliminar(Series entidad);
        Series Modificar(Series entidad);
        int Calculos(List<Series> listita);
    }
}   