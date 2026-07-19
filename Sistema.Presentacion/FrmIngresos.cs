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
    public partial class FrmIngresos : Form
    {
        //Crear el DtDetalle para llenar el detalle de un ingreso
        private DataTable DtDetalle = new DataTable();

        public FrmIngresos()
        {
            InitializeComponent();
        }

        private void Limpiar()
        {
            TxtBuscar.Clear();
            TxtBuscarArticulo.Clear();
            TxtIdProveedor.Clear();
            TxtNombreProveedor.Clear();
            TxtSerieCompobrante.Clear();
            TxtNumCompobrante.Clear();
            DtDetalle.Clear();
            TxtSubTotal.Text = "0.00";
            TxtTotalImpuesto.Text = "0.00";
            TxtTotal.Text = "0.00";

            DgvListado.Columns[0].Visible = false;
            BtnAnular.Visible = false;
            ChkSeleccionar.Checked = false;
            PanelMostrarDetalles.Visible = false;

            TxtIdProveedor.ReadOnly = true;
            TxtNombreProveedor.ReadOnly = true;
            TxtTotal.ReadOnly = true;
            TxtSubTotal.ReadOnly = true;
            TxtTotalImpuesto.ReadOnly = true;
            TxtSubtotalMostrarDetalles.ReadOnly = true;
            TxtTotalMostrarDetalles.ReadOnly = true;
            TxtTotalImpuestoMostrarDetalles.ReadOnly = true;

        }


        //Funcion para darle formato al DataGridView
        private void Formato()
        {
            DgvListado.Columns[0].Visible = false;
            DgvListado.Columns[1].Visible = false;
            DgvListado.Columns[2].Visible = false;
            DgvListado.Columns[0].Width = 100;
            DgvListado.Columns[3].Width = 150;
            DgvListado.Columns[4].Width = 150;
            DgvListado.Columns[5].Width = 100;
            DgvListado.Columns[5].HeaderText = "Documento";
            DgvListado.Columns[6].Width = 70;
            DgvListado.Columns[6].HeaderText = "Serie";
            DgvListado.Columns[7].Width = 70;
            DgvListado.Columns[7].HeaderText = "Numero";
            DgvListado.Columns[8].Width = 100;
            DgvListado.Columns[9].Width = 80;
            DgvListado.Columns[10].Width = 100;
            DgvListado.Columns[11].Width = 90;

        }


        private void FormatoArticulos()
        {
            //DgvArticulos.Columns[1].Visible = false;
            //DgvArticulos.Columns[2].Width = 100;
            //DgvArticulos.Columns[2].HeaderText = "Categoría";
            //DgvArticulos.Columns[3].Width = 100;
            //DgvArticulos.Columns[3].HeaderText = "Código";
            //DgvArticulos.Columns[4].Width = 150;
            //DgvArticulos.Columns[5].Width = 100;
            //DgvArticulos.Columns[5].HeaderText = "Precio Venta";
            //DgvArticulos.Columns[6].Width = 60;
            //DgvArticulos.Columns[7].Width = 200;
            //DgvArticulos.Columns[7].HeaderText = "Descripción";
            //DgvArticulos.Columns[8].Width = 100;
        }

        //Metodo para mostrar un mensaje de cuando algo salga bien
        private void MensajeOk(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //Metodo para mostrar un mensaje de cuando algo salga mal
        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void CrearTabla()
        {
            this.DtDetalle.Columns.Add("idarticulo", System.Type.GetType("System.Int32"));
            this.DtDetalle.Columns.Add("codigo", System.Type.GetType("System.String"));
            this.DtDetalle.Columns.Add("articulo", System.Type.GetType("System.String"));
            this.DtDetalle.Columns.Add("cantidad", System.Type.GetType("System.Int32"));
            this.DtDetalle.Columns.Add("precio", System.Type.GetType("System.Decimal"));
            this.DtDetalle.Columns.Add("importe", System.Type.GetType("System.Decimal"));

            //Añadirlo al DGV
            DgvDetalle.DataSource = this.DtDetalle;

            //formato
            DgvDetalle.Columns[0].Visible = false;
            DgvDetalle.Columns[1].HeaderText = "CODIGO";
            DgvDetalle.Columns[1].Width = 155;
            DgvDetalle.Columns[2].HeaderText = "ARTICULO";
            DgvDetalle.Columns[2].Width = 260;
            DgvDetalle.Columns[3].HeaderText = "CANTIDAD";
            DgvDetalle.Columns[3].Width = 150;
            DgvDetalle.Columns[4].HeaderText = "PRECIO";
            DgvDetalle.Columns[4].Width = 130;
            DgvDetalle.Columns[5].HeaderText = "IMPORTE";
            DgvDetalle.Columns[5].Width = 130;

            DgvDetalle.Columns[1].ReadOnly = true;
            DgvDetalle.Columns[2].ReadOnly = true;
            DgvDetalle.Columns[4].ReadOnly = true;
            DgvDetalle.Columns[5].ReadOnly = true;

        }


        //Listar categorias
        private async Task Listar()
        {
            try
            {
                //llenar el DataGridView con el DataTable
                DgvListado.DataSource = await NIngreso.ListarAsync();
                this.Formato();
                this.Limpiar();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";

            }
            catch (Exception ex)
            {

                this.MensajeError(ex.Message);
            }
        }

        private async Task Buscar(string valor)
        {
            try
            {
                DgvListado.DataSource = await NIngreso.BuscarAsync(valor);
                this.Formato();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
                //this.Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private async void FrmIngresos_Load(object sender, EventArgs e)
        {
            await this.Listar();
            this.CrearTabla();
        }

        private void BtnBuscarProveedor_Click(object sender, EventArgs e)
        {
            FrmVistaProveedores vista = new FrmVistaProveedores();
            vista.ShowDialog();
            TxtIdProveedor.Text = Variables.IdProveedor.ToString();
            TxtNombreProveedor.Text = Variables.NombreProveedor;
        }

        private async void TxtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    DataTable Tabla = new DataTable();
                    Tabla = await NArticulo.BuscarCodigoAsync(TxtBuscarArticulo.Text.Trim());

                    if (Tabla.Rows.Count <= 0)
                    {
                        this.MensajeError("No existe un articulo con ese codigo de barras");

                    }
                    else
                    {
                        //agregar este articulo y su detalle
                        this.AgregarDetalle
                            (
                            Convert.ToInt32(Tabla.Rows[0][0]),
                            Convert.ToString(Tabla.Rows[0][1]),
                            Convert.ToString(Tabla.Rows[0][2]),
                            Convert.ToDecimal(Tabla.Rows[0][3])
                            );
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        //metodo agregar detalle de un articulo para ingreso
        private void AgregarDetalle(int IdArticulo, String Codigo, string Nombre, decimal Precio)
        {
            bool Agregar = true;
            foreach (DataRow FilaTemp in DtDetalle.Rows)
            {
                if (Convert.ToInt32(FilaTemp["idarticulo"]) == IdArticulo)
                {
                    Agregar = false;
                    this.MensajeError("El articulo ya ha sido agregado");

                }
            }

            if (Agregar)
            {
                DataRow Fila = DtDetalle.NewRow();
                Fila["idarticulo"] = IdArticulo;
                Fila["codigo"] = Codigo;
                Fila["articulo"] = Nombre;
                Fila["cantidad"] = 1;
                Fila["precio"] = Precio;
                Fila["importe"] = Precio;
                this.DtDetalle.Rows.Add(Fila);

                //Debemos calcular los totales
                this.CalcularTotales();
            }
        }

        private void CalcularTotales()
        {
            decimal Total = 0;
            decimal SubTotal = 0;

            if (DgvDetalle.Rows.Count == 0)
            {
                Total = 0;
            }
            else
            {
                foreach (DataRow item in DtDetalle.Rows)
                {
                    Total = Total + Convert.ToDecimal(item["importe"]);
                }
            }
            SubTotal = Total / (1 + Convert.ToDecimal(TxtImpuesto.Text));
            TxtTotal.Text = Total.ToString("#0.00#");
            TxtSubTotal.Text = SubTotal.ToString("#0.00#");
            TxtTotalImpuesto.Text = (Total - SubTotal).ToString("#0.00#");
        }
        private async Task Insertar()
        {
            try
            {
                string Respuesta = "";
                //Validar que los campos obligatorios esten completos
                if (TxtIdProveedor.Text == string.Empty || TxtImpuesto.Text == string.Empty || TxtNumCompobrante.Text == string.Empty)
                {
                    this.MensajeError("Falta ingresar algunos datos, serán remarcados.");
                    //ErrorIcono.SetError(TxtIdProveedor, "Seleccione un proveedor.");
                    //ErrorIcono.SetError(TxtImpuesto, "Ingrese un impuesto.");
                    //ErrorIcono.SetError(TxtNumCompobrante, "Ingrese el número del comprobante.");
                    //ErrorIcono.SetError(DgvDetalle, "Debe tener al menos un detalle.");
                }
                else
                {
                    Respuesta = await NIngreso.InsertarAsync(Variables.IdUsuario, Convert.ToInt32(TxtIdProveedor.Text),
                        comboBoxComprobante.Text.Trim(), TxtSerieCompobrante.Text.Trim(), TxtNumCompobrante.Text.Trim(),
                        Convert.ToDecimal(TxtImpuesto.Text.Trim()), Convert.ToDecimal(TxtTotal.Text.Trim()), DtDetalle);
                    if (Respuesta.Equals("OK"))
                    {
                        this.MensajeOk("Se insertó de forma correcta el registro");
                        this.Limpiar();
                        await this.Listar();
                    }
                    else
                    {
                        MensajeError(Respuesta);
                    }
                }
            }
            catch (Exception ex)
            {

                MensajeError(ex.Message);
            }
        }

        private void BtnVerArticulo_Click(object sender, EventArgs e)
        {
            Variables.TextoABuscar = TxtBuscarArticulo.Text.Trim();
            FrmMostrarArticulos frm = new FrmMostrarArticulos();
            frm.ShowDialog();

            // Solo agregar si se seleccionó un artículo válido
            if (Variables.IdArticulo > 0 && !string.IsNullOrWhiteSpace(Variables.Codigo) &&
                !string.IsNullOrWhiteSpace(Variables.Nombre) && Variables.Precio > 0)
            { this.AgregarDetalle(Variables.IdArticulo, Variables.Codigo, Variables.Nombre, Variables.Precio); }

        }

        private void DgvDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataRow Fila = (DataRow)DtDetalle.Rows[e.RowIndex];
            decimal Precio = Convert.ToDecimal(Fila["precio"]);
            int Cantidad = Convert.ToInt32(Fila["cantidad"]);
            Fila["importe"] = Precio * Cantidad;
            this.CalcularTotales();
        }

        private void DgvDetalle_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            this.CalcularTotales();
        }

        private async void BtnInsertar_Click(object sender, EventArgs e)
        {
            await this.Insertar();
            TabPrincipal.SelectedIndex = 0;
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private async void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DgvMostrarDetalles.DataSource = await NIngreso.ListarDetalleAsync(Convert.ToInt32(DgvListado.CurrentRow.Cells["ID"].Value));
                DgvMostrarDetalles.Columns[0].Width = 51;
                decimal Total, SubTotal;
                decimal Impuesto = Convert.ToDecimal(DgvListado.CurrentRow.Cells["Impuesto"].Value);
                Total = Convert.ToDecimal(DgvListado.CurrentRow.Cells["Total"].Value);
                SubTotal = Total / (1 + Impuesto);
                TxtSubtotalMostrarDetalles.Text = SubTotal.ToString("#0.00#");
                TxtTotalImpuestoMostrarDetalles.Text = (Total - SubTotal).ToString("#0.00#");
                TxtTotalMostrarDetalles.Text = Total.ToString("#0.00#");
                PanelMostrarDetalles.Visible = true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            PanelMostrarDetalles.Visible = false;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ChkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkSeleccionar.Checked)
            {
                DgvListado.Columns[0].Visible = true;
                BtnAnular.Visible = true;
            }
            else
            {
                DgvListado.Columns[0].Visible = false;
                BtnAnular.Visible = false;
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void PanelMostrarDetalles_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DgvListado.Columns[e.ColumnIndex].Name == "Seleccionar")
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)DgvListado.Rows[e.RowIndex].Cells["Seleccionar"];

                chk.Value = !Convert.ToBoolean(chk.Value);
            }
        }

        private async void BtnBuscar_Click(object sender, EventArgs e)
        {
            await Buscar(TxtBuscar.Text.Trim());
        }

        private async void BtnAnular_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult Opcion;
                Opcion = MessageBox.Show("Realmente deseas anular el(los) registro(s)?", "Sistema", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (Opcion == DialogResult.OK)
                {
                    int Codigo;
                    string Rpta = "";

                    foreach (DataGridViewRow row in DgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            Codigo = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = await NIngreso.AnularAsync(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                // Se completa el Convert.ToString que estaba cortado
                                this.MensajeOk("Se anuló el registro: " + Convert.ToString(row.Cells[1].Value));
                            }
                            else
                            {
                                this.MensajeError(Rpta);
                            }
                        }
                    }
                    await this.Listar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace);
            }

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            TabPrincipal.SelectedIndex = 0;
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void DgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}