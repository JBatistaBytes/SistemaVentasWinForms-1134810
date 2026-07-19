using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NPersona
    {
        public static async Task<DataTable> ListarAsync()
        {
            DPersona datos = new DPersona();
            return await datos.ListarAsync();
        }

        public static async Task<DataTable> ListarProveedoresAsync()
        {
            DPersona datos = new DPersona();
            return await datos.ListarProveedoresAsync();
        }

        public static async Task<DataTable> ListarClientesAsync()
        {
            DPersona datos = new DPersona();
            return await datos.ListarClientesAsync();
        }

        public static async Task<DataTable> BuscarAsync(string valor)
        {
            DPersona datos = new DPersona();
            return await datos.BuscarAsync(valor);
        }

        public static async Task<DataTable> BuscarProveedoresAsync(string valor)
        {
            DPersona datos = new DPersona();
            return await datos.BuscarProveedoresAsync(valor);
        }

        public static async Task<DataTable> BuscarClientesAsync(string valor)
        {
            DPersona datos = new DPersona();
            return await datos.BuscarClientesAsync(valor);
        }

        public static async Task<string> InsertarAsync(
            string tipoPersona, string nombre, string tipoDocumento, string numDocumento,
            string direccion, string telefono, string email)
        {
            DPersona datos = new DPersona();

            string existe = await datos.ExisteAsync(nombre);

            if (existe.Equals("1"))
            {
                return "Ya existe una persona con ese nombre";
            }
            else
            {
                Persona persona = new Persona()
                {
                    TipoPersona = tipoPersona, Nombre = nombre, TipoDocumento = tipoDocumento,
                    NumDocumento = numDocumento, Direccion = direccion, Telefono = telefono,Email = email
                };

                return await datos.InsertarAsync(persona);
            }
        }

        public static async Task<string> InsertarProveedorAsync(
            string nombre, string tipoDocumento, string numDocumento,
            string direccion, string telefono, string email)
        {
            return await InsertarAsync(
                "Proveedor", nombre, tipoDocumento,
                numDocumento, direccion, telefono, email
            );
        }

        public static async Task<string> InsertarClienteAsync(
            string nombre, string tipoDocumento, string numDocumento,
            string direccion, string telefono, string email)
        {
            return await InsertarAsync(
                "Cliente", nombre, tipoDocumento,
                numDocumento, direccion, telefono, email
            );
        }

        public static async Task<string> ActualizarAsync(
            int idPersona, string tipoPersona, string nombreAnterior, string nombre,
            string tipoDocumento, string numDocumento, string direccion, string telefono, string email)
        {
            DPersona datos = new DPersona();
            Persona persona = new Persona();

            if (nombreAnterior.Equals(nombre, StringComparison.OrdinalIgnoreCase))
            {
                persona.IdPersona = idPersona;
                persona.TipoPersona = tipoPersona;
                persona.Nombre = nombre;
                persona.TipoDocumento = tipoDocumento;
                persona.NumDocumento = numDocumento;
                persona.Direccion = direccion;
                persona.Telefono = telefono;
                persona.Email = email;

                return await datos.ActualizarAsync(persona);
            }
            else
            {
                string existe = await datos.ExisteAsync(nombre);

                if (existe.Equals("1"))
                {
                    return "Ya existe una persona con ese nombre";
                }
                else
                {
                    persona.IdPersona = idPersona;
                    persona.TipoPersona = tipoPersona;
                    persona.Nombre = nombre;
                    persona.TipoDocumento = tipoDocumento;
                    persona.NumDocumento = numDocumento;
                    persona.Direccion = direccion;
                    persona.Telefono = telefono;
                    persona.Email = email;

                    return await datos.ActualizarAsync(persona);
                }
            }
        }

        public static async Task<string> ActualizarProveedorAsync(
            int idPersona, string nombreAnterior, string nombre, string tipoDocumento,
            string numDocumento, string direccion, string telefono, string email)
        {
            return await ActualizarAsync(
                idPersona, "Proveedor", nombreAnterior, nombre, tipoDocumento,
                numDocumento, direccion, telefono, email
            );
        }

        public static async Task<string> ActualizarClienteAsync(
            int idPersona, string nombreAnterior, string nombre, string tipoDocumento,
            string numDocumento, string direccion, string telefono, string email)
        {
            return await ActualizarAsync(
                idPersona, "Cliente", nombreAnterior, nombre,
                tipoDocumento, numDocumento, direccion, telefono,email
            );
        }

        public static async Task<string> EliminarAsync(int idPersona)
        {
            DPersona datos = new DPersona();
            return await datos.EliminarAsync(idPersona);
        }
    }
}