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
    public class DCategoria
    {
        //Listar las categoria

        public async Task<DataTable> ListarAsync()
        {
            // Como devolvemos un dataTable, vamos a crear un ibjeto de este tipo
            DataTable Tabla = new DataTable();

            //necesitamos almacenar la cadena de conexion
            SqlConnection sqlConnection = new SqlConnection();

            //necesito un SqlDataReader que almacene el resultado de la consulta
            SqlDataReader Resultado;

            try
            {
                //crea la cadena de conexion
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                //Crear un comnado para enviar comando a la SQL
                SqlCommand Comando = new SqlCommand("categoria_listar", sqlConnection);

                // debemos decirle que el primer argumento es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;

                //abrir la conexion
                await sqlConnection.OpenAsync();

                //ejecutamos el comando
                Resultado = await Comando.ExecuteReaderAsync();

                // no podemos manipular un SqlDataReader lo Convertimos a un DataTeble
                Tabla.Load(Resultado);

                return Tabla;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //siempre debemos cerrar la conexion
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }

            }

        }// fin del metodo listar

        // Buscar o filtrar categoria

        public async Task<DataTable> BuscarAsync(string valor)
        {
            SqlDataReader Resultado;
            DataTable tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("categoria_buscar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

                await sqlConnection.OpenAsync();
                Resultado = await Comando.ExecuteReaderAsync();
                tabla.Load(Resultado);

                return tabla;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }

        //Insertar una Categoria
        public async Task<string> InsertarAsync(Categoria categoria)
        {
            String Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("categoria_insertar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.AddWithValue("@nombre", categoria.Nombre);
                Comando.Parameters.AddWithValue("@descripcion", categoria.Descripcion);
                await sqlConnection.OpenAsync();
                //en este caso no vamos a traer registros por ende ejecutamos una insercion
                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo insertar el Registro";
            }
            catch (Exception ex)
            {

                Respuesta = ex.Message; //COnvertimos la excepcion a un texto string
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
            return Respuesta;
        }

        //Actualizar una Categoria
        public async Task<string> ActualizarAsync(Categoria categoria)
        {
            String Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("categoria_actualizar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.AddWithValue("@idcategoria", categoria.IdCategoria);
                Comando.Parameters.AddWithValue("@nombre", categoria.Nombre);
                Comando.Parameters.AddWithValue("@descripcion", categoria.Descripcion);
                await sqlConnection.OpenAsync();
                //en este caso no vamos a traer registros por ende ejecutamos una insercion
                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo actualizar el registro";
            }
            catch (Exception ex)
            {

                Respuesta = ex.Message; //COnvertimos la excepcion a un texto string
            }
            finally
            {
                //Siempre debemos Cerrar sesion
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
            return Respuesta;
        } //Fin del Metodo actulizar

        //Eliminar una Categoria
        public async Task<string> EliminarAsync(int id)
        {
            String Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("categoria_eliminar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = id;
                await sqlConnection.OpenAsync();
                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo eliminar el registro";

            }
            catch (Exception ex)
            {
                Respuesta = ex.Message; //Convertimos la excepcion a un texto string
            }
            finally
            {
                //simpre debemos cerrar la sesion
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }

            return Respuesta;

        } //Fin del Metodo actulizar


        //Activar una categoria
        public async Task<string> ActivarAsync(int id)
        {
            String Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("categoria_activar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = id;
                await sqlConnection.OpenAsync();
                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo activar el registro";

            }
            catch (Exception ex)
            {
                Respuesta = ex.Message; //Convertimos la excepcion a un texto string
            }
            finally
            {
                //simpre debemos cerrar la sesion
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }

            return Respuesta;

        } //Fin del Metodo actulizar

        //Desactivar una categoria
        public async Task<string> DesactivarAsync(int id)
        {
            String Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("categoria_desactivar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@idcategoria", SqlDbType.Int).Value = id;
                await sqlConnection.OpenAsync();
                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo desactivar el registro";

            }
            catch (Exception ex)
            {
                Respuesta = ex.Message; //Convertimos la excepcion a un texto string
            }
            finally
            {
                //simpre debemos cerrar la sesion
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }

            return Respuesta;

        } //Fin del Metodo actulizar

        //Verificar si existe una categoria
        public async Task<string> ExisteAsync(string valor)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("categoria_existe", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.AddWithValue("@valor", valor);
                // debemos configurar el parametro de salida @existe del procedimiento almacenado
                SqlParameter existe = new SqlParameter();
                existe.ParameterName = "@existe"; //le decimos que su equvalente en el storeproc
                existe.SqlDbType = SqlDbType.Int;//le decimos que tipo de datos va a recibir
                existe.Direction = ParameterDirection.Output;//le decimos que es un parametros de salida
                Comando.Parameters.Add(existe);//agregamos el objeto al comando
                await sqlConnection.OpenAsync();
                await Comando.ExecuteNonQueryAsync();
                Respuesta = existe.Value.ToString();
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message; //Convertimos la excepcion a un texto string
            }
            finally
            {
                //simpre debemos cerrar la sesion
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }

            return Respuesta;

        } //Fin del Metodo Existe

        public async Task<DataTable> CategoriaSeleccionarAsync()
        {
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();
            SqlDataReader Resultado;

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("categoria_seleccionar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                await sqlConnection.OpenAsync();

                Resultado = await Comando.ExecuteReaderAsync();

                Tabla.Load(Resultado);

                return Tabla;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }
    }
}