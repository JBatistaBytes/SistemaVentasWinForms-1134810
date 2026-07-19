using Sistema.Negocios;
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
    public partial class FrmRol : Form
    {

        public FrmRol()
        {
            InitializeComponent();

            this.Load -= FrmRol_Load;
            this.Load += FrmRol_Load;

        }

        private void MensajeError(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Sistema de Ventas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private void Formato()
        {
            DgvListado.ReadOnly = true;
            DgvListado.AllowUserToAddRows = false;
            DgvListado.AllowUserToDeleteRows = false;
            DgvListado.AllowUserToOrderColumns = true;
            DgvListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvListado.MultiSelect = false;

            if (DgvListado.Columns.Contains("idrol"))
            {
                DgvListado.Columns["idrol"].Visible = false;
            }

            if (DgvListado.Columns.Contains("nombre"))
            {
                DgvListado.Columns["nombre"].Width = 180;
                DgvListado.Columns["nombre"].HeaderText = "Nombre";
            }

            if (DgvListado.Columns.Contains("descripcion"))
            {
                DgvListado.Columns["descripcion"].Width = 260;
                DgvListado.Columns["descripcion"].HeaderText = "Descripción";
            }

            if (DgvListado.Columns.Contains("estado"))
            {
                DgvListado.Columns["estado"].Width = 100;
                DgvListado.Columns["estado"].HeaderText = "Estado";
            }
        }

        private async Task Listar()
        {
            try
            {
                DgvListado.DataSource = await NUsuario.RolListarAsync();
                Formato();
                LblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async void FrmRol_Load(object sender, EventArgs e)
        {
            await Listar();
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LblTotal_Click(object sender, EventArgs e)
        {

        }
    }
}


