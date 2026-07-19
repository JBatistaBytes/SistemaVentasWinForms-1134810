using BarcodeLib;
using Sistema.Entidad;
using Sistema.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmArticulo : Form
    {
        private int id;
        private string nombreAnterior;
        //private Image imagen;

        public FrmArticulo()
        {
            InitializeComponent();
        }
        #region "Mis Metodos"

        //metodo para resetar la interfaz
        private void Limpiar()
        {
            id = 0;
            nombreAnterior = string.Empty;

            TxtBuscar.Clear();
            TxtCodigo.Clear();
            TxtNombre.Clear();
            TxtPrecio.Clear();
            TxtStock.Clear();
            TxtDescripcion.Clear();
            TxtImagenURL.Clear();

            PictureDelProducto.Image = null;
            PictureCodigoBarras.Image = null;
            PictureCodigoBarras.BackgroundImage = null;

            btnInsertar.Visible = true;
            btnActualizar.Visible = false;

            btnActivar.Visible = false;
            btnEliminar.Visible = false;
            BtnDesactivar.Visible = false;

            ChkSeleccionar.Checked = false;

            if (DgvListado.Columns.Count > 0)
            {
                DgvListado.Columns[0].Visible = false;
            }

            if (ComboBoxCategoria.Items.Count > 0)
            {
                ComboBoxCategoria.SelectedIndex = 0;
            }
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

        //Funcion para darle formato al DataGridView
        private void Formato()
        {
            // Columna checkbox
            DgvListado.Columns["Seleccionar"].Visible = false;

            // Columnas que vienen de la base de datos
            DgvListado.Columns["ID"].Visible = false;
            DgvListado.Columns["idcategoria"].Visible = false;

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

            DgvListado.Columns["Imagen"].Width = 180;
            DgvListado.Columns["Imagen"].HeaderText = "Imagen";

            DgvListado.Columns["Estado"].Width = 80;
            DgvListado.Columns["Estado"].HeaderText = "Estado";
            DgvListado.Columns["Estado"].Visible = true;
        }

        //Listar articulos
        private async Task Listar()
        {
            try
            {
                //llenar el DataGridView con el DataTable
                DgvListado.DataSource = await NArticulo.ListarAsync();
                this.Formato();
                this.Limpiar();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";

            }
            catch (Exception ex)
            {

                this.MensajeError(ex.Message);
            }
        }

        //Buscar articulos
        private async Task Buscar(string valor)
        {
            try
            {
                DgvListado.DataSource = await NArticulo.BuscarAsync(valor);
                this.Formato();
                lblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
            }
            catch (Exception ex)
            {
                this.MensajeError(ex.Message);
            }
        }

        //Cargar las categorias activas
        private async Task CargarCategorias()
        {
            try
            {
                //llenar el comboBox con el DataTable
                ComboBoxCategoria.DataSource = await NArticulo.CargarCategoriasAsync();
                //debemos decirle que campo de la tabla vas a mostrar
                ComboBoxCategoria.DisplayMember = "nombre";
                //debemos decirle cual es el valor usado en el codigo
                ComboBoxCategoria.ValueMember = "idcategoria";

            }
            catch (Exception ex)
            {

                this.MensajeError(ex.Message);
            }
        }

        // Validar los datos
        private bool ObtenerDatosFormulario(out int idCategoria, out decimal precioVenta, out int stock)
        {
            idCategoria = 0;
            precioVenta = 0;
            stock = 0;

            if (ComboBoxCategoria.SelectedValue == null)
            {
                MensajeError("Debe seleccionar una categoría");
                return false;
            }

            idCategoria = Convert.ToInt32(ComboBoxCategoria.SelectedValue);

            if (TxtCodigo.Text == string.Empty || TxtNombre.Text == string.Empty ||
                TxtPrecio.Text == string.Empty || TxtStock.Text == string.Empty)
            {
                MensajeError("Debe completar los campos obligatorios");
                return false;
            }

            string precioTexto = TxtPrecio.Text.Trim();

            bool precioValido =
                decimal.TryParse(precioTexto, NumberStyles.Any, CultureInfo.CurrentCulture, out precioVenta) ||
                decimal.TryParse(precioTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out precioVenta);

            if (!precioValido)
            {
                MensajeError("El precio debe ser un número válido");
                return false;
            }

            if (!int.TryParse(TxtStock.Text.Trim(), out stock))
            {
                MensajeError("El stock debe ser un número entero válido");
                return false;
            }

            if (precioVenta < 0)
            {
                MensajeError("El precio no puede ser negativo");
                return false;
            }

            if (stock < 0)
            {
                MensajeError("El stock no puede ser negativo");
                return false;
            }

            return true;
        }

        //Insertar un Articulo
        private async Task Insertar()
        {
            try
            {
                string Respuesta = "";
                //Validar que los campos obligatorios esten completos
                if (!ObtenerDatosFormulario(out int idCategoria, out decimal precioVenta, out int stock))
                {
                    return;
                }
                else
                {
                    Respuesta = await NArticulo.InsertarAsync(idCategoria, TxtCodigo.Text.Trim(), TxtNombre.Text.Trim(),
                    precioVenta, stock, TxtDescripcion.Text.Trim(), TxtImagenURL.Text.Trim());

                    if (Respuesta == "OK")
                    {
                        MensajeOk("El artículo se guardó correctamente");
                        await this.Listar();
                        TabPrincipal.SelectedIndex = 0;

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

        //Actualizar una Categoria
        /*private void SeleccionarActulizar()
        {
            try
            {
                this.Limpiar();
                btnInsertar.Visible = false;
                btnActualizar.Visible = true;

                id = Convert.ToInt32(DgvListado.CurrentRow.Cells["ID"].Value);
                TxtNombre.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);
                nombreAnterior = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);
                TxtDescripcion.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Descripcion"].Value);

                //nos movemos automaticamente al tab mantenimiento
                TabPrincipal.SelectedIndex = 1;
                
                
            }
            catch (Exception ex)
            {

                MensajeError("Se debe seleccionar una categoria");
            }
        }*/

        private async Task Actualizar()
        {
            try
            {
                string Respuesta = "";
                if (id <= 0 || string.IsNullOrWhiteSpace(nombreAnterior))
                {
                    MensajeError("Debe seleccionar un artículo haciendo doble clic sobre la fila");
                    return;
                }

                if (!ObtenerDatosFormulario(out int idCategoria, out decimal precioVenta, out int stock))
                {
                    return;
                }
                else
                {
                    Respuesta = await NArticulo.ActualizarAsync(id, idCategoria, TxtCodigo.Text.Trim(), nombreAnterior,
                        TxtNombre.Text.Trim(), precioVenta, stock, TxtDescripcion.Text.Trim(), TxtImagenURL.Text.Trim());

                    if (Respuesta == "OK")
                    {
                        MensajeOk("El artículo se actualizó correctamente");
                        await this.Listar();
                        TabPrincipal.SelectedIndex = 0;
                        this.Limpiar();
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

        //filtrar categorias
        /*private void Buscar(string valor)
        {
            try
            {
                DgvListado.DataSource = NCategoria.Buscar(valor);
                this.Formato();
                //this.Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }*/

        //Desactivar Articulos
        private async Task Desactivar()
        {
            try
            {
                if (DgvListado.SelectedRows.Count == 0)
                {
                    this.MensajeError("Seleccione un artículo de la lista");
                    return;
                }

                int exitosos = 0;

                foreach (DataGridViewRow fila in DgvListado.SelectedRows)
                {
                    bool estadoActual = fila.Cells["Estado"].Value != null && fila.Cells["Estado"].Value != DBNull.Value && Convert.ToBoolean(fila.Cells["Estado"].Value);

                    if (!estadoActual)
                    {
                        this.MensajeError($"El artículo '{fila.Cells["Nombre"].Value}' ya está inactivo");
                        continue;
                    }

                    int idArticulo = Convert.ToInt32(fila.Cells["ID"].Value);
                    string Respuesta = await NArticulo.DesactivarAsync(idArticulo);

                    if (Respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                    {
                        exitosos++;
                    }
                    else
                    {
                        this.MensajeError($"Error al desactivar el artículo ID {idArticulo}: {Respuesta}");
                    }
                }

                if (exitosos > 0)
                {
                    this.MensajeOk($"Artículo(s) desactivado(s) correctamente: {exitosos}");
                }

                await this.Listar();
            }
            catch (Exception ex)
            {
                this.MensajeError(ex.Message);
            }
        }

        //Activar Articulos
        private async Task Activar()
        {
            try
            {
                if (DgvListado.SelectedRows.Count == 0)
                {
                    this.MensajeError("Seleccione un artículo de la lista");
                    return;
                }

                int exitosos = 0;

                foreach (DataGridViewRow fila in DgvListado.SelectedRows)
                {
                    bool estadoActual = fila.Cells["Estado"].Value != null && fila.Cells["Estado"].Value != DBNull.Value && Convert.ToBoolean(fila.Cells["Estado"].Value);

                    if (estadoActual)
                    {
                        this.MensajeError($"El artículo '{fila.Cells["Nombre"].Value}' ya está activo");
                        continue;
                    }

                    int idArticulo = Convert.ToInt32(fila.Cells["ID"].Value);
                    string Respuesta = await NArticulo.ActivarAsync(idArticulo);

                    if (Respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                    {
                        exitosos++;
                    }
                    else
                    {
                        this.MensajeError($"Error al activar el artículo ID {idArticulo}: {Respuesta}");
                    }
                }

                if (exitosos > 0)
                {
                    this.MensajeOk($"Artículo(s) activado(s) correctamente: {exitosos}");
                }

                await this.Listar();
            }
            catch (Exception ex)
            {
                this.MensajeError(ex.Message);
            }
        }

        //Eliminar Articulos
        private async Task Eliminar()
        {
            try
            {
                if (DgvListado.SelectedRows.Count == 0)
                {
                    this.MensajeError("Seleccione un artículo de la lista");
                    return;
                }

                DialogResult confirmacion = MessageBox.Show($"¿Está seguro que desea eliminar {DgvListado.SelectedRows.Count} artículo(s)?",
                    "Sistema de Ventas", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    foreach (DataGridViewRow fila in DgvListado.SelectedRows)
                    {
                        int idArticulo = Convert.ToInt32(fila.Cells["ID"].Value);
                        string Respuesta = await NArticulo.EliminarAsync(idArticulo);

                        if (!Respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                        {
                            this.MensajeError($"Error al eliminar el artículo ID {idArticulo}: {Respuesta}");
                        }
                    }

                    this.MensajeOk("Operación completada");
                    await this.Listar();
                }
            }
            catch (Exception ex)
            {
                this.MensajeError(ex.Message);
            }
        }

        private void GenerarCodigoBarras()
        {
            try
            {

                if (string.IsNullOrWhiteSpace(TxtCodigo.Text))
                {
                    PictureCodigoBarras.Image = null;
                    PictureCodigoBarras.BackgroundImage = null;
                    MensajeError("Primero debe ingresar un código");
                    return;
                }

                //en el boton generar codigo
                var codigo = new Barcode();
                codigo.IncludeLabel = true;
                PictureCodigoBarras.Image = codigo.Encode(TYPE.CODE128, TxtCodigo.Text.Trim(), Color.Black, Color.White, 265, 89);

                //PictureCodigoBarras.Image = imagen;
                PictureCodigoBarras.BackgroundImage = PictureCodigoBarras.Image;
                PictureCodigoBarras.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception ex)
            {
                PictureCodigoBarras.Image = null;
                MensajeError("No se pudo generar el código de barras: " + ex.Message);
            }
        }


        //Cargar Imagen
        private void CargarVistaPreviaImagen()
        {
            try
            {
                string ruta = TxtImagenURL.Text.Trim().Trim('"'); ;

                if (string.IsNullOrWhiteSpace(ruta))
                {
                    PictureDelProducto.Image = null;
                    return;
                }

                if (!System.IO.File.Exists(ruta))
                {
                    PictureDelProducto.Image = null;
                    MensajeError("La ruta de la imagen no existe.");
                    return;
                }

                PictureDelProducto.SizeMode = PictureBoxSizeMode.Zoom;

                // Liberar imagen anterior si existe
                if (PictureDelProducto.Image != null)
                {
                    PictureDelProducto.Image.Dispose();
                    PictureDelProducto.Image = null;
                }

                PictureDelProducto.Image = Image.FromFile(ruta);
            }
            catch
            {
                PictureDelProducto.Image = null;
            }
        }

        private void GuardarCodigoBarras()
        {
            try
            {
                if (PictureCodigoBarras.Image == null)
                {
                    MensajeError("Primero debe generar un código de barras");
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.AddExtension = true;
                saveFileDialog.Filter = "Imagen PNG|*.png";
                saveFileDialog.Title = "Guardar código de barras";
                saveFileDialog.FileName = TxtCodigo.Text.Trim() + ".png";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    PictureCodigoBarras.Image.Save(
                        saveFileDialog.FileName,
                        System.Drawing.Imaging.ImageFormat.Png
                    );

                    MensajeOk("Código de barras guardado correctamente");
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        #endregion


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private async void FrmArticulo_Load(object sender, EventArgs e)
        {
            await Listar();
            //cargar el comboBox de categorias
            await CargarCategorias();
        }




        #region


        //boton de guardar




        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void LblVistaPreviaProducto_Click(object sender, EventArgs e)
        {

        }

        private void BtnGenerarCodigo_Click(object sender, EventArgs e)
        {
            GenerarCodigoBarras();
        }

        private void BtnGuardarCodigo_Click(object sender, EventArgs e)
        {
            GuardarCodigoBarras();
        }

        private async void btnActivar_Click(object sender, EventArgs e)
        {
            await Activar();
        }

        private async void BtnDesactivar_Click(object sender, EventArgs e)
        {
            await Desactivar();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            await Eliminar();
        }

        private async void BtnBuscar_Click(object sender, EventArgs e)
        {
            await Buscar(TxtBuscar.Text.Trim());
        }

        private async void btnInsertar_Click(object sender, EventArgs e)
        {
            await Insertar();
            TabPrincipal.SelectedIndex = 0;
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            await Actualizar();
            TabPrincipal.SelectedIndex = 0;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            // Ir a la pestaña de articulos
            TabPrincipal.SelectedIndex = 0;
        }

        private void ChkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkSeleccionar.Checked)
            {
                DgvListado.MultiSelect = true;
                DgvListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                DgvListado.Columns["Seleccionar"].Visible = true;

                btnActivar.Visible = true;
                BtnDesactivar.Visible = true;
                btnEliminar.Visible = true;

                btnActualizar.Visible = false;
            }
            else
            {
                DgvListado.Columns["Seleccionar"].Visible = false;

                btnActivar.Visible = false;
                BtnDesactivar.Visible = false;
                btnEliminar.Visible = false;

                btnActualizar.Visible = false;
            }
        }

        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (DgvListado.Columns[e.ColumnIndex].Name == "Seleccionar")
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)DgvListado.Rows[e.RowIndex].Cells["Seleccionar"];

                chk.Value = !Convert.ToBoolean(chk.Value);
            }
        }

        private void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                this.Limpiar();

                btnInsertar.Visible = false;
                btnActualizar.Visible = true;

                DataGridViewRow row = DgvListado.Rows[e.RowIndex];

                id = Convert.ToInt32(row.Cells["ID"].Value);

                ComboBoxCategoria.SelectedValue = Convert.ToInt32(row.Cells["idcategoria"].Value);

                TxtCodigo.Text = Convert.ToString(row.Cells["Codigo"].Value);
                TxtNombre.Text = Convert.ToString(row.Cells["Nombre"].Value);
                nombreAnterior = Convert.ToString(row.Cells["Nombre"].Value);

                TxtPrecio.Text = Convert.ToString(row.Cells["Precio_Venta"].Value);
                TxtStock.Text = Convert.ToString(row.Cells["Stock"].Value);
                TxtDescripcion.Text = Convert.ToString(row.Cells["Descripcion"].Value);
                TxtImagenURL.Text = Convert.ToString(row.Cells["Imagen"].Value);

                GenerarCodigoBarras();

                // Mostrar vista previa si tienes imagen
                if (!string.IsNullOrWhiteSpace(TxtImagenURL.Text))
                {
                    CargarVistaPreviaImagen();
                }

                // Ir a la pestaña de mantenimiento
                TabPrincipal.SelectedIndex = 1;
            }
            catch (Exception)
            {
                MensajeError("Debe seleccionar un artículo válido");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog archivo = new OpenFileDialog();

            archivo.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (archivo.ShowDialog() == DialogResult.OK)
            {
                TxtImagenURL.Text = archivo.FileName;
                CargarVistaPreviaImagen();
            }
        }
        #endregion

        private void tabMantenimiento_Click(object sender, EventArgs e)
        {
        }

        private void TxtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }

}