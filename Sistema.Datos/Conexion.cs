using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    internal class Conexion
    {
        //atributos internos o privados

        private string BaseDatos;
        private string Servidor;
        private string usuario;
        private string clave;
        private bool seguridad;
        private static Conexion conn;

        //constructor

        private Conexion()
        {
            this.BaseDatos = "dbsistema";
            this.Servidor = "LAPTOP-HP-FRANK\\SQLEXPRESS";
            this.usuario = "sa";
            this.clave = "";
            this.seguridad = true;
        }

        //crear metodo para establecer conexion a la BD

        public SqlConnection CrearConexion()
        {
            SqlConnection Cadena = new SqlConnection();

            try
            {
                Cadena.ConnectionString = "Server =" + this.Servidor + "; Database=" + this.BaseDatos + ";";
                if(this.seguridad) 
                {
                    Cadena.ConnectionString += "Integrated Security = SSPI";
                }
                else
                {
                    Cadena.ConnectionString += "User ID=" + this.usuario + "; password=" + this.clave;
                }
            }
            catch (Exception ex)
            {
                Cadena = null;
                throw ex;
            }
            return Cadena;
        }

        //metodo para obtener la instancia de la conexion

        public static Conexion getInstancia()
        {
            //Si no hay una conexion abierta abrimos la conexion
            if (conn == null)
            {
                conn = new Conexion();
            }
            return conn;
        }
    }
}
