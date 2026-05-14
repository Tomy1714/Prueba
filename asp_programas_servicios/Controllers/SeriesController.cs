using libreria_programas.implementaciones;
using libreria_programas.interfaces;
using libreria_programas.entidades;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class SeriesController : ControllerBase
    {
        private ISeriesNegocio? ISeriesNegocio;

        public SeriesController()
        {
            this.ISeriesNegocio = new SeriesNegocio();
        }

        [HttpGet]
        public List<Series> Consultar()
        {
            if (this.ISeriesNegocio == null)
                throw new Exception("No implementado");
            return this.ISeriesNegocio!.Consultar();
        }

        [HttpPost]
        public Series Guardar(Series entidad)
        {
            if (this.ISeriesNegocio == null)
                throw new Exception("No implementado");
            return this.ISeriesNegocio!.Guardar(entidad);
        }

        [HttpDelete("{Id}")]
        public Series Eliminar(int Id)
        {
            if (this.ISeriesNegocio == null)
                throw new Exception("No implementado");
            return this.ISeriesNegocio!.Eliminar(Id);
        }

        [HttpPut]
        public Series Modificar(Series entidad)
        {
            if (this.ISeriesNegocio == null)
                throw new Exception("No implementado");
            return this.ISeriesNegocio!.Modificar(entidad);
        }

        [HttpPost]
        public int Calcular(List<Series> lista)
        {
            if (this.ISeriesNegocio == null)
                throw new Exception("No implementado");
            return this.ISeriesNegocio!.Calcular(lista);
        }
    }
}
