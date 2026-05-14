using libreria_programas.entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using presentaciones_libreria.implementaciones;
using presentaciones_libreria.interfaces;
using System.Collections;

namespace presentacion_aspnetcore.Pages
{
    public class TiposSeriesModel : PageModel
    {
        private ITiposSeriesNegocio? iTipoSerieNegocio;
        [BindProperty] public List<TiposSeries>? ListaTipoSerie { get; set; }
        [BindProperty] public TiposSeries? TipoSerie { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public TiposSeriesModel()
        {
            iTipoSerieNegocio = new TiposSeriesNegocio();
        }

        public void OnGet()
        {
            OnPostBtRefrescar();
        }

        public void OnPostBtRefrescar()
        {
            try
            {
                if (iTipoSerieNegocio == null)
                    return;
                ListaTipoSerie = iTipoSerieNegocio!.Consultar();
                TipoSerie = null;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtNuevo()
        {
            TipoSerie = new TiposSeries()
            {

            };
            Borrando = false;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                TipoSerie = ListaTipoSerie!.FirstOrDefault(x => x.Id == data);
                ListaTipoSerie = null;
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
                if (TipoSerie == null)
                    return;
                if (TipoSerie!.Id == 0)
                    TipoSerie = iTipoSerieNegocio!.Guardar(TipoSerie);
                else
                    TipoSerie = iTipoSerieNegocio!.Modificar(TipoSerie);
                if (TipoSerie!.Id == 0)
                    return;
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtEliminar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                TipoSerie = ListaTipoSerie!.FirstOrDefault(x => x.Id == data);
                ListaTipoSerie = null;
                Borrando = true;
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
                if (TipoSerie == null)
                    return;
                TipoSerie = iTipoSerieNegocio!.Eliminar(TipoSerie!);
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtCerrar()
        {
            try
            {
                OnPostBtRefrescar();
                Borrando = false;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }
    }
}