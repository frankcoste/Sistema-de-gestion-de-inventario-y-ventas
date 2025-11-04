using Sistema.Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DArticulos
    {
        public DataTable Listar()
        {
            SqlDataReader Resultado;

            DataTable Tabla = new DataTable();
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("articulo_listar", sqlConn);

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
                SqlCommand comando = new SqlCommand("articulo_buscar", sqlConn);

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

                SqlCommand comando = new SqlCommand("articulo_existe", sqlConn);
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
        public string Insertar(Articulo obj)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("articulo_insertar", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@idcategoria", SqlDbType.VarChar).Value = obj.idCategoria;
                comando.Parameters.Add("@codigo", SqlDbType.VarChar).Value = obj.Codigo;
                comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = obj.Nombre;
                comando.Parameters.Add("@precio_venta", SqlDbType.Decimal).Value = obj.PrecioVenta;
                comando.Parameters.Add("@stock", SqlDbType.Int).Value = obj.Stock;
                comando.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion;
                comando.Parameters.Add("@imagen", SqlDbType.VarChar).Value = obj.Imagen;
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
        public string Actualizar(Articulo obj)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("articulo_actualizar", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@idarticulo", SqlDbType.Int).Value = obj.idArticulo;
                comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = obj.idCategoria;
                comando.Parameters.Add("@codigo", SqlDbType.VarChar).Value = obj.Codigo;
                comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = obj.Nombre;
                comando.Parameters.Add("@precio_venta", SqlDbType.Decimal).Value = obj.PrecioVenta;
                comando.Parameters.Add("@stock", SqlDbType.Int).Value = obj.Stock;
                comando.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion;
                comando.Parameters.Add("@imagen", SqlDbType.VarChar).Value = obj.Imagen;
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
                SqlCommand comando = new SqlCommand("articulo_eliminar", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idarticulo", SqlDbType.Int).Value = id;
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
                SqlCommand comando = new SqlCommand("articulo_activar", sqlConn);

                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idarticulo", SqlDbType.Int).Value = id;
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
                SqlCommand comando = new SqlCommand("articulo_desactivar", sqlConn);

                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idarticulo", SqlDbType.Int).Value = id;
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
        public DataTable ListarCategorias()
        {
            SqlDataReader Resultado;

            DataTable Tabla = new DataTable();
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("listar_categoria", sqlConn);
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
        public DataTable BuscarCodigo(string valor)
        {
            SqlDataReader Resultado;

            DataTable Tabla = new DataTable();
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("articulo_buscar_codigo", sqlConn);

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
    }
}
