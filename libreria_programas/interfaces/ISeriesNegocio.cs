using libreria_programas.entidades;

namespace libreria_programas.interfaces
{
    public interface ISeriesNegocio
    {
        List<Series> Consultar();
        Series Guardar(Series entidad);
        Series Eliminar(int Id);
        Series Modificar(Series entidad);
        int Calcular(List<Series> lista);
    }
}