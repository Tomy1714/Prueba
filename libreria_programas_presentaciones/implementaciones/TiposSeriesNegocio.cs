using libreria_programas.entidades;
using Newtonsoft.Json;
using presentaciones_libreria.Implementaciones;
using presentaciones_libreria.interfaces;

namespace presentaciones_libreria.implementaciones
{
    public class TiposSeriesNegocio : ITiposSeriesNegocio
    {
        private IComunicaciones? icomunicaciones;

        public List<TiposSeries> Consultar()
        {
            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7208/TiposSeries/Consultar";

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarConsultar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new List<TiposSeries>();

            return JsonConvert.DeserializeObject<List<TiposSeries>>(
                respuesta["Valor"].ToString()!)!;
        }

        public TiposSeries Guardar(TiposSeries entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("Ya se guardo");

            this.icomunicaciones = new Comunicaciones();

            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7208/TiposSeries/Guardar";
            datos["Entidad"] = entidad;

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarGuardar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new TiposSeries();

            return JsonConvert.DeserializeObject<TiposSeries>(
                respuesta["Valor"].ToString()!)!;
        }

        public TiposSeries Modificar(TiposSeries entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No existe la entidad a modificar");

            this.icomunicaciones = new Comunicaciones();

            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7208/TiposSeries/Modificar";
            datos["Entidad"] = entidad;

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarModificar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new TiposSeries();

            return JsonConvert.DeserializeObject<TiposSeries>(
                respuesta["Valor"].ToString()!)!;
        }

        public TiposSeries Eliminar(TiposSeries entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No tiene id para eliminarse");

            var datos = new Dictionary<string, object>();
            datos["Url"] = $"https://localhost:7208/TiposSeries/Eliminar/{entidad.Id}";

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarEliminar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new TiposSeries();

            return JsonConvert.DeserializeObject<TiposSeries>(
                respuesta["Valor"].ToString()!)!;
        }
    }
}