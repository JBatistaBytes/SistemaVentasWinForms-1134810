using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class Conexion
    {
        private string Base; //Nombre de base de datos
        private string Servidor; //Ruta del servidor
        private string Usuario; //User name
        private string Clave; //contrasena
        private bool Seguridad; // Controlar si nos conectamos Standar Security o Trusted Connection
        private static Conexion Conn = null;

        private Conexion()
        {
            this.Base = "IDS341_DesarrolloSoftwareII26_T2";
            this.Servidor = "Dell-G15\\SQLEXPRESS";
            this.Usuario = "sa";
            this.Clave = "";
            this.Seguridad = true;
        }

        //metodo que cree la cadena de conexion
        public SqlConnection CrearConexion()
        {
            //Crear una varible de tipo SqlConnection
            SqlConnection Cadena = new SqlConnection();

            try
            {
                //trata de crear la conexion sql
                Cadena.ConnectionString = $"Server={Servidor};Database={Base};";

                if (Seguridad)
                {
                    //Nos conectamos usando Trusted Connection
                    Cadena.ConnectionString += "Integrated security = SSPI";
                }
                else
                {
                    //Nos conectamo usando Usuario y Clave
                    Cadena.ConnectionString += $"User Id={Usuario};Password={Clave};";
                }
                return Cadena;

            }
            catch (Exception ex)
            {
                Cadena = null;
                throw ex;
            }
        }

        //metodo async para crear la conexion
        public async Task<SqlConnection> CrearConexionAsync()
        {
            return await Task.FromResult(CrearConexion());
        }

        //metodo para instanciar desde adentro la clase y el constructor
        public static Conexion ObtenerInstancia()
        {
            if (Conn == null)
            {
                Conn = new Conexion();
            }
            return Conn;

        }
    }
}