using Sistema.Negocios;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmUsuario : Form
    {
        private int id;
        private string emailAnterior;

        public FrmUsuario()
        {
            InitializeComponent();

            this.Load += FrmUsuario_Load;

            BtnBuscar.Click += BtnBuscar_Click;
            BtnGuardar.Click += BtnGuardar_Click;
            BtnActualizar.Click -= BtnActualizar_Click;
            BtnActualizar.Click += BtnActualizar_Click;
            BtnCancelar.Click += BtnCancelar_Click;

            BtnActivar.Click += BtnActivar_Click;
            BtnDesactivar.Click += BtnDesactivar_Click;
            BtnEliminar.Click += BtnEliminar_Click;

            ChkSeleccionar.CheckedChanged += ChkSeleccionar_CheckedChanged;
            ChkSeleccionar.CheckedChanged += ChkSeleccionar_CheckedChanged;
            DgvListado.CellDoubleClick += DgvListado_CellDoubleClick;
            DgvListado.CellFormatting += DgvListado_CellFormatting;
        }

        #region "Mis Métodos"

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

        private void Limpiar()
        {
            id = 0;
            emailAnterior = string.Empty;

            TxtBuscar.Clear();
            TxtNombre.Clear();
            TxtNumDocumento.Clear();
            TxtDireccion.Clear();
            TxtTelefono.Clear();
            TxtEmail.Clear();
            TxtClave.Clear();
            TxtConfirmarClave.Clear();

            BtnGuardar.Visible = true;
            BtnActualizar.Visible = false;

            DgvListado.Columns["Seleccionar"].Visible = false;

            BtnActivar.Visible = false;
            BtnDesactivar.Visible = false;
            BtnEliminar.Visible = false;

            ChkSeleccionar.Checked = false;

            if (DgvListado.Rows.Count > 0)
            {
                DgvListado.ClearSelection();
            }

            if (ComboBoxRol.Items.Count > 0)
            {
                ComboBoxRol.SelectedIndex = 0;
            }

            if (ComboBoxTipoDocumento.Items.Count > 0)
            {
                ComboBoxTipoDocumento.SelectedIndex = 0;
            }

            TxtClave.UseSystemPasswordChar = true;
            TxtConfirmarClave.UseSystemPasswordChar = true;
        }

        private void Formato()
        {
            DgvListado.MultiSelect = ChkSeleccionar.Checked;
            DgvListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvListado.ReadOnly = false;
            DgvListado.AllowUserToAddRows = false;


            if (DgvListado.Columns.Contains("ID"))
            {
                DgvListado.Columns["ID"].Visible = false;
            }

            if (DgvListado.Columns.Contains("idrol"))
            {
                DgvListado.Columns["idrol"].Visible = false;
            }

            if (DgvListado.Columns.Contains("Rol"))
            {
                DgvListado.Columns["Rol"].Width = 120;
                DgvListado.Columns["Rol"].HeaderText = "Rol";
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

            if (DgvListado.Columns.Contains("Estado"))
            {
                DgvListado.Columns["Estado"].Width = 80;
                DgvListado.Columns["Estado"].HeaderText = "Estado";
            }
        }

        private async Task Listar()
        {
            try
            {
                DgvListado.DataSource = await NUsuario.ListarAsync();
                Formato();
                LblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
                Limpiar();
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
                DgvListado.DataSource = await NUsuario.BuscarAsync(TxtBuscar.Text.Trim());
                Formato();
                LblTotal.Text = $"Total Registros: {DgvListado.RowCount}";
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async Task CargarRoles()
        {
            try
            {
                ComboBoxRol.DisplayMember = "nombre";
                ComboBoxRol.ValueMember = "idrol";
                ComboBoxRol.DataSource = await NUsuario.CargarRolesAsync();
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void CargarTipoDocumento()
        {
            ComboBoxTipoDocumento.Items.Clear();
            ComboBoxTipoDocumento.Items.Add("Cédula");
            ComboBoxTipoDocumento.Items.Add("RNC");
            ComboBoxTipoDocumento.Items.Add("Pasaporte");

            if (ComboBoxTipoDocumento.Items.Count > 0)
            {
                ComboBoxTipoDocumento.SelectedIndex = 0;
            }
        }

        private bool ValidarFormulario(bool esInsertar)
        {
            if (ComboBoxRol.SelectedValue == null)
            {
                MensajeError("Debe seleccionar un rol");
                ComboBoxRol.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            {
                MensajeError("Debe ingresar el nombre del usuario");
                TxtNombre.Focus();
                return false;
            }

            if (!NombreValido(TxtNombre.Text))
            {
                MensajeError("El nombre no tiene el formato correcto. No debe contener números ni símbolos especiales.");
                TxtNombre.Focus();
                return false;
            }

            if (ComboBoxTipoDocumento.SelectedItem == null)
            {
                MensajeError("Debe seleccionar el tipo de documento");
                ComboBoxTipoDocumento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtNumDocumento.Text))
            {
                MensajeError("Debe ingresar el número de documento");
                TxtNumDocumento.Focus();
                return false;
            }

            string tipoDocumento = ComboBoxTipoDocumento.Text.Trim().ToLower();
            string documento = TxtNumDocumento.Text.Trim();

            if (tipoDocumento == "cedula" || tipoDocumento == "cédula")
            {
                if (!CedulaDominicanaValida(documento))
                {
                    MensajeError("La cédula no tiene el formato correcto o no es válida. Ejemplo: 001-1234567-8");
                    TxtNumDocumento.Focus();
                    return false;
                }
            }
            else if (tipoDocumento == "rnc")
            {
                if (!RncDominicanoValido(documento))
                {
                    MensajeError("El RNC no tiene el formato correcto o no es válido. Ejemplo: 1-01-12345-6");
                    TxtNumDocumento.Focus();
                    return false;
                }
            }
            else if (tipoDocumento == "pasaporte")
            {
                if (!PasaporteValido(documento))
                {
                    MensajeError("El pasaporte no tiene el formato correcto. Debe ser alfanumérico y tener entre 6 y 12 caracteres.");
                    TxtNumDocumento.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(TxtTelefono.Text))
            {
                if (!TelefonoDominicanoValido(TxtTelefono.Text))
                {
                    MensajeError("El teléfono no tiene el formato correcto. Debe ser un número dominicano válido. Ejemplo: 809-000-0000, 829-000-0000 o 849-000-0000.");
                    TxtTelefono.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                MensajeError("Debe ingresar el email del usuario");
                TxtEmail.Focus();
                return false;
            }

            if (!EmailValido(TxtEmail.Text))
            {
                MensajeError("El correo no tiene el formato correcto. Ejemplo: usuario@correo.com");
                TxtEmail.Focus();
                return false;
            }

            if (esInsertar)
            {
                if (string.IsNullOrWhiteSpace(TxtClave.Text))
                {
                    MensajeError("Debe ingresar una contraseña");
                    TxtClave.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(TxtConfirmarClave.Text))
                {
                    MensajeError("Debe confirmar la contraseña");
                    TxtConfirmarClave.Focus();
                    return false;
                }

                if (TxtClave.Text.Trim() != TxtConfirmarClave.Text.Trim())
                {
                    MensajeError("Las contraseñas no coinciden");
                    TxtConfirmarClave.Focus();
                    return false;
                }
            }
            else
            {
                bool escribioClave = !string.IsNullOrWhiteSpace(TxtClave.Text);
                bool escribioConfirmacion = !string.IsNullOrWhiteSpace(TxtConfirmarClave.Text);

                if (escribioClave || escribioConfirmacion)
                {
                    if (TxtClave.Text.Trim() != TxtConfirmarClave.Text.Trim())
                    {
                        MensajeError("Las contraseñas no coinciden");
                        TxtConfirmarClave.Focus();
                        return false;
                    }
                }
            }

            return true;
        }

        private async Task Insertar()
        {
            try
            {
                if (!ValidarFormulario(true))
                {
                    return;
                }

                string respuesta = await NUsuario.InsertarAsync(
                    Convert.ToInt32(ComboBoxRol.SelectedValue),
                    TxtNombre.Text.Trim(),
                    Convert.ToString(ComboBoxTipoDocumento.SelectedItem),
                    TxtNumDocumento.Text.Trim(),
                    TxtDireccion.Text.Trim(),
                    TxtTelefono.Text.Trim(),
                    TxtEmail.Text.Trim(),
                    TxtClave.Text.Trim()
                );

                if (respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                {
                    MensajeOk("El usuario se guardó correctamente");
                    await Listar();
                    TabPrincipal.SelectedIndex = 0;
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

        private async Task Actualizar()
        {
            try
            {
                if (id <= 0 || string.IsNullOrWhiteSpace(emailAnterior))
                {
                    MensajeError("Debe seleccionar un usuario haciendo doble clic sobre la fila");
                    return;
                }

                if (!ValidarFormulario(false))
                {
                    return;
                }

                string clave = "";

                if (!string.IsNullOrWhiteSpace(TxtClave.Text))
                {
                    clave = TxtClave.Text.Trim();
                }

                string respuesta = await NUsuario.ActualizarAsync(
                    id,
                    Convert.ToInt32(ComboBoxRol.SelectedValue),
                    TxtNombre.Text.Trim(),
                    Convert.ToString(ComboBoxTipoDocumento.SelectedItem),
                    TxtNumDocumento.Text.Trim(),
                    TxtDireccion.Text.Trim(),
                    TxtTelefono.Text.Trim(),
                    emailAnterior,
                    TxtEmail.Text.Trim(),
                    clave
                );

                if (respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                {
                    MensajeOk("El usuario se actualizó correctamente");
                    await Listar();
                    TabPrincipal.SelectedIndex = 0;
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

        private async Task Activar()
        {
            try
            {
                if (!DgvListado.Columns.Contains("Seleccionar"))
                {
                    MensajeError("No existe la columna Seleccionar en el listado");
                    return;
                }

                int seleccionados = 0;
                int exitosos = 0;

                foreach (DataGridViewRow fila in DgvListado.Rows)
                {
                    bool seleccionado = Convert.ToBoolean(fila.Cells["Seleccionar"].Value ?? false);

                    if (seleccionado)
                    {
                        seleccionados++;

                        bool estadoActual = ObtenerEstadoFila(fila);

                        if (estadoActual)
                        {
                            MensajeError($"El usuario '{fila.Cells["Nombre"].Value}' ya está activo");
                            continue;
                        }

                        int idUsuario = Convert.ToInt32(fila.Cells["ID"].Value);
                        string respuesta = await NUsuario.ActivarAsync(idUsuario);

                        if (respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                        {
                            exitosos++;
                        }
                        else
                        {
                            MensajeError(respuesta);
                        }
                    }
                }

                if (seleccionados == 0)
                {
                    MensajeError("Debe marcar al menos un usuario");
                    return;
                }

                if (exitosos > 0)
                {
                    MensajeOk($"Usuario(s) activado(s) correctamente: {exitosos}");
                }

                await Listar();
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async Task Desactivar()
        {
            try
            {
                if (!DgvListado.Columns.Contains("Seleccionar"))
                {
                    MensajeError("No existe la columna Seleccionar en el listado");
                    return;
                }

                int seleccionados = 0;
                int exitosos = 0;

                foreach (DataGridViewRow fila in DgvListado.Rows)
                {
                    bool seleccionado = Convert.ToBoolean(fila.Cells["Seleccionar"].Value ?? false);

                    if (seleccionado)
                    {
                        seleccionados++;

                        bool estadoActual = ObtenerEstadoFila(fila);

                        if (!estadoActual)
                        {
                            MensajeError($"El usuario '{fila.Cells["Nombre"].Value}' ya está inactivo");
                            continue;
                        }

                        int idUsuario = Convert.ToInt32(fila.Cells["ID"].Value);
                        string respuesta = await NUsuario.DesactivarAsync(idUsuario);

                        if (respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                        {
                            exitosos++;
                        }
                        else
                        {
                            MensajeError(respuesta);
                        }
                    }
                }

                if (seleccionados == 0)
                {
                    MensajeError("Debe marcar al menos un usuario");
                    return;
                }

                if (exitosos > 0)
                {
                    MensajeOk($"Usuario(s) desactivado(s) correctamente: {exitosos}");
                }

                await Listar();
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private async Task Eliminar()
        {
            try
            {
                if (!DgvListado.Columns.Contains("Seleccionar"))
                {
                    MensajeError("No existe la columna Seleccionar en el listado");
                    return;
                }

                int seleccionados = 0;

                foreach (DataGridViewRow fila in DgvListado.Rows)
                {
                    bool seleccionado = Convert.ToBoolean(fila.Cells["Seleccionar"].Value ?? false);

                    if (seleccionado)
                    {
                        seleccionados++;
                    }
                }

                if (seleccionados == 0)
                {
                    MensajeError("Debe marcar al menos un usuario");
                    return;
                }

                DialogResult confirmacion = MessageBox.Show(
                    $"¿Realmente desea eliminar {seleccionados} usuario(s)?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacion == DialogResult.Yes)
                {
                    foreach (DataGridViewRow fila in DgvListado.Rows)
                    {
                        bool seleccionado = Convert.ToBoolean(fila.Cells["Seleccionar"].Value ?? false);

                        if (seleccionado)
                        {
                            int idUsuario = Convert.ToInt32(fila.Cells["ID"].Value);
                            string respuesta = await NUsuario.EliminarAsync(idUsuario);

                            if (!respuesta.Equals("OK", StringComparison.CurrentCultureIgnoreCase))
                            {
                                MensajeError(respuesta);
                            }
                        }
                    }

                    MensajeOk("Operación completada");
                    await Listar();
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void Seleccion()
        {
            if (DgvListado.Columns.Contains("Seleccionar"))
            {
                DgvListado.Columns["Seleccionar"].Visible = ChkSeleccionar.Checked;
            }

            if (ChkSeleccionar.Checked)
            {
                DgvListado.MultiSelect = true;
                DgvListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                BtnActivar.Visible = true;
                BtnDesactivar.Visible = true;
                BtnEliminar.Visible = true;

                BtnActualizar.Visible = false;
            }
            else
            {
                DgvListado.MultiSelect = false;
                DgvListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    row.Cells["Seleccionar"].Value = false;
                }

                DgvListado.ClearSelection();

                BtnActivar.Visible = false;
                BtnDesactivar.Visible = false;
                BtnEliminar.Visible = false;

                BtnActualizar.Visible = false;
            }
        }

        private bool ObtenerEstadoFila(DataGridViewRow fila)
        {
            object valor = fila.Cells["Estado"].Value;

            if (valor == null || valor == DBNull.Value)
            {
                return false;
            }

            return Convert.ToBoolean(valor);
        }

        #endregion

        #region "Validaciones y Formateo"

        private string LimpiarSoloNumeros(string texto)
        {
            return Regex.Replace(texto ?? "", @"\D", "");
        }

        private bool NombreValido(string nombre)
        {
            return Regex.IsMatch(
                nombre.Trim(),
                @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s']+$"
            );
        }

        private bool EmailValido(string email)
        {
            return Regex.IsMatch(
                email.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"
            );
        }

        private bool TelefonoDominicanoValido(string telefono)
        {
            string numeros = LimpiarSoloNumeros(telefono);

            if (numeros.Length == 11 && numeros.StartsWith("1"))
            {
                numeros = numeros.Substring(1);
            }

            if (numeros.Length != 10)
            {
                return false;
            }

            string codigoArea = numeros.Substring(0, 3);

            return codigoArea == "809" || codigoArea == "829" || codigoArea == "849";
        }

        private bool CedulaDominicanaValida(string cedula)
        {
            string numeros = LimpiarSoloNumeros(cedula);

            if (numeros.Length != 11)
            {
                return false;
            }

            if (numeros == new string(numeros[0], numeros.Length))
            {
                return false;
            }

            int[] multiplicadores = { 1, 2, 1, 2, 1, 2, 1, 2, 1, 2 };
            int suma = 0;

            for (int i = 0; i < 10; i++)
            {
                int digito = int.Parse(numeros[i].ToString());
                int producto = digito * multiplicadores[i];

                if (producto >= 10)
                {
                    producto = (producto / 10) + (producto % 10);
                }

                suma += producto;
            }

            int digitoVerificadorCalculado = (10 - (suma % 10)) % 10;
            int digitoVerificadorReal = int.Parse(numeros[10].ToString());

            return digitoVerificadorCalculado == digitoVerificadorReal;
        }

        private bool RncDominicanoValido(string rnc)
        {
            string numeros = LimpiarSoloNumeros(rnc);

            if (numeros.Length != 9)
            {
                return false;
            }

            if (numeros == new string(numeros[0], numeros.Length))
            {
                return false;
            }

            int[] pesos = { 7, 9, 8, 6, 5, 4, 3, 2 };
            int suma = 0;

            for (int i = 0; i < 8; i++)
            {
                int digito = int.Parse(numeros[i].ToString());
                suma += digito * pesos[i];
            }

            int residuo = suma % 11;
            int digitoVerificadorCalculado = 11 - residuo;

            if (digitoVerificadorCalculado == 10)
            {
                digitoVerificadorCalculado = 1;
            }
            else if (digitoVerificadorCalculado == 11)
            {
                digitoVerificadorCalculado = 0;
            }

            int digitoVerificadorReal = int.Parse(numeros[8].ToString());

            return digitoVerificadorCalculado == digitoVerificadorReal;
        }

        private bool PasaporteValido(string pasaporte)
        {
            string valor = pasaporte.Trim().ToUpper();

            return Regex.IsMatch(valor, @"^[A-Z0-9]{6,12}$");
        }

        private string FormatearCedula(string cedula)
        {
            string numeros = LimpiarSoloNumeros(cedula);

            if (numeros.Length == 11)
            {
                return numeros.Substring(0, 3) + "-" +
                       numeros.Substring(3, 7) + "-" +
                       numeros.Substring(10, 1);
            }

            return cedula;
        }

        private string FormatearRnc(string rnc)
        {
            string numeros = LimpiarSoloNumeros(rnc);

            if (numeros.Length == 9)
            {
                return numeros.Substring(0, 1) + "-" +
                       numeros.Substring(1, 2) + "-" +
                       numeros.Substring(3, 5) + "-" +
                       numeros.Substring(8, 1);
            }

            return rnc;
        }

        private string FormatearTelefono(string telefono)
        {
            string numeros = LimpiarSoloNumeros(telefono);

            if (numeros.Length == 11 && numeros.StartsWith("1"))
            {
                numeros = numeros.Substring(1);
            }

            if (numeros.Length == 10)
            {
                return numeros.Substring(0, 3) + "-" +
                       numeros.Substring(3, 3) + "-" +
                       numeros.Substring(6, 4);
            }

            return telefono;
        }

        private string FormatearDocumento(string tipoDocumento, string numeroDocumento)
        {
            string tipo = (tipoDocumento ?? "").Trim().ToLower();

            if (tipo == "cedula" || tipo == "cédula")
            {
                return FormatearCedula(numeroDocumento);
            }

            if (tipo == "rnc")
            {
                return FormatearRnc(numeroDocumento);
            }

            return numeroDocumento;
        }

        #endregion

        #region "Eventos"

        private async void FrmUsuario_Load(object sender, EventArgs e)
        {
            CargarTipoDocumento();
            await CargarRoles();
            await Listar();
        }

        private async void BtnBuscar_Click(object sender, EventArgs e)
        {
            await Buscar();
        }

        private async void BtnGuardar_Click(object sender, EventArgs e)
        {
            await Insertar();
            TabPrincipal.SelectedIndex = 0;
        }

        private async void BtnActualizar_Click(object sender, EventArgs e)
        {
            await Actualizar();
            TabPrincipal.SelectedIndex = 0;
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            TabPrincipal.SelectedIndex = 0;
        }

        private async void BtnActivar_Click(object sender, EventArgs e)
        {
            await Activar();
        }

        private async void BtnDesactivar_Click(object sender, EventArgs e)
        {
            await Desactivar();
        }

        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            await Eliminar();
        }

        private void ChkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            Seleccion();
        }
        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (DgvListado.Columns[e.ColumnIndex].Name == "Seleccionar")
            {
                DataGridViewCheckBoxCell chk =
                    (DataGridViewCheckBoxCell)DgvListado.Rows[e.RowIndex].Cells["Seleccionar"];

                bool valorActual = Convert.ToBoolean(chk.Value ?? false);
                chk.Value = !valorActual;

                DgvListado.EndEdit();
            }
        }

        private void DgvListado_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value)
                {
                    return;
                }

                string nombreColumna = DgvListado.Columns[e.ColumnIndex].Name;

                if (nombreColumna == "Num_Documento")
                {
                    if (!DgvListado.Columns.Contains("Tipo_Documento"))
                    {
                        return;
                    }

                    string tipoDocumento = Convert.ToString(
                        DgvListado.Rows[e.RowIndex].Cells["Tipo_Documento"].Value
                    );

                    string numeroDocumento = Convert.ToString(e.Value);

                    e.Value = FormatearDocumento(tipoDocumento, numeroDocumento);
                    e.FormattingApplied = true;
                }
                else if (nombreColumna == "Telefono")
                {
                    string telefono = Convert.ToString(e.Value);

                    e.Value = FormatearTelefono(telefono);
                    e.FormattingApplied = true;
                }
            }
            catch
            {
                // No mostrar mensajes aquí para evitar errores repetidos mientras el grid se dibuja.
            }
        }
        private void DgvListado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DgvListado.Rows[e.RowIndex].Selected = true;
        }

        private void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                Limpiar();

                BtnGuardar.Visible = false;
                BtnActualizar.Visible = true;

                DataGridViewRow fila = DgvListado.Rows[e.RowIndex];

                id = Convert.ToInt32(fila.Cells["ID"].Value);

                ComboBoxRol.SelectedValue = Convert.ToInt32(fila.Cells["idrol"].Value);

                TxtNombre.Text = Convert.ToString(fila.Cells["Nombre"].Value);
                ComboBoxTipoDocumento.Text = Convert.ToString(fila.Cells["Tipo_Documento"].Value);
                TxtNumDocumento.Text = Convert.ToString(fila.Cells["Num_Documento"].Value);
                TxtDireccion.Text = Convert.ToString(fila.Cells["Direccion"].Value);
                TxtTelefono.Text = Convert.ToString(fila.Cells["Telefono"].Value);
                TxtEmail.Text = Convert.ToString(fila.Cells["Email"].Value);

                emailAnterior = Convert.ToString(fila.Cells["Email"].Value);

                TxtClave.Clear();
                TxtConfirmarClave.Clear();

                TabPrincipal.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MensajeError("Debe seleccionar un usuario válido: " + ex.Message);
            }
        }

        #endregion

        #region "Eventos vacíos del diseñador"

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void LblCategoria_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click_1(object sender, EventArgs e)
        {

        }

        #endregion

        private void tabConsulta_Click(object sender, EventArgs e)
        {

        }

      
    }
}