using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistema.Entidad;
using Sistema.Datos;
using System.Data;

namespace Sistema.Negocios
{
    public class Ncategorias
    {

        //Listar categorias

       public static DataTable Listar()
        {
            DCategorias datos = new DCategorias();
            return datos.Listar();
        }

        //Buscar Una categoria

        public static DataTable Buscar( string valor) 
        {
            DCategorias datos = new DCategorias();
            return datos.Buscar(valor);
        }

        //Insertar una categoria

        public static string Insertar(string nombre, string descripcion)
        {

            //primero investigamos si la categoria existe
            DCategorias datos = new DCategorias();
            string existe = datos.Existe(nombre);

            if(existe == "1")
            {
                return "La categoria existe";
            }
            else
            {
                Categoria obj = new Categoria();
                obj.Nombre = nombre;
                obj.Descripcion = descripcion;

                return datos.Insertar(obj);
            }
        }

        //Actualizar categoria

        public static string Actualizar(int id, string nombreAnterior, string nombre, string Descripcion)
        {
            DCategorias datos = new DCategorias();
            Categoria obj = new Categoria();

            if(nombreAnterior == nombre)
            {
                obj.idCategoria = id;
                obj.Nombre = nombre;
                obj.Descripcion = Descripcion;
                return datos.Actualizar(obj);
            }
            else
            {
                string existe = datos.Existe(nombre);
                if(existe == "1")
                {
                    return "La categoria existe";
                }
                else
                {
                    obj.Nombre = nombre;
                    obj.idCategoria = id;
                    obj.Descripcion = Descripcion;
                    return datos.Actualizar(obj);
                }
                
            }
           
        }

        //Eliminar una categoria.

        public static string Eliminar(int id)
        {
            DCategorias datos = new DCategorias();
            return datos.Eliminar(id);
        }

        //Activar una categoria

        public static string Activar(int id)
        {
            DCategorias datos = new DCategorias();
            return datos.Activar(id);
        }

        //Desactivar una categoria

        public static string Desactivar(int id)
        {
            DCategorias datos = new DCategorias();
            return datos.Desactivar(id);
        }
    }
}
