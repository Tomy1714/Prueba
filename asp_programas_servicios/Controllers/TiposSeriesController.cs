using libreria_programas.implementaciones;
using libreria_programas.interfaces;
using libreria_programas.entidades;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TiposSeriesController : ControllerBase
    {
        private ITiposSeriesNegocio? ITiposSeriesNegocio;

        public TiposSeriesController()
        {
            this.ITiposSeriesNegocio = new TiposSeriesNegocio();
        }

        [HttpGet]
        public List<TiposSeries> Consultar()
        {
            if (this.ITiposSeriesNegocio == null)
                throw new Exception("No implementado");
            return this.ITiposSeriesNegocio!.Consultar();
        }

        [HttpPost]
        public TiposSeries Guardar(TiposSeries entidad)
        {
            if (this.ITiposSeriesNegocio == null)
                throw new Exception("No implementado");
            return this.ITiposSeriesNegocio!.Guardar(entidad);
        }

        [HttpDelete("{Id}")]
        public TiposSeries Eliminar(int Id)
        {
            if (this.ITiposSeriesNegocio == null)
                throw new Exception("No implementado");
            return this.ITiposSeriesNegocio!.Eliminar(Id);
        }

        [HttpPut]
        public TiposSeries Modificar(TiposSeries entidad)
        {
            if (this.ITiposSeriesNegocio == null)
                throw new Exception("No implementado");
            return this.ITiposSeriesNegocio!.Modificar(entidad);
        }
    }
}
