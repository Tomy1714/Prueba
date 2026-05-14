using libreria_programas.entidades;
using libreria_programas.interfaces;
using libreria_programas.nucleo;
using Microsoft.EntityFrameworkCore;

namespace libreria_programas.implementaciones
{
    public class SeriesNegocio : ISeriesNegocio
    {
        private IConexion? conexion;

        public List<Series> Consultar()
        {
            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            return this.conexion.Series!.ToList();
        }

        public Series Guardar(Series entidad)
        {

            if (entidad.Id != 0)
                throw new Exception("Ya se guardo");

            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            this.conexion.Series!.Add(entidad!);
            this.conexion.SaveChanges();
            return entidad;    
        }

        public Series Eliminar(int Id)
        {
            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            var arbolito = this.conexion!.Series!.FirstOrDefault(e => e.Id == Id);

            if (arbolito == null)
                throw new Exception("No hay ningun registro a eliminar");

            this.conexion.Series!.Remove(arbolito!);
            this.conexion.SaveChanges();
  
            return new Series();
        }

        public Series Modificar(Series entidad)
        {
            if (entidad.Id == 0)
                throw new Exception("No se encuentro ningun registro con ese valor"); 

            this.conexion = new Conexion();
            this.conexion.StringConexion = Configuraciones.obtener("string_conexion");

            this.conexion!.Entry(entidad).State = EntityState.Modified;
            this.conexion.SaveChanges();

            return entidad;
        }

        public int Calcular(List<Series> lista)
        {
            int calculo = 0;

            foreach (var listita in lista)
            {
                calculo += listita.Capitulos;
            }

            return calculo;
        }
    }
}