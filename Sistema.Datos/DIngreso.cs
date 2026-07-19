using Sistema.Entidad;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DIngreso
    {
        public async Task<DataTable> ListarAsync()
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("ingreso_listar", sqlConnection);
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

                SqlCommand Comando = new SqlCommand("ingreso_buscar", sqlConnection);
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

        public async Task<DataTable> ListarDetalleAsync(int idIngreso)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("ingreso_listar_detalle", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idingreso", SqlDbType.Int).Value = idIngreso;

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

        public async Task<string> InsertarAsync(Ingreso ingreso, DataTable detalle)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("ingreso_insertar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = ingreso.IdUsuario;
                Comando.Parameters.Add("@idproveedor", SqlDbType.Int).Value = ingreso.IdProveedor;
                Comando.Parameters.Add("@tipo_comprobante", SqlDbType.VarChar).Value = ingreso.TipoComprobante;

                Comando.Parameters.Add("@serie_comprobante", SqlDbType.VarChar).Value =
                    string.IsNullOrWhiteSpace(ingreso.SerieComprobante)
                    ? (object)DBNull.Value
                    : ingreso.SerieComprobante;

                Comando.Parameters.Add("@num_comprobante", SqlDbType.VarChar).Value = ingreso.NumComprobante;
                Comando.Parameters.Add("@impuesto", SqlDbType.Decimal).Value = ingreso.Impuesto;
                Comando.Parameters.Add("@total", SqlDbType.Decimal).Value = ingreso.Total;

                SqlParameter parametroDetalle = new SqlParameter();
                parametroDetalle.ParameterName = "@detalle";
                parametroDetalle.SqlDbType = SqlDbType.Structured;
                parametroDetalle.TypeName = "types_detalle_ingreso";
                parametroDetalle.Value = detalle;

                Comando.Parameters.Add(parametroDetalle);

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

        public async Task<string> AnularAsync(int idIngreso)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("ingreso_anular", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idingreso", SqlDbType.Int).Value = idIngreso;

                await sqlConnection.OpenAsync();

                Respuesta = await Comando.ExecuteNonQueryAsync() >= 1 ? "OK" : "No se pudo anular el ingreso";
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