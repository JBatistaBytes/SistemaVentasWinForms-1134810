using Sistema.Negocios;
using System;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();

            // Para que el placeholder de contraseña se vea como texto normal al inicio.
            TxtClave.UseSystemPasswordChar = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // Función para validar el correo y la clave
        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarLogin())
                {
                    return;
                }

                DataTable tabla = await NUsuario.LoginAsync(TxtEmail.Text.Trim(), TxtClave.Text.Trim());

                // Si no devuelve filas, el usuario no existe o la clave está mal
                if (tabla.Rows.Count == 0)
                {
                    MessageBox.Show("El email o la clave son incorrectos", "Acceso al Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                DataRow fila = tabla.Rows[0];

                // Validar si el usuario está activo
                bool estado = Convert.ToBoolean(fila["Estado"]);

                if (estado == false)
                {
                    MessageBox.Show("El usuario está desactivado. Contacte al administrador.",
                        "Acceso al Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                Dashboard formulario = new Dashboard();

                formulario.IdUsuario = Convert.ToInt32(fila["ID"]);
                formulario.IdRol = Convert.ToInt32(fila["idrol"]);
                Variables.IdUsuario = Convert.ToInt32(fila["ID"]);
                formulario.Rol = Convert.ToString(fila["RolNombre"]);
                formulario.Nombre = Convert.ToString(fila["Nombre"]);
                formulario.Estado = Convert.ToBoolean(fila["Estado"]);

                formulario.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error del sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarLogin()
        {
            if (string.IsNullOrWhiteSpace(TxtEmail.Text) || TxtEmail.Text == "Usuario")
            {
                MessageBox.Show("Debe ingresar el email del usuario",
                    "Acceso al Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                TxtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtClave.Text) || TxtClave.Text == "Contraseña")
            {
                MessageBox.Show("Debe ingresar la contraseña", "Acceso al Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                TxtClave.Focus();
                return false;
            }

            return true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private static extern int ReleaseCapture();

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private static extern void SendMessage(IntPtr hwnd, int wmsg, int wparam, int lparam);

        private void FrmLogin_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void TxtEmail_Enter(object sender, EventArgs e)
        {
            if (TxtEmail.Text == "Usuario")
            {
                TxtEmail.Clear();
                TxtEmail.ForeColor = Color.Black;
            }
        }

        private void TxtEmail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                TxtEmail.Text = "Usuario";
                TxtEmail.ForeColor = Color.DimGray;
            }
        }

        private void TxtClave_Enter(object sender, EventArgs e)
        {
            if (TxtClave.Text == "Contraseña")
            {
                TxtClave.Clear();
                TxtClave.ForeColor = Color.Black;
                TxtClave.UseSystemPasswordChar = true;
            }
        }

        private void TxtClave_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtClave.Text))
            {
                TxtClave.Text = "Contraseña";
                TxtClave.ForeColor = Color.DimGray;
                TxtClave.UseSystemPasswordChar = false;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmRecuperarContreña formulario = new FrmRecuperarContreña();

            if (!string.IsNullOrWhiteSpace(TxtEmail.Text) && TxtEmail.Text != "Usuario")
            {
                formulario.EmailInicial = TxtEmail.Text.Trim();
            }

            formulario.ShowDialog();
        }

        private void Eslogan_Click(object sender, EventArgs e)
        {

        }

        private async void FrmLogin_Load(object sender, EventArgs e)
        {
            await Task.CompletedTask;

            Eslogan.AutoSize = false;
            Eslogan.Text = "Control inteligente \npara ventas eficientes.";
            Eslogan.TextAlign = ContentAlignment.MiddleCenter;

            TxtClave.Text = "Sistemadeventa";
            TxtEmail.Text = "jeanluis2k12@gmail.com";
        }

        private void TxtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtClave_TextChanged(object sender, EventArgs e)
        {

        }
    }
}