using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Sistema.Entidad;

namespace Sistema.Datos
{
    public class DCategorias
    {
        //Listar categorias

        public DataTable Listar()
        {
            SqlDataReader Resultado;

            DataTable Tabla = new DataTable();
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("categoria_listar", sqlConn);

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

        //Metodo para buscar una categoria 

        public DataTable Buscar(string valor)
        {
            SqlDataReader Resultado;

            DataTable Tabla = new DataTable();
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("categoria_buscar", sqlConn);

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

        //Metodo para determinar si una categoria existe

        public string Existe(string valor)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();

                SqlCommand comando = new SqlCommand("categoria_existe", sqlConn);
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

        //Insertar una categoria

        public string Insertar(Categoria obj)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("categoria_insertar", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = obj.Nombre;
                comando.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion;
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

        //Metodo para actualizar una cateoria

        public string Actualizar(Categoria obj)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("categoria_actualizar", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = obj.idCategoria;
                comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = obj.Nombre;
                comando.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion;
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

        //Metodo para eliminar una categoria

        public string Eliminar(int id)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();

            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("categoria_eliminar", sqlConn);
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = id;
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

        //Activar y desactivar una categoria

        public string Activar(int id)
        {
            string Respuesta = "";
            SqlConnection sqlConn = new SqlConnection();
            try
            {
                sqlConn = Conexion.getInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("categoria_activar", sqlConn);

                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = id;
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
                SqlCommand comando = new SqlCommand("categoria_desactivar", sqlConn);

                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = id;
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

