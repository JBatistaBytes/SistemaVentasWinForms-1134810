using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NUsuario
    {
        public static async Task<DataTable> LoginAsync(string email, string clave)
        {
            DUsuario datos = new DUsuario();
            return await datos.LoginAsync(email, clave);
        }

        public static async Task<DataTable> ListarAsync()
        {
            DUsuario datos = new DUsuario();
            return await datos.ListarAsync();
        }

        public static async Task<DataTable> BuscarAsync(string valor)
        {
            DUsuario datos = new DUsuario();
            return await datos.BuscarAsync(valor);
        }

        public static async Task<string> InsertarAsync(int idRol, string nombre, string tipoDocumento,
            string numDocumento, string direccion, string telefono, string email, string clave)
        {
            DUsuario datos = new DUsuario();

            string existe = await datos.ExisteAsync(email);

            if (existe.Equals("1"))
            {
                return "Ya existe un usuario con ese email";
            }
            else
            {
                Usuario usuario = new Usuario()
                {
                    IdRol = idRol,
                    Nombre = nombre,
                    TipoDocumento = tipoDocumento,
                    NumDocumento = numDocumento,
                    Direccion = direccion,
                    Telefono = telefono,
                    Email = email,
                    Clave = clave
                };

                return await datos.InsertarAsync(usuario);
            }
        }

        public static async Task<string> ActualizarAsync(int idUsuario, int idRol, string nombre,
            string tipoDocumento, string numDocumento, string direccion,
            string telefono, string emailAnterior, string email, string clave)
        {
            DUsuario datos = new DUsuario();
            Usuario usuario = new Usuario();

            if (emailAnterior.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                usuario.IdUsuario = idUsuario;
                usuario.IdRol = idRol;
                usuario.Nombre = nombre;
                usuario.TipoDocumento = tipoDocumento;
                usuario.NumDocumento = numDocumento;
                usuario.Direccion = direccion;
                usuario.Telefono = telefono;
                usuario.Email = email;
                usuario.Clave = clave;

                return await datos.ActualizarAsync(usuario);
            }
            else
            {
                string existe = await datos.ExisteAsync(email);

                if (existe.Equals("1"))
                {
                    return "Ya existe un usuario con ese email";
                }
                else
                {
                    usuario.IdUsuario = idUsuario;
                    usuario.IdRol = idRol;
                    usuario.Nombre = nombre;
                    usuario.TipoDocumento = tipoDocumento;
                    usuario.NumDocumento = numDocumento;
                    usuario.Direccion = direccion;
                    usuario.Telefono = telefono;
                    usuario.Email = email;
                    usuario.Clave = clave;

                    return await datos.ActualizarAsync(usuario);
                }
            }
        }

        public static async Task<string> EliminarAsync(int idUsuario)
        {
            DUsuario datos = new DUsuario();
            return await datos.EliminarAsync(idUsuario);
        }

        public static async Task<string> DesactivarAsync(int idUsuario)
        {
            DUsuario datos = new DUsuario();
            return await datos.DesactivarAsync(idUsuario);
        }

        public static async Task<string> ActivarAsync(int idUsuario)
        {
            DUsuario datos = new DUsuario();
            return await datos.ActivarAsync(idUsuario);
        }

        public static async Task<DataTable> RolListarAsync()
        {
            DUsuario datos = new DUsuario();
            return await datos.RolListarAsync();
        }

        public static async Task<DataTable> CargarRolesAsync()
        {
            DUsuario datos = new DUsuario();
            return await datos.RolListarAsync();
        }

        public static async Task<string> EnviarCodigoRecuperacionAsync(string email)
        {
            DUsuario datos = new DUsuario();

            if (string.IsNullOrWhiteSpace(email))
            {
                return "Debe ingresar el correo electrónico.";
            }

            DataTable tabla = await datos.BuscarEmailRecuperacionAsync(email.Trim());

            if (tabla.Rows.Count == 0)
            {
                return "No existe un usuario activo con ese correo.";
            }

            string codigo = GenerarCodigo();

            string respuesta = await datos.GuardarCodigoRecuperacionAsync(email.Trim(), codigo);

            if (respuesta != "OK")
            {
                return respuesta;
            }

            string respuestaCorreo = await CorreoService.EnviarCodigoRecuperacionAsync(email.Trim(), codigo);

            if (respuestaCorreo != "OK")
            {
                return respuestaCorreo;
            }

            return "OK";
        }

        public static async Task<string> RestablecerClaveAsync(string email, string codigo, string nuevaClave, string confirmarClave)
        {
            DUsuario datos = new DUsuario();

            if (string.IsNullOrWhiteSpace(email))
            {
                return "Debe ingresar el correo electrónico.";
            }

            if (string.IsNullOrWhiteSpace(codigo))
            {
                return "Debe ingresar el código de recuperación.";
            }

            if (string.IsNullOrWhiteSpace(nuevaClave))
            {
                return "Debe ingresar la nueva contraseña.";
            }

            if (nuevaClave.Length < 6)
            {
                return "La contraseña debe tener al menos 6 caracteres.";
            }

            if (nuevaClave != confirmarClave)
            {
                return "Las contraseñas no coinciden.";
            }

            return await datos.RestablecerClaveAsync(email.Trim(), codigo.Trim(), nuevaClave.Trim());
        }

        private static string GenerarCodigo()
        {
            byte[] bytes = new byte[4];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            int numero = Math.Abs(BitConverter.ToInt32(bytes, 0));
            int codigo = (numero % 900000) + 100000;

            return codigo.ToString();
        }
    }
}