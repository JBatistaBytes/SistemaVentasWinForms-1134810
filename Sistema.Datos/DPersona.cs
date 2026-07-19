using Sistema.Entidad;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DPersona
    {
        public async Task<DataTable> ListarAsync()
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("persona_listar", sqlConnection);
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

        public async Task<DataTable> ListarProveedoresAsync()
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("persona_listar_proveedores", sqlConnection);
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

        public async Task<DataTable> ListarClientesAsync()
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("persona_listar_clientes", sqlConnection);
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

                SqlCommand Comando = new SqlCommand("persona_buscar", sqlConnection);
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

        public async Task<DataTable> BuscarProveedoresAsync(string valor)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("persona_buscar_proveedores", sqlConnection);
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

        public async Task<DataTable> BuscarClientesAsync(string valor)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("persona_buscar_clientes", sqlConnection);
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

        public async Task<string> InsertarAsync(Persona persona)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("persona_insertar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@tipo_persona", SqlDbType.VarChar).Value = persona.TipoPersona;
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = persona.Nombre;
                Comando.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = persona.TipoDocumento;
                Comando.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = persona.NumDocumento;
                Comando.Parameters.Add("@direccion", SqlDbType.VarChar).Value = persona.Direccion;
                Comando.Parameters.Add("@telefono", SqlDbType.VarChar).Value = persona.Telefono;
                Comando.Parameters.Add("@email", SqlDbType.VarChar).Value = persona.Email;

                await sqlConnection.OpenAsync();

                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo insertar la persona";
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

        public async Task<string> ActualizarAsync(Persona persona)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("persona_actualizar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idpersona", SqlDbType.Int).Value = persona.IdPersona;
                Comando.Parameters.Add("@tipo_persona", SqlDbType.VarChar).Value = persona.TipoPersona;
                Comando.Parameters.Add("@nombre", SqlDbType.VarChar).Value = persona.Nombre;
                Comando.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = persona.TipoDocumento;
                Comando.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = persona.NumDocumento;
                Comando.Parameters.Add("@direccion", SqlDbType.VarChar).Value = persona.Direccion;
                Comando.Parameters.Add("@telefono", SqlDbType.VarChar).Value = persona.Telefono;
                Comando.Parameters.Add("@email", SqlDbType.VarChar).Value = persona.Email;

                await sqlConnection.OpenAsync();

                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo actualizar la persona";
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

        public async Task<string> EliminarAsync(int idPersona)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("persona_eliminar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idpersona", SqlDbType.Int).Value = idPersona;

                await sqlConnection.OpenAsync();

                Respuesta = await Comando.ExecuteNonQueryAsync() == 1 ? "OK" : "No se pudo eliminar la persona";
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

                SqlCommand Comando = new SqlCommand("persona_existe", sqlConnection);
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
    }
}