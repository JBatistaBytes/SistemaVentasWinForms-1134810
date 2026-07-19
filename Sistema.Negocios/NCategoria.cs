using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NCategoria
    {
        // Listar las categorías
        public static async Task<DataTable> ListarAsync()
        {
            DCategoria datos = new DCategoria();
            return await datos.ListarAsync();
        }

        // Buscar o filtrar categorías
        public static async Task<DataTable> BuscarAsync(string valor)
        {
            DCategoria datos = new DCategoria();
            return await datos.BuscarAsync(valor);
        }

        // Insertar una nueva categoría
        public static async Task<string> InsertarAsync(
            string nombre,
            string descripcion)
        {
            DCategoria datos = new DCategoria();

            string existe = await datos.ExisteAsync(nombre);

            if (existe == "1")
            {
                return "Ya existe una categoría con ese nombre";
            }

            Categoria categoria = new Categoria()
            {
                Nombre = nombre,
                Descripcion = descripcion
            };

            return await datos.InsertarAsync(categoria);
        }

        // Actualizar una categoría
        public static async Task<string> ActualizarAsync(
            int id,
            string nombreAnterior,
            string nombre,
            string descripcion)
        {
            DCategoria datos = new DCategoria();

            Categoria categoria = new Categoria()
            {
                IdCategoria = id,
                Nombre = nombre,
                Descripcion = descripcion
            };

            bool cambioNombre = !string.Equals(
                nombreAnterior,
                nombre,
                StringComparison.OrdinalIgnoreCase
            );

            if (cambioNombre)
            {
                string existe = await datos.ExisteAsync(nombre);

                if (existe == "1")
                {
                    return "Ya existe una categoría con ese nombre";
                }
            }

            return await datos.ActualizarAsync(categoria);
        }

        // Eliminar una categoría
        public static async Task<string> EliminarAsync(int id)
        {
            DCategoria datos = new DCategoria();
            return await datos.EliminarAsync(id);
        }

        // Activar una categoría
        public static async Task<string> ActivarAsync(int id)
        {
            DCategoria datos = new DCategoria();
            return await datos.ActivarAsync(id);
        }

        // Desactivar una categoría
        public static async Task<string> DesactivarAsync(int id)
        {
            DCategoria datos = new DCategoria();
            return await datos.DesactivarAsync(id);
        }

        // Seleccionar categorías
        public static async Task<DataTable> CategoriaSeleccionarAsync()
        {
            DCategoria datos = new DCategoria();
            return await datos.CategoriaSeleccionarAsync();
        }
    }
}