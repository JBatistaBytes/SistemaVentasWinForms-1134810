using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NArticulo
    {
        // Listar los artículos
        public static async Task<DataTable> ListarAsync()
        {
            DArticulos datos = new DArticulos();
            return await datos.ListarAsync();
        }

        // Buscar o filtrar artículos
        public static async Task<DataTable> BuscarAsync(string valor)
        {
            DArticulos datos = new DArticulos();
            return await datos.BuscarAsync(valor);
        }

        public static async Task<DataTable> BuscarCodigoAsync(string valor)
        {
            DArticulos datos = new DArticulos();
            return await datos.BuscarCodigoAsync(valor);
        }

        public static async Task<DataTable> BuscarVentaAsync(string valor)
        {
            DArticulos datos = new DArticulos();
            return await datos.BuscarVentaAsync(valor);
        }

        public static async Task<DataTable> BuscarCodigoVentaAsync(string valor)
        {
            DArticulos datos = new DArticulos();
            return await datos.BuscarCodigoVentaAsync(valor);
        }

        // Insertar un nuevo artículo
        public static async Task<string> InsertarAsync(
            int idCategoria,
            string codigo,
            string nombre,
            decimal precioVenta,
            int stock,
            string descripcion,
            string imagen)
        {
            DArticulos datos = new DArticulos();

            string existe = await datos.ExisteAsync(nombre);

            if (existe.Equals("1"))
            {
                return "Ya existe un artículo con ese nombre";
            }

            Articulo articulo = new Articulo()
            {
                IdCategoria = idCategoria,
                Codigo = codigo,
                Nombre = nombre,
                PrecioVenta = precioVenta,
                Stock = stock,
                Descripcion = descripcion,
                Imagen = imagen
            };

            return await datos.InsertarAsync(articulo);
        }

        // Actualizar un artículo
        public static async Task<string> ActualizarAsync(
            int id,
            int idCategoria,
            string codigo,
            string nombreAnterior,
            string nombre,
            decimal precioVenta,
            int stock,
            string descripcion,
            string imagen)
        {
            DArticulos datos = new DArticulos();

            Articulo articulo = new Articulo()
            {
                IdArticulo = id,
                IdCategoria = idCategoria,
                Codigo = codigo,
                Nombre = nombre,
                PrecioVenta = precioVenta,
                Stock = stock,
                Descripcion = descripcion,
                Imagen = imagen
            };

            bool cambioNombre = !nombreAnterior.Equals(
                nombre,
                StringComparison.OrdinalIgnoreCase
            );

            if (cambioNombre)
            {
                string existe = await datos.ExisteAsync(nombre);

                if (existe.Equals("1"))
                {
                    return "Ya existe un artículo con ese nombre";
                }
            }

            return await datos.ActualizarAsync(articulo);
        }

        // Eliminar un artículo
        public static async Task<string> EliminarAsync(int idArticulo)
        {
            DArticulos datos = new DArticulos();
            return await datos.EliminarAsync(idArticulo);
        }

        // Activar un artículo
        public static async Task<string> ActivarAsync(int idArticulo)
        {
            DArticulos datos = new DArticulos();
            return await datos.ActivarAsync(idArticulo);
        }

        // Desactivar un artículo
        public static async Task<string> DesactivarAsync(int idArticulo)
        {
            DArticulos datos = new DArticulos();
            return await datos.DesactivarAsync(idArticulo);
        }

        // Cargar las categorías activas
        public static async Task<DataTable> CargarCategoriasAsync()
        {
            DArticulos datos = new DArticulos();
            return await datos.CargarCategoriasAsync();
        }
    }
}