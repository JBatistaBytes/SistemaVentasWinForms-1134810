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
    public partial class FrmVistaProveedores : Form
    {
        public FrmVistaProveedores()
        {
            InitializeComponent();
        }
        private void Formato()
        {
            DgvListado.MultiSelect = ChkSeleccionar.Checked;
            DgvListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvListado.ReadOnly = false;
            DgvListado.AllowUserToAddRows = false;

            AgregarColumnaSeleccionar();

            foreach (DataGridViewColumn columna in DgvListado.Columns)
            {
                columna.ReadOnly = true;
            }

            if (DgvListado.Columns.Contains("Seleccionar"))
            {
                DgvListado.Columns["Seleccionar"].ReadOnly = false;
                DgvListado.Columns["Seleccionar"].Visible = ChkSeleccionar.Checked;
                DgvListado.Columns["Seleccionar"].Width = 90;
            }

            if (DgvListado.Columns.Contains("ID"))
            {
                DgvListado.Columns["ID"].Visible = false;
            }

            if (DgvListado.Columns.Contains("Tipo_Persona"))
            {
                DgvListado.Columns["Tipo_Persona"].Visible = false;
            }

            if (DgvListado.Columns.Contains("Nombre"))
            {
                DgvListado.Columns["Nombre"].Width = 180;
                DgvListado.Columns["Nombre"].HeaderText = "Nombre";
            }

            if (DgvListado.Columns.Contains("Tipo_Documento"))
            {
                DgvListado.Columns["Tipo_Documento"].Width = 120;
                DgvListado.Columns["Tipo_Documento"].HeaderText = "Tipo Documento";
            }

            if (DgvListado.Columns.Contains("Num_Documento"))
            {
                DgvListado.Columns["Num_Documento"].Width = 140;
                DgvListado.Columns["Num_Documento"].HeaderText = "Número Documento";
            }

            if (DgvListado.Columns.Contains("Direccion"))
            {
                DgvListado.Columns["Direccion"].Width = 180;
                DgvListado.Columns["Direccion"].HeaderText = "Dirección";
            }

            if (DgvListado.Columns.Contains("Telefono"))
            {
                DgvListado.Columns["Telefono"].Width = 120;
                DgvListado.Columns["Telefono"].HeaderText = "Teléfono";
            }

            if (DgvListado.Columns.Contains("Email"))
            {
                DgvListado.Columns["Email"].Width = 180;
                DgvListado.Columns["Email"].HeaderText = "Email";
            }
        }

        private void AgregarColumnaSeleccionar()
        {
            if (!DgvListado.Columns.Contains("Seleccionar"))
            {
                DataGridViewCheckBoxColumn columnaSeleccionar = new DataGridViewCheckBoxColumn();

                columnaSeleccionar.Name = "Seleccionar";
                columnaSeleccionar.HeaderText = "Seleccionar";
                columnaSeleccionar.Width = 90;
                columnaSeleccionar.ReadOnly = false;

                DgvListado.Columns.Insert(0, columnaSeleccionar);
            }

            DgvListado.Columns["Seleccionar"].Visible = ChkSeleccionar.Checked;
        }

        private async Task Listar()
        {
            try
            {
                DgvListado.DataSource = await NPersona.ListarProveedoresAsync();
                Formato();
                LblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
                //Limpiar();
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async Task Buscar()
        {
            try
            {
                DgvListado.DataSource = await NPersona.BuscarProveedoresAsync(TxtBuscar.Text.Trim());
                Formato();
                LblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }
        private async void FrmVistaProveedores_Load(object sender, EventArgs e)
        {
            await this.Listar();
        }

        private void MensajeOk(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Sistema de Ventas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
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

        private async void BtnBuscar_Click(object sender, EventArgs e)
        {
            await this.Buscar();
        }

        private void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                //Limpiar();
                //BtnGuardar.Visible = false;
                //BtnActualizar.Visible = true;

                DataGridViewRow fila = DgvListado.Rows[e.RowIndex];

                Variables.IdProveedor = Convert.ToInt32(fila.Cells["ID"].Value);
                Variables.NombreProveedor = Convert.ToString(fila.Cells["Nombre"].Value);
                this.Close();

                //TxtNombre.Text = Convert.ToString(fila.Cells["Nombre"].Value);                
                //ComboBoxTipoDocumento.Text = Convert.ToString(fila.Cells["Tipo_Documento"].Value);
                //TxtNumDocumento.Text = Convert.ToString(fila.Cells["Num_Documento"].Value);
                //TxtDireccion.Text = Convert.ToString(fila.Cells["Direccion"].Value);
                //TxtTelefono.Text = Convert.ToString(fila.Cells["Telefono"].Value);
                //TxtEmail.Text = Convert.ToString(fila.Cells["Email"].Value);
                //TabPrincipal.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }

        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}