using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmPrincipal : Form
    {
        private int childFormNumber = 0;
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        public string Rol { get; set; }
        public string Nombre { get; set; }
        public bool Estado { get; set; }

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private async void ShowNewForm(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private async void OpenFile(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private async void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private async void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            this.Close();
        }

        private async void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
        }

        private async void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
        }

        private async void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
        }

        private async void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            //ToolStrip.Visible = ToolBarToolStripMenuItem.Checked;

        }

        private async void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            // statusStrip.Visible = statusBarToolStripMenuItem.Checked;
        }

        private async void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            LayoutMdi(MdiLayout.Cascade);
        }

        private async void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            LayoutMdi(MdiLayout.TileVertical);
        }

        private async void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private async void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private async void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private async void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;

        }

        private async void aToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            //crear una instancia del formilario a mostrar
            FrmCategoria formulario = new FrmCategoria();
            //debemos asignaer un padre o contenedor
            formulario.MdiParent = this;
            //msotramos el formulario
            formulario.Show();
        }

        private async void articulosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            //crear una instancia del formilario a mostrar
            FrmArticulo formulario = new FrmArticulo();
            //debemos asignaer un padre o contenedor
            formulario.MdiParent = this;
            //msotramos el formulario
            formulario.Show();
        }

        private async void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            DialogResult respuesta = MessageBox.Show("seguro que deseas salir del sistema", "Confirmar salida", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (respuesta == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private async void FrmPrincipal_Load(object sender, EventArgs e)
        {
            await Task.CompletedTask;
            MessageBox.Show($"Bienvenido  al Sistema de Vetas {Nombre}", "Sistema de Ventas", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            //trabajar los accesos
            if (Rol == "Administrador")
            {
                almacenToolStripMenuItem.Enabled = true;
                ingresosToolStripMenuItem.Enabled = true;
                ventasToolStripMenuItem.Enabled = true;
                accesosToolStripMenuItem.Enabled = true;
                consultasToolStripMenuItem.Enabled = true;

            }
            else if (Rol == "Vendedor")
            {
                almacenToolStripMenuItem.Enabled = true;
                ingresosToolStripMenuItem.Enabled = true;
                ventasToolStripMenuItem.Enabled = true;
                accesosToolStripMenuItem.Enabled = true;
                consultasToolStripMenuItem.Enabled = true;

            }
            else if (Rol == "Almacen")
            {
                almacenToolStripMenuItem.Enabled = true;
                ingresosToolStripMenuItem1.Enabled = true;
                ventasToolStripMenuItem.Enabled = true;
                accesosToolStripMenuItem.Enabled = true;
                consultasToolStripMenuItem.Enabled = true;
            }
            else
            {
                almacenToolStripMenuItem.Enabled = false;
                ingresosToolStripMenuItem.Enabled = false;
                ventasToolStripMenuItem.Enabled = false;
                accesosToolStripMenuItem.Enabled = false;
                consultasToolStripMenuItem.Enabled = false;
            }
        }

        private async void FrmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            await Task.CompletedTask;
            Application.Exit();

        }
    }
}