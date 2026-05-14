using libreria_programas.entidades;
using Newtonsoft.Json;
using presentaciones_libreria.Implementaciones;
using presentaciones_libreria.interfaces;

namespace presentaciones_libreria.implementaciones
{
    public class SeriesNegocio : ISeriesNegocio
    {
        private IComunicaciones? icomunicaciones;

        public List<Series> Consultar()
        {
            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7208/Series/Consultar";

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarConsultar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new List<Series>();

            return JsonConvert.DeserializeObject<List<Series>>(
                respuesta["Valor"].ToString()!)!;
        }

        public async Task<Series> Guardar(Series entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("Ya se guardo");

            this.icomunicaciones = new Comunicaciones();

            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7208/Series/Guardar";
            datos["Entidad"] = entidad;

            this.icomunicaciones = new Comunicaciones();
            var respuesta =await this.icomunicaciones.EjecutarGuardar(datos);
         //   task.Wait();
           // var respuesta = task.Result;

            //if (!respuesta.ContainsKey("Valor"))
                //return new Series();

            return JsonConvert.DeserializeObject<Series>(
                 respuesta["Valor"].ToString()!)!;
        }

        public Series Modificar(Series entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No existe la entidad a modificar");

            this.icomunicaciones = new Comunicaciones();

            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7208/Series/Modificar";
            datos["Entidad"] = entidad;

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarModificar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new Series();

            return JsonConvert.DeserializeObject<Series>(
                respuesta["Valor"].ToString()!)!;
        }

        public Series Eliminar(Series entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No tiene id para eliminarse");

            var datos = new Dictionary<string, object>();
            datos["Url"] = $"https://localhost:7208/Series/Eliminar/{entidad.Id}";

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarEliminar(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return new Series();

            return JsonConvert.DeserializeObject<Series>(
                respuesta["Valor"].ToString()!)!;
        }

        public int Calculos(List<Series> listita)
        {
            var datos = new Dictionary<string, object>();
            datos["Url"] = "https://localhost:7208/Series/Calcular";
            datos["Entidad"] = listita;

            this.icomunicaciones = new Comunicaciones();
            var task = this.icomunicaciones.EjecutarCalculo(datos)!;
            task.Wait();
            var respuesta = task.Result;

            if (!respuesta.ContainsKey("Valor"))
                return 0;

            return Convert.ToInt32(respuesta["Valor"]);
        }
    }
}