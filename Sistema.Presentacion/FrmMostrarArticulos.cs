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
    public partial class FrmMostrarArticulos : Form
    {
        public FrmMostrarArticulos()
        {
            InitializeComponent();
        }
        private void MensajeOk(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //Metodo para mostrar un mensaje de cuando algo salga mal
        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async Task Buscar(string valor)
        {
            try
            {
                DgvListado.DataSource = await NArticulo.BuscarVentaAsync(valor);
                this.Formato();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
            }
            catch (Exception ex)
            {
                this.MensajeError(ex.Message);
            }
        }

        private void Formato()
        {
            // Columna checkbox
            //DgvListado.Columns["Seleccionar"].Visible = false;

            // Columnas que vienen del procedimiento articulo_listar
            DgvListado.Columns["ID"].Visible = false;
            DgvListado.Columns["idcategoria"].Visible = false;
            DgvListado.Columns["Imagen"].Visible = false;

            DgvListado.Columns["Categoria"].Width = 160;
            DgvListado.Columns["Categoria"].HeaderText = "Categoría";

            DgvListado.Columns["Codigo"].Width = 120;
            DgvListado.Columns["Codigo"].HeaderText = "Código";

            DgvListado.Columns["Nombre"].Width = 220;
            DgvListado.Columns["Nombre"].HeaderText = "Nombre";

            DgvListado.Columns["Precio_Venta"].Width = 120;
            DgvListado.Columns["Precio_Venta"].HeaderText = "Precio Venta";

            DgvListado.Columns["Stock"].Width = 80;
            DgvListado.Columns["Stock"].HeaderText = "Stock";


            DgvListado.Columns["Descripcion"].Width = 250;
            DgvListado.Columns["Descripcion"].HeaderText = "Descripción";

            DgvListado.Columns["Estado"].Width = 80;
            DgvListado.Columns["Estado"].HeaderText = "Estado";
            DgvListado.Columns["Estado"].Visible = true;
        }
        private async void FrmMostrarArticulos_Load(object sender, EventArgs e)
        {
            TxtBuscar.Text = Variables.TextoABuscar.Trim();
            try
            {
                DgvListado.DataSource = await NArticulo.BuscarVentaAsync(TxtBuscar.Text);
                this.Formato();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
            }
            catch (Exception ex)
            {
                this.MensajeError(ex.Message);
            }
        }

        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void BtnBuscar_Click(object sender, EventArgs e)
        {
            await this.Buscar(TxtBuscar.Text);

        }

        private void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Variables.IdArticulo = Convert.ToInt32(DgvListado.CurrentRow.Cells["ID"].Value);
            Variables.Codigo = Convert.ToString(DgvListado.CurrentRow.Cells["Codigo"].Value);
            Variables.Nombre = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);
            Variables.Descripcion = Convert.ToString(DgvListado.CurrentRow.Cells["Descripcion"].Value);
            Variables.Precio = Convert.ToDecimal(DgvListado.CurrentRow.Cells["Precio_Venta"].Value);
            Variables.Stock = Convert.ToInt32(DgvListado.CurrentRow.Cells["Stock"].Value);
            this.Close();
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}