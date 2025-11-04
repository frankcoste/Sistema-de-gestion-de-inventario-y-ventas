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
    public class NUsuario
    {
        public static DataTable Login(string email , string clave)
        {
            DUsuarios datos = new DUsuarios();
            return datos.Login(email,clave);
        }
        public static DataTable Listar()
        {
            DUsuarios datos = new DUsuarios();
            return datos.Listar();
        }
        public static DataTable Buscar(string valor)
        {
            DUsuarios datos = new DUsuarios();
            return datos.Buscar(valor);
        }
        public static string Insertar(int idRol, string nombre, string tipoDocumento, string numeroDocumento, string direccion, string telefono, string email, string clave)
        {

            //primero investigamos si la categoria existe
            DUsuarios datos = new DUsuarios();
            string existe = datos.Existe(nombre);

            if (existe == "1")
            {
                return "El articulo existe";
            }
            else
            {
                Usuario obj = new Usuario();
                obj.IdRol = idRol;
                obj.Nombre = nombre;
                obj.TipoDocumento = tipoDocumento;
                obj.NumeroDocumento = numeroDocumento;
                obj.Direccion = direccion;
                obj.Telefono = telefono;
                obj.Email = email;
                obj.Clave = clave;
                return datos.Insertar(obj);
            }
        }
        public static string Actualizar(int idUsuario, int idRol, string nombre, string tipoDocumento, string numeroDocumento, string direccion, string telefono, string email, string clave, string nombreAnterior)
        {
            DUsuarios datos = new DUsuarios();
            Usuario obj = new Usuario();

            if (nombreAnterior == nombre)
            {
                obj.IdUsuario = idUsuario;
                obj.IdRol = idRol;
                obj.Nombre = nombre;
                obj.TipoDocumento = tipoDocumento;
                obj.NumeroDocumento = numeroDocumento;
                obj.Direccion = direccion;
                obj.Telefono = telefono;
                obj.Email = email;
                obj.Clave = clave;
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
                    obj.IdUsuario = idUsuario;
                    obj.IdRol = idRol;
                    obj.Nombre = nombre;
                    obj.TipoDocumento = tipoDocumento;
                    obj.NumeroDocumento = numeroDocumento;
                    obj.Direccion = direccion;
                    obj.Telefono = telefono;
                    obj.Email = email;
                    obj.Clave = clave;
                    return datos.Actualizar(obj);
                }

            }

        }
        public static string Eliminar(int id)
        {
            DUsuarios datos = new DUsuarios();
            return datos.Eliminar(id);
        }

        //Activar un articulo

        public static string Activar(int id)
        {
            DUsuarios datos = new DUsuarios();
            return datos.Activar(id);
        }

        //Desactivar un articulo

        public static string Desactivar(int id)
        {
            DUsuarios datos = new DUsuarios();
            return datos.Desactivar(id);
        }
    }
}
