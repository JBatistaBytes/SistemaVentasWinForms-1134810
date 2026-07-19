using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class Dashboard : Form
    {
        
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        public string Rol { get; set; }
        public string Nombre { get; set; }
        public bool Estado { get; set; }

        public Dashboard()
        {
            InitializeComponent();

        }

        private async Task AbrirFormulario(Form frmHijo)
        {
            await Task.CompletedTask;

            // Verificar si ya existe un formulario del mismo tipo abierto
            foreach (Control control in PnlPrincipal.Controls)
            {
                if (control.GetType() == frmHijo.GetType())
                {
                    control.BringToFront();
                    frmHijo.Dispose();
                    return;
                }
            }

            // Si hay otro formulario diferente abierto, cerrarlo y quitarlo
            foreach (Control control in PnlPrincipal.Controls)
            {
                if (control is Form formularioAbierto)
                {
                    formularioAbierto.Close();
                    formularioAbierto.Dispose();
                }
            }

            PnlPrincipal.Controls.Clear();

            // Configurar el nuevo formulario
            frmHijo.TopLevel = false;
            frmHijo.FormBorderStyle = FormBorderStyle.None;
            frmHijo.Dock = DockStyle.Fill;

            PnlPrincipal.Controls.Add(frmHijo);
            PnlPrincipal.Tag = frmHijo;

            frmHijo.Show();
            frmHijo.BringToFront();
            BtnCerrar.BringToFront();
            BtnMinimizar.BringToFront();
            BtnMaximizar.BringToFront();
            BtnRestaurar.BringToFront();

            /*
             * if (this.PnlPrincipal.Controls.Count > 0)
            {
                this.PnlPrincipal.Controls.RemoveAt(0);
            }
            Form fh = frmHijo as Form;
            fh.TopLevel = false;// es para evitar que bloque el contenedor principal
            fh.Dock = DockStyle.Fill;
            this.PnlPrincipal.Controls.Add(fh);
            this.PnlPrincipal.Tag = fh;
            fh.Show();
            */
        }

        private async void BtnCategoria_Click(object sender, EventArgs e)
        {
            await AbrirFormulario(new FrmCategoria()); //hay que eliminar los bordes color white smoke
            // hay que poner las condiciones que dependiendo que usuario sea se
            // habiliten las funciones correspondiente al rol
        }

        private async void button7_Click(object sender, EventArgs e)
        {
            await AbrirFormulario(new FrmArticulo());
        }

        private async void BtnUsuario_Click(object sender, EventArgs e)
        {
            await AbrirFormulario(new FrmUsuario());
        }

        private async void BtnIngresos_Click(object sender, EventArgs e)
        {
            await AbrirFormulario(new FrmIngresos());
        }

        private async void BtnProveedores_Click(object sender, EventArgs e)
        {
            await AbrirFormulario(new FrmProvedores());
        }

        private async void BtnVentas_Click(object sender, EventArgs e)
        {
            await AbrirFormulario(new FrmVenta());
        }
        private void AplicarPermisos()
        {
            // Posiciones del menú
            int y = 262;
            int separacion = 55;
            Point boton1 = new Point(20, y);
            Point boton2 = new Point(20, y + separacion);
            Point boton3 = new Point(20, y + separacion * 2);
            Point boton4 = new Point(20, y + separacion * 3);
            Point boton5 = new Point(20, y + separacion * 4);
            Point boton6 = new Point(20, y + separacion * 5);
            Point boton7 = new Point(20, y + separacion * 6);

            // Primero bloquear y ocultar todo
            BtnCategoria.Enabled = false;
            BtnArticulo.Enabled = false;
            BtnIngresos.Enabled = false;
            BtnVentas.Enabled = false;
            BtnUsuario.Enabled = false;
            BtnCliente.Enabled = false;
            BtnProveedores.Enabled = false;

            BtnCategoria.Visible = false;
            BtnArticulo.Visible = false;
            BtnIngresos.Visible = false;
            BtnVentas.Visible = false;
            BtnUsuario.Visible = false;
            BtnCliente.Visible = false;
            BtnProveedores.Visible = false;
            Roles.Visible = false;

            if (Rol == "Administrador")
            {
                BtnCategoria.Enabled = true;
                BtnArticulo.Enabled = true;
                BtnIngresos.Enabled = true;
                BtnVentas.Enabled = true;
                BtnUsuario.Enabled = true;
                BtnCliente.Enabled = true;
                BtnProveedores.Enabled = true;

                BtnCategoria.Visible = true;
                BtnArticulo.Visible = true;
                BtnIngresos.Visible = true;
                BtnVentas.Visible = true;
                BtnUsuario.Visible = true;
                BtnCliente.Visible = true;
                BtnProveedores.Visible = true;
                Roles.Visible = true;

                BtnCategoria.Location = boton1;
                BtnArticulo.Location = boton2;
                BtnIngresos.Location = boton3;
                BtnVentas.Location = boton4;
                BtnUsuario.Location = boton5;
                BtnCliente.Location = boton6;
                BtnProveedores.Location = boton7;
            }
            else if (Rol == "Vendedor")
            {
                BtnArticulo.Enabled = true;
                BtnVentas.Enabled = true;
                BtnCliente.Enabled = true;

                BtnArticulo.Visible = true;
                BtnVentas.Visible = true;
                BtnCliente.Visible = true;

                BtnArticulo.Location = boton1;
                BtnVentas.Location = boton2;
                BtnCliente.Location = boton3;
            }
            else if (Rol == "Almacen" || Rol == "Gestor de almacen" || Rol == "Gestor de almacén")
            {
                BtnCategoria.Enabled = true;
                BtnArticulo.Enabled = true;
                BtnIngresos.Enabled = true;
                BtnProveedores.Enabled = true;

                BtnCategoria.Visible = true;
                BtnArticulo.Visible = true;
                BtnIngresos.Visible = true;
                BtnProveedores.Visible = true;

                BtnCategoria.Location = boton1;
                BtnArticulo.Location = boton2;
                BtnIngresos.Location = boton3;
                BtnProveedores.Location = boton4;
            }
            else
            {
                MessageBox.Show(
                    "El rol del usuario no tiene permisos asignados.",
                    "Permisos del sistema",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private async void Dashboard_Load(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            BtnRestaurar.Visible = false;
            BtnMaximizar.Visible = true;
            AplicarPermisos();
            MessageBox.Show($"Bienvenido  al Sistema de Vetas {Nombre}", "Sistema de Ventas", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            LblNombreUsuario.Text = ($"Saludos, \n {Nombre}");
            
        }

        private async void BtnCliente_Click(object sender, EventArgs e)
        {
            await AbrirFormulario(new FrmClientes());

        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //Vamos a crear dos varibles para almacnar las coordenadas del formulario
        int LX, LY;

        private async void BtnMaximizar_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;

            LX = Location.X;
            LY = Location.Y;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;
            BtnRestaurar.Visible = true;
            BtnMaximizar.Visible = false;
        }


        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private static extern int RelaseCapture();

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private static extern void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        private async void BtnMinimizar_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;

            this.WindowState = FormWindowState.Minimized;
        }

        private async void Dashboard_MouseDown(object sender, MouseEventArgs e)
        {
            await Task.CompletedTask;

            RelaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private async void PnlPrincipal_MouseDown(object sender, MouseEventArgs e)
        {
            await Task.CompletedTask;

            RelaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private async void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            await Task.CompletedTask;

            RelaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private async void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            await Task.CompletedTask;

            RelaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private async void PnlPrincipal_Paint(object sender, PaintEventArgs e)
        {
            await Task.CompletedTask;

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await AbrirFormulario(new FrmRol());
        }

        private async void BtnRestaurar_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;

            this.Size = new Size(1693, 885);
            Location = new Point(LX, LY);
            BtnRestaurar.Visible = false;
            BtnMaximizar.Visible = true;
        }

    }
}