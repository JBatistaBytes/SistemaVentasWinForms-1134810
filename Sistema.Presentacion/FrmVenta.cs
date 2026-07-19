using Sistema.Negocios;
using System;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmVenta : Form
    {
        // Crear el DtDetalle para llenar el detalle de una venta
        private DataTable DtDetalle = new DataTable();

        public FrmVenta()
        {
            InitializeComponent();

            this.Load -= FrmVenta_Load;
            this.Load += FrmVenta_Load;

            BtnBuscar.Click -= BtnBuscar_Click;
            BtnBuscar.Click += BtnBuscar_Click;

            BtnAnular.Click -= BtnAnular_Click;
            BtnAnular.Click += BtnAnular_Click;

            BtnInsertar.Click -= BtnInsertar_Click;
            BtnInsertar.Click += BtnInsertar_Click;

            BtnCancelar.Click -= BtnCancelar_Click;
            BtnCancelar.Click += BtnCancelar_Click;

            BtnCerrar.Click -= BtnCerrar_Click;
            BtnCerrar.Click += BtnCerrar_Click;

            ChkSeleccionar.CheckedChanged -= ChkSeleccionar_CheckedChanged;
            ChkSeleccionar.CheckedChanged += ChkSeleccionar_CheckedChanged;

            DgvListado.CellContentClick -= DgvListado_CellContentClick;
            DgvListado.CellContentClick += DgvListado_CellContentClick;

            DgvListado.CellDoubleClick -= DgvListado_CellDoubleClick;
            DgvListado.CellDoubleClick += DgvListado_CellDoubleClick;

            DgvDetalle.CellEndEdit -= DgvDetalle_CellEndEdit;
            DgvDetalle.CellEndEdit += DgvDetalle_CellEndEdit;

            DgvDetalle.RowsRemoved -= DgvDetalle_RowsRemoved;
            DgvDetalle.RowsRemoved += DgvDetalle_RowsRemoved;

            TxtBuscarArticulo.KeyDown -= TxtBuscarArticulo_KeyDown;
            TxtBuscarArticulo.KeyDown += TxtBuscarArticulo_KeyDown;

            BtnBuscarCliente.Click -= BtnBuscarCliente_Click_1;
            BtnBuscarCliente.Click += BtnBuscarCliente_Click_1;

            BtnVerArticulo.Click -= BtnVerArticulo_Click_1;
            BtnVerArticulo.Click += BtnVerArticulo_Click_1;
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

        private decimal ConvertirDecimal(string valor)
        {
            if (decimal.TryParse(valor, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal resultado))
            {
                return resultado;
            }

            if (decimal.TryParse(valor, NumberStyles.Any, CultureInfo.InvariantCulture, out resultado))
            {
                return resultado;
            }

            return 0;
        }

        private void Limpiar()
        {
            TxtBuscar.Clear();
            TxtBuscarArticulo.Clear();

            TxtIdCliente.Clear();
            TxtNombreCliente.Clear();

            TxtSerieCompobrante.Clear();
            TxtNumCompobrante.Clear();

            DtDetalle.Clear();

            TxtSubTotal.Text = "0.00";
            TxtTotalImpuesto.Text = "0.00";
            TxtTotal.Text = "0.00";

            TxtSubtotalMostrarDetalles.Text = "0.00";
            TxtTotalImpuestoMostrarDetalles.Text = "0.00";
            TxtTotalMostrarDetalles.Text = "0.00";

            BtnAnular.Visible = false;
            PanelMostrarDetalles.Visible = false;

            TxtIdCliente.ReadOnly = true;
            TxtNombreCliente.ReadOnly = true;

            TxtTotal.ReadOnly = true;
            TxtSubTotal.ReadOnly = true;
            TxtTotalImpuesto.ReadOnly = true;

            TxtSubtotalMostrarDetalles.ReadOnly = true;
            TxtTotalMostrarDetalles.ReadOnly = true;
            TxtTotalImpuestoMostrarDetalles.ReadOnly = true;

            if (comboBoxComprobante.Items.Count > 0)
            {
                comboBoxComprobante.SelectedIndex = 0;
            }

            if (string.IsNullOrWhiteSpace(TxtImpuesto.Text))
            {
                TxtImpuesto.Text = "0.18";
            }

            if (DgvListado.Columns.Contains("Seleccionar"))
            {
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    row.Cells["Seleccionar"].Value = false;
                }

                DgvListado.Columns["Seleccionar"].Visible = false;
            }

            ChkSeleccionar.Checked = false;
        }

        private void Formato()
        {
            if (DgvListado.Columns.Count == 0)
            {
                return;
            }

            DgvListado.ReadOnly = false;
            DgvListado.AllowUserToAddRows = false;
            DgvListado.AllowUserToDeleteRows = false;
            DgvListado.AllowUserToOrderColumns = true;
            DgvListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvListado.MultiSelect = false;

            foreach (DataGridViewColumn columna in DgvListado.Columns)
            {
                columna.ReadOnly = true;
            }

            if (DgvListado.Columns.Contains("Seleccionar"))
            {
                DgvListado.Columns["Seleccionar"].Visible = ChkSeleccionar.Checked;
                DgvListado.Columns["Seleccionar"].ReadOnly = false;
                DgvListado.Columns["Seleccionar"].Width = 90;
            }

            if (DgvListado.Columns.Contains("ID"))
            {
                DgvListado.Columns["ID"].Visible = false;
            }

            if (DgvListado.Columns.Contains("idusuario"))
            {
                DgvListado.Columns["idusuario"].Visible = false;
            }

            if (DgvListado.Columns.Contains("Usuario"))
            {
                DgvListado.Columns["Usuario"].Width = 150;
                DgvListado.Columns["Usuario"].HeaderText = "Usuario";
            }

            if (DgvListado.Columns.Contains("Cliente"))
            {
                DgvListado.Columns["Cliente"].Width = 165;
                DgvListado.Columns["Cliente"].HeaderText = "Cliente";
            }

            if (DgvListado.Columns.Contains("Tipo_Comprobante"))
            {
                DgvListado.Columns["Tipo_Comprobante"].Width = 105;
                DgvListado.Columns["Tipo_Comprobante"].HeaderText = "Documento";
            }

            if (DgvListado.Columns.Contains("Serie"))
            {
                DgvListado.Columns["Serie"].Width = 70;
                DgvListado.Columns["Serie"].HeaderText = "Serie";
            }

            if (DgvListado.Columns.Contains("Numero"))
            {
                DgvListado.Columns["Numero"].Width = 80;
                DgvListado.Columns["Numero"].HeaderText = "Número";
            }

            if (DgvListado.Columns.Contains("Fecha"))
            {
                DgvListado.Columns["Fecha"].Width = 100;
                DgvListado.Columns["Fecha"].HeaderText = "Fecha";
            }

            if (DgvListado.Columns.Contains("Impuesto"))
            {
                DgvListado.Columns["Impuesto"].Width = 85;
                DgvListado.Columns["Impuesto"].HeaderText = "Impuesto";
                DgvListado.Columns["Impuesto"].DefaultCellStyle.Format = "N2";
            }

            if (DgvListado.Columns.Contains("Total"))
            {
                DgvListado.Columns["Total"].Width = 65;
                DgvListado.Columns["Total"].HeaderText = "Total";
                DgvListado.Columns["Total"].DefaultCellStyle.Format = "N2";
            }

            if (DgvListado.Columns.Contains("Estado"))
            {
                DgvListado.Columns["Estado"].Width = 90;
                DgvListado.Columns["Estado"].HeaderText = "Estado";
            }
        }

        private void FormatoMostrarDetalles()
        {
            DgvMostrarDetalles.AllowUserToAddRows = false;
            DgvMostrarDetalles.AllowUserToDeleteRows = false;
            DgvMostrarDetalles.AllowUserToOrderColumns = false;
            DgvMostrarDetalles.ReadOnly = true;
            DgvMostrarDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvMostrarDetalles.MultiSelect = false;

            if (DgvMostrarDetalles.Columns.Contains("ID"))
            {
                DgvMostrarDetalles.Columns["ID"].Visible = false;
            }

            if (DgvMostrarDetalles.Columns.Contains("CODIGO"))
            {
                DgvMostrarDetalles.Columns["CODIGO"].Width = 100;
                DgvMostrarDetalles.Columns["CODIGO"].HeaderText = "Código";
            }

            if (DgvMostrarDetalles.Columns.Contains("ARTICULO"))
            {
                DgvMostrarDetalles.Columns["ARTICULO"].Width = 180;
                DgvMostrarDetalles.Columns["ARTICULO"].HeaderText = "Artículo";
            }

            if (DgvMostrarDetalles.Columns.Contains("CANTIDAD"))
            {
                DgvMostrarDetalles.Columns["CANTIDAD"].Width = 90;
                DgvMostrarDetalles.Columns["CANTIDAD"].HeaderText = "Cantidad";
            }

            if (DgvMostrarDetalles.Columns.Contains("PRECIO"))
            {
                DgvMostrarDetalles.Columns["PRECIO"].Width = 90;
                DgvMostrarDetalles.Columns["PRECIO"].HeaderText = "Precio";
                DgvMostrarDetalles.Columns["PRECIO"].DefaultCellStyle.Format = "N2";
            }

            if (DgvMostrarDetalles.Columns.Contains("DESCUENTO"))
            {
                DgvMostrarDetalles.Columns["DESCUENTO"].Width = 110;
                DgvMostrarDetalles.Columns["DESCUENTO"].HeaderText = "Descuento";
                DgvMostrarDetalles.Columns["DESCUENTO"].DefaultCellStyle.Format = "N2";
            }

            if (DgvMostrarDetalles.Columns.Contains("IMPORTE"))
            {
                DgvMostrarDetalles.Columns["IMPORTE"].Width = 110;
                DgvMostrarDetalles.Columns["IMPORTE"].HeaderText = "Importe";
                DgvMostrarDetalles.Columns["IMPORTE"].DefaultCellStyle.Format = "N2";
            }
        }

        private void CrearTabla()
        {
            DtDetalle.Columns.Clear();

            DtDetalle.Columns.Add("idarticulo", typeof(int));
            DtDetalle.Columns.Add("codigo", typeof(string));
            DtDetalle.Columns.Add("articulo", typeof(string));
            DtDetalle.Columns.Add("descripcion", typeof(string));
            DtDetalle.Columns.Add("Stock", typeof(int));
            DtDetalle.Columns.Add("cantidad", typeof(int));
            DtDetalle.Columns.Add("precio", typeof(decimal));
            DtDetalle.Columns.Add("descuento", typeof(decimal));
            DtDetalle.Columns.Add("importe", typeof(decimal));

            DgvDetalle.DataSource = DtDetalle;

            DgvDetalle.AllowUserToAddRows = false;
            DgvDetalle.AllowUserToDeleteRows = true;
            DgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            DgvDetalle.Columns["idarticulo"].Visible = false;

            DgvDetalle.Columns["codigo"].HeaderText = "CÓDIGO";
            DgvDetalle.Columns["codigo"].Width = 85;

            DgvDetalle.Columns["articulo"].HeaderText = "ARTÍCULO";
            DgvDetalle.Columns["articulo"].Width = 140;

            DgvDetalle.Columns["descripcion"].HeaderText = "DESCRIPCIÓN";
            DgvDetalle.Columns["descripcion"].Width = 200;

            DgvDetalle.Columns["Stock"].HeaderText = "Stock";
            DgvDetalle.Columns["Stock"].Width = 70;

            DgvDetalle.Columns["cantidad"].HeaderText = "CANTIDAD";
            DgvDetalle.Columns["cantidad"].Width = 90;

            DgvDetalle.Columns["precio"].HeaderText = "PRECIO";
            DgvDetalle.Columns["precio"].Width = 80;
            DgvDetalle.Columns["precio"].DefaultCellStyle.Format = "N2";

            DgvDetalle.Columns["descuento"].HeaderText = "DESCUENTO";
            DgvDetalle.Columns["descuento"].Width = 100;
            DgvDetalle.Columns["descuento"].DefaultCellStyle.Format = "N2";

            DgvDetalle.Columns["importe"].HeaderText = "IMPORTE";
            DgvDetalle.Columns["importe"].Width = 100;
            DgvDetalle.Columns["importe"].DefaultCellStyle.Format = "N2";

            DgvDetalle.Columns["codigo"].ReadOnly = true;
            DgvDetalle.Columns["articulo"].ReadOnly = true;
            DgvDetalle.Columns["descripcion"].ReadOnly = true;
            DgvDetalle.Columns["Stock"].ReadOnly = true;
            DgvDetalle.Columns["precio"].ReadOnly = true;
            DgvDetalle.Columns["importe"].ReadOnly = true;
        }

        private async Task Listar()
        {
            try
            {
                DgvListado.DataSource = await NVenta.ListarAsync();
                Formato();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async Task Buscar(string valor)
        {
            try
            {
                DgvListado.DataSource = await NVenta.BuscarAsync(valor);
                Formato();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void AgregarDetalle(int idArticulo, string codigo, string nombre, string descripcion, decimal precio, int Stock)
        {
            bool agregar = true;

            foreach (DataRow filaTemp in DtDetalle.Rows)
            {
                if (Convert.ToInt32(filaTemp["idarticulo"]) == idArticulo)
                {
                    agregar = false;
                    MensajeError("El artículo ya ha sido agregado");
                    break;
                }
            }

            if (agregar)
            {
                if (Stock <= 0)
                {
                    MensajeError("El artículo no tiene Stock disponible");
                    return;
                }

                DataRow fila = DtDetalle.NewRow();

                fila["idarticulo"] = idArticulo;
                fila["codigo"] = codigo;
                fila["articulo"] = nombre;
                fila["descripcion"] = descripcion;
                fila["Stock"] = Stock;
                fila["cantidad"] = 1;
                fila["precio"] = precio;
                fila["descuento"] = 0;
                fila["importe"] = precio;

                DtDetalle.Rows.Add(fila);

                CalcularTotales();
            }
        }

        private void CalcularTotales()
        {
            decimal total = 0;
            decimal subtotal = 0;

            if (DtDetalle.Rows.Count == 0)
            {
                foreach (DataRow item in DtDetalle.Rows)
                {
                    total += Convert.ToDecimal(item["importe"]);
                }
            }

            decimal impuesto = ConvertirDecimal(TxtImpuesto.Text.Trim());

            subtotal = total / (1 + impuesto);

            TxtTotal.Text = total.ToString("#0.00#");
            TxtSubTotal.Text = subtotal.ToString("#0.00#");
            TxtTotalImpuesto.Text = (total - subtotal).ToString("#0.00#");
        }

        private DataTable CrearDetalleParaGuardar()
        {
            DataTable detalleGuardar = new DataTable();

            detalleGuardar.Columns.Add("idarticulo", typeof(int));
            detalleGuardar.Columns.Add("cantidad", typeof(int));
            detalleGuardar.Columns.Add("precio", typeof(decimal));
            detalleGuardar.Columns.Add("descuento", typeof(decimal));

            foreach (DataRow fila in DtDetalle.Rows)
            {
                detalleGuardar.Rows.Add(
                    Convert.ToInt32(fila["idarticulo"]),
                    Convert.ToInt32(fila["cantidad"]),
                    Convert.ToDecimal(fila["precio"]),
                    Convert.ToDecimal(fila["descuento"])
                );
            }

            return detalleGuardar;
        }

        private async Task Insertar()
        {
            try
            {
                string respuesta = "";

                if (TxtIdCliente.Text == string.Empty ||
                    TxtImpuesto.Text == string.Empty ||
                    TxtNumCompobrante.Text == string.Empty ||
                    DtDetalle.Rows.Count == 0)
                {
                    MensajeError("Falta ingresar algunos datos obligatorios.");
                    return;
                }

                respuesta = await NVenta.InsertarAsync(
                    Variables.IdUsuario,
                    Convert.ToInt32(TxtIdCliente.Text),
                    comboBoxComprobante.Text.Trim(),
                    TxtSerieCompobrante.Text.Trim(),
                    TxtNumCompobrante.Text.Trim(),
                    ConvertirDecimal(TxtImpuesto.Text.Trim()),
                    ConvertirDecimal(TxtTotal.Text.Trim()),
                    CrearDetalleParaGuardar()
                );

                if (respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                {
                    MensajeOk("Se insertó de forma correcta el registro");
                    Limpiar();
                    await Listar();
                }
                else
                {
                    MensajeError(respuesta);
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async Task Anular()
        {
            try
            {
                DialogResult opcion = MessageBox.Show(
                    "¿Realmente deseas anular el(los) registro(s)?",
                    "Sistema",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question
                );

                if (opcion == DialogResult.OK)
                {
                    int codigo;
                    string respuesta = "";
                    bool haySeleccionados = false;

                    DgvListado.EndEdit();

                    foreach (DataGridViewRow row in DgvListado.Rows)
                    {
                        bool seleccionado = Convert.ToBoolean(row.Cells["Seleccionar"].Value ?? false);

                        if (seleccionado)
                        {
                            haySeleccionados = true;

                            codigo = Convert.ToInt32(row.Cells["ID"].Value);

                            respuesta = await NVenta.AnularAsync(codigo);

                            if (respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                            {
                                MensajeOk("Se anuló el registro: " + Convert.ToString(codigo));
                            }
                            else
                            {
                                MensajeError(respuesta);
                            }
                        }
                    }

                    if (!haySeleccionados)
                    {
                        MensajeError("Debe seleccionar al menos una venta");
                        return;
                    }

                    await Listar();
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async void FrmVenta_Load(object sender, EventArgs e)
        {
            CrearTabla();

            PanelMostrarDetalles.Visible = false;
            BtnAnular.Visible = false;

            TxtIdCliente.ReadOnly = true;
            TxtNombreCliente.ReadOnly = true;

            TxtTotal.ReadOnly = true;
            TxtSubTotal.ReadOnly = true;
            TxtTotalImpuesto.ReadOnly = true;

            TxtSubtotalMostrarDetalles.ReadOnly = true;
            TxtTotalMostrarDetalles.ReadOnly = true;
            TxtTotalImpuestoMostrarDetalles.ReadOnly = true;

            if (comboBoxComprobante.Items.Count > 0)
            {
                comboBoxComprobante.SelectedIndex = 0;
            }

            if (string.IsNullOrWhiteSpace(TxtImpuesto.Text))
            {
                TxtImpuesto.Text = "0.18";
            }

            await Listar();
        }

        private async void TxtBuscarArticulo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    DataTable tabla = await NArticulo.BuscarCodigoVentaAsync(TxtBuscarArticulo.Text.Trim());

                    if (tabla.Rows.Count <= 0)
                    {
                        MensajeError("No existe un artículo disponible con ese código de barras");
                    }
                    else
                    {
                        AgregarDetalle(
                            Convert.ToInt32(tabla.Rows[0]["idarticulo"]),
                            Convert.ToString(tabla.Rows[0]["codigo"]),
                            Convert.ToString(tabla.Rows[0]["nombre"]),
                            Convert.ToString(tabla.Rows[0]["descripcion"]),
                            Convert.ToDecimal(tabla.Rows[0]["precio_venta"]),
                            Convert.ToInt32(tabla.Rows[0]["Stock"])
                        );

                        TxtBuscarArticulo.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void DgvDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                DataRow fila = DtDetalle.Rows[e.RowIndex];

                decimal precio = Convert.ToDecimal(fila["precio"]);
                int cantidad = Convert.ToInt32(fila["cantidad"]);
                int Stock = Convert.ToInt32(fila["Stock"]);
                decimal descuento = Convert.ToDecimal(fila["descuento"]);

                if (cantidad <= 0)
                {
                    MensajeError("La cantidad debe ser mayor que cero");
                    fila["cantidad"] = 1;
                    cantidad = 1;
                }

                if (cantidad > Stock)
                {
                    MensajeError("La cantidad no puede ser mayor al Stock disponible");
                    fila["cantidad"] = Stock;
                    cantidad = Stock;
                }

                if (descuento < 0)
                {
                    MensajeError("El descuento no puede ser negativo");
                    fila["descuento"] = 0;
                    descuento = 0;
                }

                if (descuento > (precio * cantidad))
                {
                    MensajeError("El descuento no puede ser mayor al importe");
                    fila["descuento"] = 0;
                    descuento = 0;
                }

                fila["importe"] = (precio * cantidad) - descuento;

                CalcularTotales();
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void DgvDetalle_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalcularTotales();
        }

        private async void BtnInsertar_Click(object sender, EventArgs e)
        {
            await Insertar();
        }

        private async void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                if (DgvListado.Columns[e.ColumnIndex].Name == "Seleccionar")
                {
                    return;
                }

                DgvMostrarDetalles.DataSource = await NVenta.ListarDetalleAsync(
                    Convert.ToInt32(DgvListado.Rows[e.RowIndex].Cells["ID"].Value)
                );

                FormatoMostrarDetalles();

                decimal impuesto = Convert.ToDecimal(DgvListado.Rows[e.RowIndex].Cells["Impuesto"].Value);
                decimal total = Convert.ToDecimal(DgvListado.Rows[e.RowIndex].Cells["Total"].Value);

                decimal subtotal = total / (1 + impuesto);

                TxtSubtotalMostrarDetalles.Text = subtotal.ToString("#0.00#");
                TxtTotalImpuestoMostrarDetalles.Text = (total - subtotal).ToString("#0.00#");
                TxtTotalMostrarDetalles.Text = total.ToString("#0.00#");

                PanelMostrarDetalles.Visible = true;
                PanelMostrarDetalles.BringToFront();
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            PanelMostrarDetalles.Visible = false;
        }

        private void ChkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            if (DgvListado.Columns.Contains("Seleccionar"))
            {
                DgvListado.Columns["Seleccionar"].Visible = ChkSeleccionar.Checked;
            }

            BtnAnular.Visible = ChkSeleccionar.Checked;

            if (!ChkSeleccionar.Checked)
            {
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    if (DgvListado.Columns.Contains("Seleccionar"))
                    {
                        row.Cells["Seleccionar"].Value = false;
                    }
                }

                DgvListado.ClearSelection();
            }
        }

        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (DgvListado.Columns[e.ColumnIndex].Name == "Seleccionar")
            {
                bool valorActual = Convert.ToBoolean(
                    DgvListado.Rows[e.RowIndex].Cells["Seleccionar"].Value ?? false
                );

                DgvListado.Rows[e.RowIndex].Cells["Seleccionar"].Value = !valorActual;

                DgvListado.EndEdit();
            }
        }

        private async void BtnBuscar_Click(object sender, EventArgs e)
        {
            await Buscar(TxtBuscar.Text.Trim());
        }

        private async void BtnAnular_Click(object sender, EventArgs e)
        {
            await Anular();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            TabPrincipal.SelectedIndex = 0;
        }

        private void BtnBuscarCliente_Click_1(object sender, EventArgs e)
        {
            Variables.IdCliente = 0;
            Variables.NombreCliente = "";

            FrmMostrarClientes vista = new FrmMostrarClientes();
            vista.ShowDialog();

            if (Variables.IdCliente > 0 && !string.IsNullOrWhiteSpace(Variables.NombreCliente))
            {
                TxtIdCliente.Text = Variables.IdCliente.ToString();
                TxtNombreCliente.Text = Variables.NombreCliente;
            }
        }

        private void BtnVerArticulo_Click_1(object sender, EventArgs e)
        {
            Variables.TextoABuscar = TxtBuscarArticulo.Text.Trim();

            Variables.IdArticulo = 0;
            Variables.Codigo = "";
            Variables.Nombre = "";
            Variables.Descripcion = "";
            Variables.Precio = 0;
            Variables.Stock = 0;

            FrmMostrarArticulos frm = new FrmMostrarArticulos();
            frm.ShowDialog();

            if (Variables.IdArticulo > 0 &&
                !string.IsNullOrWhiteSpace(Variables.Codigo) &&
                !string.IsNullOrWhiteSpace(Variables.Nombre) &&
                Variables.Precio > 0 &&
                Variables.Stock > 0)
            {
                AgregarDetalle(
                    Variables.IdArticulo,
                    Variables.Codigo,
                    Variables.Nombre,
                    Variables.Descripcion,
                    Variables.Precio,
                    Variables.Stock
                );
            }
            else if (Variables.IdArticulo > 0 && Variables.Stock <= 0)
            {
                MensajeError($"No hay {Variables.Nombre} disponibles en el almacén");
            }
        }
    }
}