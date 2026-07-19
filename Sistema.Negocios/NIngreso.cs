using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NIngreso
    {
        public static async Task<DataTable> ListarAsync()
        {
            DIngreso datos = new DIngreso();
            return await datos.ListarAsync();
        }

        public static async Task<DataTable> BuscarAsync(string valor)
        {
            DIngreso datos = new DIngreso();
            return await datos.BuscarAsync(valor);
        }

        public static async Task<DataTable> ListarDetalleAsync(int idIngreso)
        {
            DIngreso datos = new DIngreso();
            return await datos.ListarDetalleAsync(idIngreso);
        }

        public static async Task<string> InsertarAsync(
            int idUsuario,
            int idProveedor,
            string tipoComprobante,
            string serieComprobante,
            string numComprobante,
            decimal impuesto,
            decimal total,
            DataTable detalle)
        {
            DIngreso datos = new DIngreso();

            if (idUsuario <= 0)
            {
                return "Debe seleccionar un usuario válido";
            }

            if (idProveedor <= 0)
            {
                return "Debe seleccionar un proveedor válido";
            }

            if (string.IsNullOrWhiteSpace(tipoComprobante))
            {
                return "Debe seleccionar el tipo de comprobante";
            }

            if (string.IsNullOrWhiteSpace(numComprobante))
            {
                return "Debe ingresar el número de comprobante";
            }

            if (detalle == null || detalle.Rows.Count == 0)
            {
                return "Debe agregar al menos un artículo al detalle";
            }

            if (total <= 0)
            {
                return "El total del ingreso debe ser mayor que cero";
            }

            Ingreso ingreso = new Ingreso()
            {
                IdUsuario = idUsuario,
                IdProveedor = idProveedor,
                TipoComprobante = tipoComprobante,
                SerieComprobante = serieComprobante,
                NumComprobante = numComprobante,
                Impuesto = impuesto,
                Total = total
            };

            return await datos.InsertarAsync(ingreso, detalle);
        }

        public static async Task<string> AnularAsync(int idIngreso)
        {
            DIngreso datos = new DIngreso();

            if (idIngreso <= 0)
            {
                return "Debe seleccionar un ingreso válido";
            }

            return await datos.AnularAsync(idIngreso);
        }
    }
}