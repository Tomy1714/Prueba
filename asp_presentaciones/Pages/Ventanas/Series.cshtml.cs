using libreria_programas.entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using presentaciones_libreria.implementaciones;
using presentaciones_libreria.interfaces;

namespace presentacion_aspnetcore.Pages
{
    public class SeriesModel : PageModel
    {
        private ISeriesNegocio? iSeriesNegocio;
        private ITiposSeriesNegocio? iTipoSerieNegocio;

        [BindProperty] public List<Series>? Lista { get; set; }
        [BindProperty] public Series? Serie { get; set; }
        [BindProperty] public bool Borrando { get; set; }
        public List<TiposSeries>? ListaTipoSerie { get; set; }
        public int Calculos { get; set; } = 0;

        public SeriesModel()
        {
            iSeriesNegocio = new SeriesNegocio();
            iTipoSerieNegocio = new TiposSeriesNegocio();
        }
        private void CargarListaTipoSerie()
        {
            ListaTipoSerie = iTipoSerieNegocio!.Consultar();
        }

        public void OnGet()
        {
            OnPostBtRefrescar();
        }

        public void OnPostBtRefrescar()
        {
            try
            {
                if (iSeriesNegocio == null)
                    return;
                Lista = iSeriesNegocio.Consultar();
                CargarListaTipoSerie();
                Serie = null;
                Calculos = 0;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtNuevo()
        {
            CargarListaTipoSerie();
            Serie = new Series()
            {
                Fecha = DateTime.Now
            };
            Borrando = false;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Serie = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                CargarListaTipoSerie();
                Borrando = false;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Serie == null)
                    return;
                if (Serie.Id == 0)
                    Serie = iSeriesNegocio!.Guardar(Serie!);
                else
                    Serie = iSeriesNegocio!.Modificar(Serie!);
                if (Serie.Id == 0)
                    return;
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Serie == null)
                    return;
                Serie = iSeriesNegocio!.Eliminar(Serie!);
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtBorrarVal(int data)
        {
            OnPostBtRefrescar();
            try
            {
                Serie = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = true;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtCerrar()
        {
            OnPostBtRefrescar();
            Borrando = false;
        }

        public void OnPostBtCalcular()
        {
            OnPostBtRefrescar();
            try
            {
                Calculos = iSeriesNegocio!.Calculos(Lista!);
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }
    }
}