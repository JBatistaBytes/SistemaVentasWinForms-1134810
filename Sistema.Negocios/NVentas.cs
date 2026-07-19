using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NVenta
    {
        public static async Task<DataTable> ListarAsync()
        {
            DVenta datos = new DVenta();
            return await datos.ListarAsync();
        }

        public static async Task<DataTable> BuscarAsync(string valor)
        {
            DVenta datos = new DVenta();
            return await datos.BuscarAsync(valor);
        }

        public static async Task<DataTable> ListarDetalleAsync(int idVenta)
        {
            DVenta datos = new DVenta();
            return await datos.ListarDetalleAsync(idVenta);
        }

        public static async Task<string> InsertarAsync(
    int idUsuario,
    int idCliente,
    string tipoComprobante,
    string serieComprobante,
    string numComprobante,
    decimal impuesto,
    decimal total,
    DataTable detalle)
        {
            DVenta datos = new DVenta();

            if (idUsuario <= 0)
            {
                return "Debe seleccionar un usuario válido";
            }

            if (idCliente <= 0)
            {
                return "Debe seleccionar un cliente válido";
            }

            if (string.IsNullOrWhiteSpace(tipoComprobante))
            {
                return "Debe seleccionar el tipo de comprobante";
            }

            if (string.IsNullOrWhiteSpace(numComprobante))
            {
                return "Debe ingresar el número del comprobante";
            }

            if (detalle == null || detalle.Rows.Count == 0)
            {
                return "Debe agregar al menos un artículo a la venta";
            }

            foreach (DataRow fila in detalle.Rows)
            {
                int idArticulo = Convert.ToInt32(fila["idarticulo"]);
                int cantidad = Convert.ToInt32(fila["cantidad"]);
                decimal precio = Convert.ToDecimal(fila["precio"]);
                decimal descuento = Convert.ToDecimal(fila["descuento"]);

                if (idArticulo <= 0)
                {
                    return "Hay un artículo inválido en el detalle";
                }

                if (cantidad <= 0)
                {
                    return "La cantidad debe ser mayor que cero";
                }

                if (precio <= 0)
                {
                    return "El precio debe ser mayor que cero";
                }

                if (descuento < 0)
                {
                    return "El descuento no puede ser negativo";
                }

                if (descuento > precio * cantidad)
                {
                    return "El descuento no puede ser mayor al importe del artículo";
                }
            }

            Venta venta = new Venta();

            venta.IdUsuario = idUsuario;
            venta.IdCliente = idCliente;
            venta.TipoComprobante = tipoComprobante;
            venta.SerieComprobante = serieComprobante;
            venta.NumComprobante = numComprobante;
            venta.Impuesto = impuesto;
            venta.Total = total;

            return await datos.InsertarAsync(venta, detalle);
        }

        public static async Task<string> AnularAsync(int idVenta)
        {
            DVenta datos = new DVenta();

            if (idVenta <= 0)
            {
                return "Debe seleccionar una venta válida";
            }

            return await datos.AnularAsync(idVenta);
        }
    }
}