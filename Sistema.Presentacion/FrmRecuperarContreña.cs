using Sistema.Negocios;
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmRecuperarContreña : Form
    {
        public string EmailInicial { get; set; }

        public FrmRecuperarContreña()
        {
            InitializeComponent();

            TxtNuevaClave.UseSystemPasswordChar = true;
            TxtConfirmarClave.UseSystemPasswordChar = true;

            // Conectar eventos por código para evitar que los botones no hagan nada
            this.Load -= FrmRecuperarContreña_Load;
            this.Load -= FrmRecuperarContreña_Load_1;
            this.Load += FrmRecuperarContreña_Load;

            BtnEnviarCodigo.Click -= BtnEnviarCodigo_Click;
            BtnEnviarCodigo.Click += BtnEnviarCodigo_Click;

            BtnCambiarContra.Click -= BtnCambiarContra_Click;
            BtnCambiarContra.Click -= BtnCambiarContra_Click_1;
            BtnCambiarContra.Click += BtnCambiarContra_Click;
        }

        private async void FrmRecuperarContreña_Load(object sender, EventArgs e)
        {
            await Task.CompletedTask;

            this.Text = "Recuperar contraseña";

            groupBox1.Text = "Paso 1 - Enviar código";
            groupBox2.Text = "Paso 2 - Cambiar contraseña";

            BtnEnviarCodigo.Text = "Enviar código";
            BtnCambiarContra.Text = "Cambiar contraseña";

            if (!string.IsNullOrWhiteSpace(EmailInicial))
            {
                TxtEmail.Text = EmailInicial;
            }

            TxtCodigo.Enabled = false;
            TxtNuevaClave.Enabled = false;
            TxtConfirmarClave.Enabled = false;
            BtnCambiarContra.Enabled = false;
        }

        private void MensajeOk(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Recuperación de contraseña",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void MensajeAdvertencia(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Recuperación de contraseña",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        private void MensajeError(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Recuperación de contraseña",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private bool ValidarEmail()
        {
            if (string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                MensajeAdvertencia("Debe ingresar el correo electrónico.");
                TxtEmail.Focus();
                return false;
            }

            if (!TxtEmail.Text.Contains("@") || !TxtEmail.Text.Contains("."))
            {
                MensajeAdvertencia("Debe ingresar un correo electrónico válido.");
                TxtEmail.Focus();
                return false;
            }

            return true;
        }

        private bool ValidarCambioClave()
        {
            if (string.IsNullOrWhiteSpace(TxtCodigo.Text))
            {
                MensajeAdvertencia("Debe ingresar el código de verificación.");
                TxtCodigo.Focus();
                return false;
            }

            if (TxtCodigo.Text.Trim().Length != 6)
            {
                MensajeAdvertencia("El código debe tener 6 dígitos.");
                TxtCodigo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtNuevaClave.Text))
            {
                MensajeAdvertencia("Debe ingresar la nueva contraseña.");
                TxtNuevaClave.Focus();
                return false;
            }

            if (TxtNuevaClave.Text.Trim().Length < 6)
            {
                MensajeAdvertencia("La nueva contraseña debe tener al menos 6 caracteres.");
                TxtNuevaClave.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtConfirmarClave.Text))
            {
                MensajeAdvertencia("Debe confirmar la nueva contraseña.");
                TxtConfirmarClave.Focus();
                return false;
            }

            if (TxtNuevaClave.Text.Trim() != TxtConfirmarClave.Text.Trim())
            {
                MensajeAdvertencia("Las contraseñas no coinciden.");
                TxtConfirmarClave.Focus();
                return false;
            }

            return true;
        }

        private void HabilitarCambioClave()
        {
            TxtCodigo.Enabled = true;
            TxtNuevaClave.Enabled = true;
            TxtConfirmarClave.Enabled = true;
            BtnCambiarContra.Enabled = true;

            TxtCodigo.Focus();
        }

        private async void BtnEnviarCodigo_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarEmail())
                {
                    return;
                }

                string respuesta = await NUsuario.EnviarCodigoRecuperacionAsync(TxtEmail.Text.Trim());

                if (respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                {
                    MensajeOk("Se envió un código de recuperación a su correo electrónico.");

                    HabilitarCambioClave();
                }
                else
                {
                    MensajeAdvertencia(respuesta);
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async Task CambiarClave()
        {
            try
            {
                if (!ValidarEmail())
                {
                    return;
                }

                if (!ValidarCambioClave())
                {
                    return;
                }

                string respuesta = await NUsuario.RestablecerClaveAsync(
                    TxtEmail.Text.Trim(),
                    TxtCodigo.Text.Trim(),
                    TxtNuevaClave.Text.Trim(),
                    TxtConfirmarClave.Text.Trim()
                );

                if (respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                {
                    MensajeOk("La contraseña fue restablecida correctamente.");

                    this.Close();
                }
                else
                {
                    MensajeAdvertencia(respuesta);
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async void BtnCambiarContra_Click_1(object sender, EventArgs e)
        {
            await CambiarClave();
        }

        private async void BtnCambiarContra_Click(object sender, EventArgs e)
        {
            await CambiarClave();
        }

        private async void groupBox1_Enter(object sender, EventArgs e)
        {
            await Task.CompletedTask;

        }

        private async void FrmRecuperarContreña_Load_1(object sender, EventArgs e)
        {
            await Task.CompletedTask;

        }

        private async void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            await Task.CompletedTask;

            this.Close();
        }

        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private static extern int RelaseCapture();

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private static extern void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);


        private async void FrmRecuperarContreña_MouseDown(object sender, MouseEventArgs e)
        {
            await Task.CompletedTask;

            RelaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void BtnEnviarCodigo_Click_1(object sender, EventArgs e)
        {

        }
    }
}