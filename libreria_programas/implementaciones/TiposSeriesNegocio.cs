using libreria_programas.entidades;
using libreria_programas.interfaces;
using libreria_programas.nucleo;
using Microsoft.EntityFrameworkCore;

namespace libreria_programas.implementaciones
{
    public class TiposSeriesNegocio : ITiposSeriesNegocio
    {
        private IConexion? conexion;

        public List<TiposSeries> Consultar()
        {
            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            return this.conexion.TiposSeries!.ToList();
        }

        public TiposSeries Guardar(TiposSeries entidad)
        {
            if (entidad.Id != 0)
                throw new Exception("Ya se guardo");

            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            this.conexion.TiposSeries!.Add(entidad!);
            this.conexion.SaveChanges();
            return entidad;    
        }

        public TiposSeries Eliminar(int Id)
        {
            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            //ELIMINAMOS PRIMERO LAS SERIES RELACIONADAS Y LUEGO EL TIPO
            var serieasociada = this.conexion.Series!.Where(x => x.TipoSerie == Id).ToList();
            this.conexion.Series!.RemoveRange(serieasociada);   

            var arbolito = this.conexion!.TiposSeries!.FirstOrDefault(e => e.Id == Id);

            if (arbolito == null)
                throw new Exception("No hay ningun registro a eliminar");

            this.conexion.TiposSeries!.Remove(arbolito!);
            this.conexion.SaveChanges();
  
            return new TiposSeries();
        }

        public TiposSeries Modificar(TiposSeries entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se encuentro ningun registro con ese valor"); 

            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            this.conexion!.Entry(entidad).State = EntityState.Modified;
            this.conexion.SaveChanges();

            return entidad;
        }
    }
}