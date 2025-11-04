using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NArticulos
    {
        //Listar articulos
        public static DataTable Listar()
        {
            DArticulos datos = new DArticulos();
            return datos.Listar();
        }
        //Buscar un articulo
        public static DataTable Buscar(string valor)
        {
            DArticulos datos = new DArticulos();
            return datos.Buscar(valor);
        }
        //Insertar un articulo
        public static string Insertar(string codigo, string nombre, decimal precioDeVenta, int stock, string descripcion,string imagen, int idcategoria)
        {

            //primero investigamos si la categoria existe
            DArticulos datos = new DArticulos();
            string existe = datos.Existe(nombre);

            if (existe == "1")
            {
                return "El articulo existe";
            }
            else
            {
                Articulo obj = new Articulo();
                obj.idCategoria = idcategoria;
                obj.Codigo = codigo;
                obj.Nombre = nombre;
                obj.PrecioVenta = precioDeVenta;
                obj.Stock = stock;
                obj.Descripcion = descripcion;
                obj.Imagen = imagen;

                return datos.Insertar(obj);
            }
        }
        // Actualizar articulo
        public static string Actualizar(int id, int Idcategoria, string nombreAnterior, string codigo, string nombre, decimal precioDeVenta, int stock, string descripcion, string imagen)
        {
            DArticulos datos = new DArticulos();
            Articulo obj = new Articulo();

            if (nombreAnterior == nombre)
            {
                obj.idArticulo = id;
                obj.idCategoria = Idcategoria;
                obj.Codigo = codigo;
                obj.Nombre = nombre;
                obj.PrecioVenta = precioDeVenta;
                obj.Stock = stock;
                obj.Descripcion = descripcion;
                obj.Imagen = imagen;

                return datos.Actualizar(obj);
            }
            else
            {
                string existe = datos.Existe(nombre);
                if (existe == "1")
                {
                    return "La categoria existe";
                }
                else
                {
                    obj.idArticulo = id;
                    obj.idCategoria = Idcategoria;
                    obj.Codigo = codigo;
                    obj.Nombre = nombre;
                    obj.PrecioVenta = precioDeVenta;
                    obj.Stock = stock;
                    obj.Descripcion = descripcion;
                    obj.Imagen = imagen;
                    return datos.Actualizar(obj);
                }

            }

        }
        //Eliminar un articulo.

        public static string Eliminar(int id)
        {
            DArticulos datos = new DArticulos();
            return datos.Eliminar(id);
        }

        //Activar un articulo

        public static string Activar(int id)
        {
            DArticulos datos = new DArticulos();
            return datos.Activar(id);
        }

        //Desactivar un articulo

        public static string Desactivar(int id)
        {
            DArticulos datos = new DArticulos();
            return datos.Desactivar(id);
        }

        public static DataTable listarCategoria()
        {
            DArticulos datos = new DArticulos();
            return datos.ListarCategorias();

        }
        public static DataTable BuscarCodigoArticulo(string valor)
        {
            DArticulos datos = new DArticulos();
            return datos.BuscarCodigo(valor);
        }
    }
}
