using Sistema.Entidad;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DUsuario
    {
        public async Task<DataTable> LoginAsync(string email, string clave)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_login", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@email", SqlDbType.VarChar).Value = email;
                Comando.Parameters.Add("@clave", SqlDbType.VarChar).Value = clave;

                await sqlConnection.OpenAsync();

                Resultado = await Comando.ExecuteReaderAsync();
                Tabla.Load(Resultado);

                return Tabla;
            }
            catch
            {
                throw;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }

        public async Task<DataTable> ListarAsync()
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_listar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                await sqlConnection.OpenAsync();

                Resultado = await Comando.ExecuteReaderAsync();
                Tabla.Load(Resultado);

                return Tabla;
            }
            catch
            {
                throw;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }

        public async Task<DataTable> BuscarAsync(string valor)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_buscar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

                await sqlConnection.OpenAsync();

                Resultado = await Comando.ExecuteReaderAsync();
                Tabla.Load(Resultado);

                return Tabla;
            }
            catch
            {
                throw;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }

        public async Task<string> InsertarAsync(Usuario usuario)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_insertar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idrol", SqlDbType.Int).Value = usuario.IdRol;
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = usuario.Nombre;
                Comando.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = usuario.TipoDocumento;
                Comando.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = usuario.NumDocumento;
                Comando.Parameters.Add("@direccion", SqlDbType.VarChar).Value = usuario.Direccion;
                Comando.Parameters.Add("@telefono", SqlDbType.VarChar).Value = usuario.Telefono;
                Comando.Parameters.Add("@email", SqlDbType.VarChar).Value = usuario.Email;
                Comando.Parameters.Add("@clave", SqlDbType.VarChar).Value = usuario.Clave;
                Comando.Parameters.Add("@estado", SqlDbType.Bit).Value = usuario.Estado;

                await sqlConnection.OpenAsync();

                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo insertar el usuario";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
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

        public async Task<string> ActualizarAsync(Usuario usuario)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_actualizar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = usuario.IdUsuario;
                Comando.Parameters.Add("@idrol", SqlDbType.Int).Value = usuario.IdRol;
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = usuario.Nombre;
                Comando.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = usuario.TipoDocumento;
                Comando.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = usuario.NumDocumento;
                Comando.Parameters.Add("@direccion", SqlDbType.VarChar).Value = usuario.Direccion;
                Comando.Parameters.Add("@telefono", SqlDbType.VarChar).Value = usuario.Telefono;
                Comando.Parameters.Add("@email", SqlDbType.VarChar).Value = usuario.Email;
                Comando.Parameters.Add("@clave", SqlDbType.VarChar).Value = usuario.Clave;

                await sqlConnection.OpenAsync();

                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo actualizar el usuario";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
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

        public async Task<string> EliminarAsync(int idUsuario)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_eliminar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = idUsuario;

                await sqlConnection.OpenAsync();

                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo eliminar el usuario";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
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

        public async Task<string> DesactivarAsync(int idUsuario)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_desactivar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = idUsuario;

                await sqlConnection.OpenAsync();

                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo desactivar el usuario";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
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

        public async Task<string> ActivarAsync(int idUsuario)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_activar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = idUsuario;

                await sqlConnection.OpenAsync();

                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo activar el usuario";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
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

        public async Task<string> ExisteAsync(string valor)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_existe", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

                SqlParameter parametroExiste = new SqlParameter();
                parametroExiste.ParameterName = "@existe";
                parametroExiste.SqlDbType = SqlDbType.Bit;
                parametroExiste.Direction = ParameterDirection.Output;

                Comando.Parameters.Add(parametroExiste);

                await sqlConnection.OpenAsync();

                await Comando.ExecuteNonQueryAsync();

                Respuesta = Convert.ToBoolean(parametroExiste.Value) ? "1" : "0";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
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

        public async Task<DataTable> RolListarAsync()
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("rol_listar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                await sqlConnection.OpenAsync();

                Resultado = await Comando.ExecuteReaderAsync();
                Tabla.Load(Resultado);

                return Tabla;
            }
            catch
            {
                throw;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }

        public async Task<DataTable> BuscarEmailRecuperacionAsync(string email)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_buscar_email_recuperacion", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@email", SqlDbType.VarChar).Value = email;

                await sqlConnection.OpenAsync();

                Resultado = await Comando.ExecuteReaderAsync();
                Tabla.Load(Resultado);

                return Tabla;
            }
            catch
            {
                throw;
            }
            finally
            {
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }

        public async Task<string> GuardarCodigoRecuperacionAsync(string email, string codigo)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_guardar_codigo_recuperacion", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@email", SqlDbType.VarChar).Value = email;
                Comando.Parameters.Add("@codigo", SqlDbType.VarChar).Value = codigo;

                await sqlConnection.OpenAsync();

                await Comando.ExecuteNonQueryAsync();

                Respuesta = "OK";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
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

        public async Task<string> RestablecerClaveAsync(string email, string codigo, string nuevaClave)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("usuario_restablecer_clave", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@email", SqlDbType.VarChar).Value = email;
                Comando.Parameters.Add("@codigo", SqlDbType.VarChar).Value = codigo;
                Comando.Parameters.Add("@nueva_clave", SqlDbType.VarChar).Value = nuevaClave;

                await sqlConnection.OpenAsync();

                await Comando.ExecuteNonQueryAsync();

                Respuesta = "OK";
            }
            catch (Exception ex)
            {
                Respuesta = ex.Message;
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
    }
}