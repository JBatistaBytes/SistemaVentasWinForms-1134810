using Sistema.Entidad;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DVenta
    {
        public async Task<DataTable> ListarAsync()
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("venta_listar", sqlConnection);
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

                SqlCommand Comando = new SqlCommand("venta_buscar", sqlConnection);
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

        public async Task<DataTable> ListarDetalleAsync(int idVenta)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("venta_listar_detalle", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idventa", SqlDbType.Int).Value = idVenta;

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

        public async Task<string> InsertarAsync(Venta venta, DataTable detalle)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("venta_insertar", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = venta.IdUsuario;
                Comando.Parameters.Add("@idcliente", SqlDbType.Int).Value = venta.IdCliente;
                Comando.Parameters.Add("@tipo_comprobante", SqlDbType.VarChar).Value = venta.TipoComprobante;

                Comando.Parameters.Add("@serie_comprobante", SqlDbType.VarChar).Value =
                    string.IsNullOrWhiteSpace(venta.SerieComprobante)
                    ? (object)DBNull.Value
                    : venta.SerieComprobante;

                Comando.Parameters.Add("@num_comprobante", SqlDbType.VarChar).Value = venta.NumComprobante;

                SqlParameter parametroImpuesto = new SqlParameter("@impuesto", SqlDbType.Decimal);
                parametroImpuesto.Precision = 4;
                parametroImpuesto.Scale = 2;
                parametroImpuesto.Value = venta.Impuesto;
                Comando.Parameters.Add(parametroImpuesto);

                SqlParameter parametroTotal = new SqlParameter("@total", SqlDbType.Decimal);
                parametroTotal.Precision = 11;
                parametroTotal.Scale = 2;
                parametroTotal.Value = venta.Total;
                Comando.Parameters.Add(parametroTotal);

                SqlParameter parametroDetalle = new SqlParameter();
                parametroDetalle.ParameterName = "@detalle";
                parametroDetalle.SqlDbType = SqlDbType.Structured;
                parametroDetalle.TypeName = "type_detalle_venta";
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

        public async Task<string> AnularAsync(int idVenta)
        {
            string Respuesta = "";
            SqlConnection sqlConnection = new SqlConnection();

            try
            {
                sqlConnection = Conexion.ObtenerInstancia().CrearConexion();

                SqlCommand Comando = new SqlCommand("venta_anular", sqlConnection);
                Comando.CommandType = CommandType.StoredProcedure;

                Comando.Parameters.Add("@idventa", SqlDbType.Int).Value = idVenta;

                await sqlConnection.OpenAsync();

                await Comando.ExecuteNonQueryAsync();

                Respuesta = "OK";

                //Respuesta = await Comando.ExecuteNonQueryAsync() >= 1 ? "OK" : "No se pudo anular la venta";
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