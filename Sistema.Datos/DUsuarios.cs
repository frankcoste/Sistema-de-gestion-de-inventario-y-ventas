using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistema.Entidad;

namespace Sistema.Datos
{
    public class DUsuarios
    {
        public DataTable Login(string email, string clave)
        {
            SqlDataReader Resultado;

            DataTable Tabla = new DataTable();
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("usuario_login", sqlConn);

                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@email", SqlDbType.VarChar).Value = email;
                comando.Parameters.Add("@clave", SqlDbType.VarChar).Value = clave;
                sqlConn.Open();
                Resultado = comando.ExecuteReader();
                Tabla.Load(Resultado);
                return Tabla;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                {
                    sqlConn.Close();
                }
            }
        }
        public DataTable Listar()
        {
            SqlDataReader Resultado;

            DataTable Tabla = new DataTable();
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("usuario_listar", sqlConn);

                comando.CommandType = CommandType.StoredProcedure;

                sqlConn.Open();
                Resultado = comando.ExecuteReader();
                Tabla.Load(Resultado);
                return Tabla;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                {
                    sqlConn.Close();
                }
            }
        }
        public DataTable Buscar(string valor)
        {
            SqlDataReader Resultado;

            DataTable Tabla = new DataTable();
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("usuario_buscar", sqlConn);

                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

                sqlConn.Open();
                Resultado = comando.ExecuteReader();
                Tabla.Load(Resultado);
                return Tabla;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                {
                    sqlConn.Close();
                }
            }
        }
        public string Existe(string valor)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();

                SqlCommand comando = new SqlCommand("usuario_existe", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

                SqlParameter parExiste = new SqlParameter();

                parExiste.ParameterName = "@existe";
                parExiste.SqlDbType = SqlDbType.Int;
                parExiste.Direction = ParameterDirection.Output;
                comando.Parameters.Add(parExiste);
                sqlConn.Open();

                comando.ExecuteNonQuery();

                Respuesta = Convert.ToString(parExiste.Value);
            }
            catch (Exception ex)
            {

                Respuesta = ex.Message;
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                {
                    sqlConn.Close();
                }
            }
            return Respuesta;
        }
        public string Insertar(Usuario obj)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("usuario_insertar", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@idrol", SqlDbType.Int).Value = obj.IdRol;
                comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = obj.Nombre;
                comando.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = obj.TipoDocumento;
                comando.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = obj.NumeroDocumento;
                comando.Parameters.Add("@direccion", SqlDbType.VarChar).Value = obj.Direccion;
                comando.Parameters.Add("@telefono", SqlDbType.VarChar).Value = obj.Telefono;
                comando.Parameters.Add("@email", SqlDbType.VarChar).Value = obj.Email;
                comando.Parameters.Add("@clave", SqlDbType.VarChar).Value = obj.Clave;
                sqlConn.Open();

                Respuesta = comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo insertar el Registro";
            }
            catch (Exception ex)
            {

                Respuesta = ex.Message;
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                {
                    sqlConn.Close();
                }
            }
            return Respuesta;
        }
        public string Actualizar(Usuario obj)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("usuario_actualizar", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = obj.IdRol;
                comando.Parameters.Add("@idrol", SqlDbType.Int).Value = obj.IdRol;
                comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = obj.Nombre;
                comando.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = obj.TipoDocumento;
                comando.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = obj.NumeroDocumento;
                comando.Parameters.Add("@direccion", SqlDbType.VarChar).Value = obj.Direccion;
                comando.Parameters.Add("@telefono", SqlDbType.VarChar).Value = obj.Telefono;
                comando.Parameters.Add("@email", SqlDbType.VarChar).Value = obj.Email;
                comando.Parameters.Add("@clave", SqlDbType.VarChar).Value = obj.Clave;
                sqlConn.Open();

                Respuesta = comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo actualizar el Registro";
            }
            catch (Exception ex)
            {

                Respuesta = ex.Message;
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                {
                    sqlConn.Close();
                }
            }
            return Respuesta;
        }
        public string Eliminar(int id)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("usuario_eliminar", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = id;
                sqlConn.Open();

                Respuesta = comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo eliminar el Registro";
            }
            catch (Exception ex)
            {

                Respuesta = ex.Message;
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                {
                    sqlConn.Close();
                }
            }
            return Respuesta;
        }
        public string Activar(int id)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();
            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("usuario_activar", sqlConn);

                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = id;
                sqlConn.Open();

                Respuesta = comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo activar el Registro";
            }
            catch (Exception ex)
            {

                Respuesta = ex.Message;
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                {
                    sqlConn.Close();
                }
            }
            return Respuesta;
        }
        public string Desactivar(int id)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();
            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("usuario_desactivar", sqlConn);

                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = id;
                sqlConn.Open();

                Respuesta = comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo desactivar el Registro";
            }
            catch (Exception ex)
            {

                Respuesta = ex.Message;
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                {
                    sqlConn.Close();
                }
            }
            return Respuesta;
        }

    }
}
