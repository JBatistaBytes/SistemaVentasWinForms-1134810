namespace Sistema.Presentacion
{
    partial class FrmArticulo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnInsertar = new System.Windows.Forms.Button();
            this.TxtDescripcion = new System.Windows.Forms.TextBox();
            this.TxtCodigo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.LblCódigo = new System.Windows.Forms.Label();
            this.tabMantenimiento = new System.Windows.Forms.TabPage();
            this.BtnSeleccionarImagen = new System.Windows.Forms.Button();
            this.BtnGuardarCodigo = new System.Windows.Forms.Button();
            this.BtnGenerarCodigo = new System.Windows.Forms.Button();
            this.LblCodigoDeBarras = new System.Windows.Forms.Label();
            this.LblVistaPreviaProducto = new System.Windows.Forms.Label();
            this.TxtStock = new System.Windows.Forms.TextBox();
            this.TxtImagenURL = new System.Windows.Forms.TextBox();
            this.LblImagenUrl = new System.Windows.Forms.Label();
            this.LblStock = new System.Windows.Forms.Label();
            this.TxtPrecio = new System.Windows.Forms.TextBox();
            this.LblPrecio = new System.Windows.Forms.Label();
            this.LblCategoria = new System.Windows.Forms.Label();
            this.TxtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.ComboBoxCategoria = new System.Windows.Forms.ComboBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.PictureCodigoBarras = new System.Windows.Forms.PictureBox();
            this.PictureDelProducto = new System.Windows.Forms.PictureBox();
            this.BtnBuscar = new System.Windows.Forms.Button();
            this.TxtBuscar = new System.Windows.Forms.TextBox();
            this.Seleccionar = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.ChkSeleccionar = new System.Windows.Forms.CheckBox();
            this.btnActivar = new System.Windows.Forms.Button();
            this.BtnDesactivar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.DgvListado = new System.Windows.Forms.DataGridView();
            this.tabConsulta = new System.Windows.Forms.TabPage();
            this.TabPrincipal = new System.Windows.Forms.TabControl();
            this.Titulo = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabMantenimiento.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureCodigoBarras)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureDelProducto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvListado)).BeginInit();
            this.tabConsulta.SuspendLayout();
            this.TabPrincipal.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(372, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(415, 33);
            this.label2.TabIndex = 0;
            this.label2.Text = "Mantenimiento de Categorias";
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.ForestGreen;
            this.btnActualizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Location = new System.Drawing.Point(402, 416);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(104, 50);
            this.btnActualizar.TabIndex = 7;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnInsertar
            // 
            this.btnInsertar.BackColor = System.Drawing.Color.Teal;
            this.btnInsertar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnInsertar.CausesValidation = false;
            this.btnInsertar.FlatAppearance.BorderSize = 0;
            this.btnInsertar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.btnInsertar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertar.ForeColor = System.Drawing.Color.White;
            this.btnInsertar.Location = new System.Drawing.Point(402, 416);
            this.btnInsertar.Name = "btnInsertar";
            this.btnInsertar.Size = new System.Drawing.Size(104, 50);
            this.btnInsertar.TabIndex = 6;
            this.btnInsertar.Text = "Insertar";
            this.btnInsertar.UseVisualStyleBackColor = false;
            this.btnInsertar.Click += new System.EventHandler(this.btnInsertar_Click);
            // 
            // TxtDescripcion
            // 
            this.TxtDescripcion.Location = new System.Drawing.Point(231, 359);
            this.TxtDescripcion.Name = "TxtDescripcion";
            this.TxtDescripcion.Size = new System.Drawing.Size(763, 26);
            this.TxtDescripcion.TabIndex = 5;
            // 
            // TxtCodigo
            // 
            this.TxtCodigo.Location = new System.Drawing.Point(231, 180);
            this.TxtCodigo.Name = "TxtCodigo";
            this.TxtCodigo.Size = new System.Drawing.Size(234, 26);
            this.TxtCodigo.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label5.Location = new System.Drawing.Point(21, 115);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(265, 19);
            this.label5.TabIndex = 3;
            this.label5.Text = "(*) Indica que el campo es requerido";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(90, 362);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Descripcion:";
            // 
            // LblCódigo
            // 
            this.LblCódigo.AutoSize = true;
            this.LblCódigo.Location = new System.Drawing.Point(90, 183);
            this.LblCódigo.Name = "LblCódigo";
            this.LblCódigo.Size = new System.Drawing.Size(88, 20);
            this.LblCódigo.TabIndex = 1;
            this.LblCódigo.Text = "Código (*):";
            this.LblCódigo.Click += new System.EventHandler(this.label3_Click);
            // 
            // tabMantenimiento
            // 
            this.tabMantenimiento.Controls.Add(this.BtnSeleccionarImagen);
            this.tabMantenimiento.Controls.Add(this.BtnGuardarCodigo);
            this.tabMantenimiento.Controls.Add(this.BtnGenerarCodigo);
            this.tabMantenimiento.Controls.Add(this.LblCodigoDeBarras);
            this.tabMantenimiento.Controls.Add(this.LblVistaPreviaProducto);
            this.tabMantenimiento.Controls.Add(this.TxtStock);
            this.tabMantenimiento.Controls.Add(this.TxtImagenURL);
            this.tabMantenimiento.Controls.Add(this.LblImagenUrl);
            this.tabMantenimiento.Controls.Add(this.LblStock);
            this.tabMantenimiento.Controls.Add(this.TxtPrecio);
            this.tabMantenimiento.Controls.Add(this.LblPrecio);
            this.tabMantenimiento.Controls.Add(this.LblCategoria);
            this.tabMantenimiento.Controls.Add(this.TxtNombre);
            this.tabMantenimiento.Controls.Add(this.lblNombre);
            this.tabMantenimiento.Controls.Add(this.ComboBoxCategoria);
            this.tabMantenimiento.Controls.Add(this.btnCancelar);
            this.tabMantenimiento.Controls.Add(this.btnActualizar);
            this.tabMantenimiento.Controls.Add(this.btnInsertar);
            this.tabMantenimiento.Controls.Add(this.TxtDescripcion);
            this.tabMantenimiento.Controls.Add(this.TxtCodigo);
            this.tabMantenimiento.Controls.Add(this.label5);
            this.tabMantenimiento.Controls.Add(this.label4);
            this.tabMantenimiento.Controls.Add(this.LblCódigo);
            this.tabMantenimiento.Controls.Add(this.panel1);
            this.tabMantenimiento.Controls.Add(this.PictureCodigoBarras);
            this.tabMantenimiento.Controls.Add(this.PictureDelProducto);
            this.tabMantenimiento.Location = new System.Drawing.Point(4, 29);
            this.tabMantenimiento.Name = "tabMantenimiento";
            this.tabMantenimiento.Padding = new System.Windows.Forms.Padding(3);
            this.tabMantenimiento.Size = new System.Drawing.Size(1283, 504);
            this.tabMantenimiento.TabIndex = 1;
            this.tabMantenimiento.Text = " Mantenimiento";
            this.tabMantenimiento.UseVisualStyleBackColor = true;
            this.tabMantenimiento.Click += new System.EventHandler(this.tabMantenimiento_Click);
            // 
            // BtnSeleccionarImagen
            // 
            this.BtnSeleccionarImagen.BackColor = System.Drawing.Color.Teal;
            this.BtnSeleccionarImagen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtnSeleccionarImagen.CausesValidation = false;
            this.BtnSeleccionarImagen.FlatAppearance.BorderSize = 0;
            this.BtnSeleccionarImagen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.BtnSeleccionarImagen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSeleccionarImagen.ForeColor = System.Drawing.Color.White;
            this.BtnSeleccionarImagen.Location = new System.Drawing.Point(824, 308);
            this.BtnSeleccionarImagen.Name = "BtnSeleccionarImagen";
            this.BtnSeleccionarImagen.Size = new System.Drawing.Size(170, 37);
            this.BtnSeleccionarImagen.TabIndex = 26;
            this.BtnSeleccionarImagen.Text = "Seleccionar Imagen";
            this.BtnSeleccionarImagen.UseVisualStyleBackColor = false;
            this.BtnSeleccionarImagen.Click += new System.EventHandler(this.button1_Click);
            // 
            // BtnGuardarCodigo
            // 
            this.BtnGuardarCodigo.BackColor = System.Drawing.Color.Teal;
            this.BtnGuardarCodigo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtnGuardarCodigo.CausesValidation = false;
            this.BtnGuardarCodigo.FlatAppearance.BorderSize = 0;
            this.BtnGuardarCodigo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.BtnGuardarCodigo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGuardarCodigo.ForeColor = System.Drawing.Color.White;
            this.BtnGuardarCodigo.Location = new System.Drawing.Point(477, 164);
            this.BtnGuardarCodigo.Name = "BtnGuardarCodigo";
            this.BtnGuardarCodigo.Size = new System.Drawing.Size(97, 52);
            this.BtnGuardarCodigo.TabIndex = 25;
            this.BtnGuardarCodigo.Text = "Guardar Codigo";
            this.BtnGuardarCodigo.UseVisualStyleBackColor = false;
            this.BtnGuardarCodigo.Click += new System.EventHandler(this.BtnGuardarCodigo_Click);
            // 
            // BtnGenerarCodigo
            // 
            this.BtnGenerarCodigo.BackColor = System.Drawing.Color.Teal;
            this.BtnGenerarCodigo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtnGenerarCodigo.CausesValidation = false;
            this.BtnGenerarCodigo.FlatAppearance.BorderSize = 0;
            this.BtnGenerarCodigo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.BtnGenerarCodigo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGenerarCodigo.ForeColor = System.Drawing.Color.White;
            this.BtnGenerarCodigo.Location = new System.Drawing.Point(580, 164);
            this.BtnGenerarCodigo.Name = "BtnGenerarCodigo";
            this.BtnGenerarCodigo.Size = new System.Drawing.Size(101, 52);
            this.BtnGenerarCodigo.TabIndex = 24;
            this.BtnGenerarCodigo.Text = "Generar Codigo";
            this.BtnGenerarCodigo.UseVisualStyleBackColor = false;
            this.BtnGenerarCodigo.Click += new System.EventHandler(this.BtnGenerarCodigo_Click);
            // 
            // LblCodigoDeBarras
            // 
            this.LblCodigoDeBarras.AutoSize = true;
            this.LblCodigoDeBarras.Location = new System.Drawing.Point(1090, 353);
            this.LblCodigoDeBarras.Name = "LblCodigoDeBarras";
            this.LblCodigoDeBarras.Size = new System.Drawing.Size(138, 23);
            this.LblCodigoDeBarras.TabIndex = 23;
            this.LblCodigoDeBarras.Text = "Codigo De Barras";
            this.LblCodigoDeBarras.UseCompatibleTextRendering = true;
            // 
            // LblVistaPreviaProducto
            // 
            this.LblVistaPreviaProducto.AutoSize = true;
            this.LblVistaPreviaProducto.Location = new System.Drawing.Point(1090, 139);
            this.LblVistaPreviaProducto.Name = "LblVistaPreviaProducto";
            this.LblVistaPreviaProducto.Size = new System.Drawing.Size(194, 23);
            this.LblVistaPreviaProducto.TabIndex = 22;
            this.LblVistaPreviaProducto.Text = "Vista Previa Del Producto";
            this.LblVistaPreviaProducto.UseCompatibleTextRendering = true;
            this.LblVistaPreviaProducto.Click += new System.EventHandler(this.LblVistaPreviaProducto_Click);
            // 
            // TxtStock
            // 
            this.TxtStock.Location = new System.Drawing.Point(824, 269);
            this.TxtStock.Name = "TxtStock";
            this.TxtStock.Size = new System.Drawing.Size(170, 26);
            this.TxtStock.TabIndex = 19;
            // 
            // TxtImagenURL
            // 
            this.TxtImagenURL.Location = new System.Drawing.Point(231, 313);
            this.TxtImagenURL.Name = "TxtImagenURL";
            this.TxtImagenURL.Size = new System.Drawing.Size(584, 26);
            this.TxtImagenURL.TabIndex = 18;
            // 
            // LblImagenUrl
            // 
            this.LblImagenUrl.AutoSize = true;
            this.LblImagenUrl.Location = new System.Drawing.Point(90, 316);
            this.LblImagenUrl.Name = "LblImagenUrl";
            this.LblImagenUrl.Size = new System.Drawing.Size(101, 20);
            this.LblImagenUrl.TabIndex = 17;
            this.LblImagenUrl.Text = "Imagen URL:";
            this.LblImagenUrl.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // LblStock
            // 
            this.LblStock.AutoSize = true;
            this.LblStock.Location = new System.Drawing.Point(697, 271);
            this.LblStock.Name = "LblStock";
            this.LblStock.Size = new System.Drawing.Size(73, 23);
            this.LblStock.TabIndex = 16;
            this.LblStock.Text = "Stock (*):";
            this.LblStock.UseCompatibleTextRendering = true;
            // 
            // TxtPrecio
            // 
            this.TxtPrecio.Location = new System.Drawing.Point(231, 268);
            this.TxtPrecio.Name = "TxtPrecio";
            this.TxtPrecio.Size = new System.Drawing.Size(234, 26);
            this.TxtPrecio.TabIndex = 14;
            // 
            // LblPrecio
            // 
            this.LblPrecio.AutoSize = true;
            this.LblPrecio.Location = new System.Drawing.Point(90, 271);
            this.LblPrecio.Name = "LblPrecio";
            this.LblPrecio.Size = new System.Drawing.Size(80, 20);
            this.LblPrecio.TabIndex = 13;
            this.LblPrecio.Text = "Precio (*):";
            // 
            // LblCategoria
            // 
            this.LblCategoria.AutoSize = true;
            this.LblCategoria.Location = new System.Drawing.Point(697, 180);
            this.LblCategoria.Name = "LblCategoria";
            this.LblCategoria.Size = new System.Drawing.Size(109, 23);
            this.LblCategoria.TabIndex = 12;
            this.LblCategoria.Text = "Categoria (*):";
            this.LblCategoria.UseCompatibleTextRendering = true;
            this.LblCategoria.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // TxtNombre
            // 
            this.TxtNombre.Location = new System.Drawing.Point(231, 223);
            this.TxtNombre.Name = "TxtNombre";
            this.TxtNombre.Size = new System.Drawing.Size(763, 26);
            this.TxtNombre.TabIndex = 11;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(90, 226);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(92, 20);
            this.lblNombre.TabIndex = 10;
            this.lblNombre.Text = "Nombre (*):";
            // 
            // ComboBoxCategoria
            // 
            this.ComboBoxCategoria.FormattingEnabled = true;
            this.ComboBoxCategoria.Location = new System.Drawing.Point(824, 177);
            this.ComboBoxCategoria.Name = "ComboBoxCategoria";
            this.ComboBoxCategoria.Size = new System.Drawing.Size(170, 28);
            this.ComboBoxCategoria.TabIndex = 9;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.Crimson;
            this.btnCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(666, 416);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(104, 50);
            this.btnCancelar.TabIndex = 8;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SkyBlue;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1277, 100);
            this.panel1.TabIndex = 0;
            // 
            // PictureCodigoBarras
            // 
            this.PictureCodigoBarras.Location = new System.Drawing.Point(1090, 379);
            this.PictureCodigoBarras.Name = "PictureCodigoBarras";
            this.PictureCodigoBarras.Size = new System.Drawing.Size(265, 89);
            this.PictureCodigoBarras.TabIndex = 21;
            this.PictureCodigoBarras.TabStop = false;
            // 
            // PictureDelProducto
            // 
            this.PictureDelProducto.Location = new System.Drawing.Point(1090, 165);
            this.PictureDelProducto.Name = "PictureDelProducto";
            this.PictureDelProducto.Size = new System.Drawing.Size(265, 173);
            this.PictureDelProducto.TabIndex = 20;
            this.PictureDelProducto.TabStop = false;
            // 
            // BtnBuscar
            // 
            this.BtnBuscar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnBuscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtnBuscar.FlatAppearance.BorderSize = 0;
            this.BtnBuscar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.BtnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnBuscar.ForeColor = System.Drawing.Color.White;
            this.BtnBuscar.Location = new System.Drawing.Point(698, 15);
            this.BtnBuscar.Name = "BtnBuscar";
            this.BtnBuscar.Size = new System.Drawing.Size(76, 31);
            this.BtnBuscar.TabIndex = 1;
            this.BtnBuscar.Text = "Buscar";
            this.BtnBuscar.UseVisualStyleBackColor = false;
            this.BtnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            // 
            // TxtBuscar
            // 
            this.TxtBuscar.Location = new System.Drawing.Point(15, 17);
            this.TxtBuscar.Name = "TxtBuscar";
            this.TxtBuscar.Size = new System.Drawing.Size(677, 26);
            this.TxtBuscar.TabIndex = 0;
            this.TxtBuscar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtBuscar_KeyPress);
            // 
            // Seleccionar
            // 
            this.Seleccionar.HeaderText = "Seleccionar";
            this.Seleccionar.Name = "Seleccionar";
            this.Seleccionar.ReadOnly = true;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(1124, 430);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(114, 20);
            this.lblTotal.TabIndex = 7;
            this.lblTotal.Text = "Total Registros:";
            // 
            // ChkSeleccionar
            // 
            this.ChkSeleccionar.AutoSize = true;
            this.ChkSeleccionar.Location = new System.Drawing.Point(15, 435);
            this.ChkSeleccionar.Name = "ChkSeleccionar";
            this.ChkSeleccionar.Size = new System.Drawing.Size(115, 24);
            this.ChkSeleccionar.TabIndex = 6;
            this.ChkSeleccionar.Text = "Seleccionar";
            this.ChkSeleccionar.UseVisualStyleBackColor = true;
            this.ChkSeleccionar.CheckedChanged += new System.EventHandler(this.ChkSeleccionar_CheckedChanged);
            // 
            // btnActivar
            // 
            this.btnActivar.BackColor = System.Drawing.Color.ForestGreen;
            this.btnActivar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnActivar.FlatAppearance.BorderSize = 0;
            this.btnActivar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.btnActivar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivar.ForeColor = System.Drawing.Color.White;
            this.btnActivar.Location = new System.Drawing.Point(389, 421);
            this.btnActivar.Name = "btnActivar";
            this.btnActivar.Size = new System.Drawing.Size(104, 38);
            this.btnActivar.TabIndex = 5;
            this.btnActivar.Text = "Activar";
            this.btnActivar.UseVisualStyleBackColor = false;
            this.btnActivar.Click += new System.EventHandler(this.btnActivar_Click);
            // 
            // BtnDesactivar
            // 
            this.BtnDesactivar.BackColor = System.Drawing.Color.Teal;
            this.BtnDesactivar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BtnDesactivar.FlatAppearance.BorderSize = 0;
            this.BtnDesactivar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.BtnDesactivar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDesactivar.ForeColor = System.Drawing.Color.White;
            this.BtnDesactivar.Location = new System.Drawing.Point(569, 421);
            this.BtnDesactivar.Name = "BtnDesactivar";
            this.BtnDesactivar.Size = new System.Drawing.Size(104, 38);
            this.BtnDesactivar.TabIndex = 4;
            this.BtnDesactivar.Text = "Desactivar";
            this.BtnDesactivar.UseVisualStyleBackColor = false;
            this.BtnDesactivar.Click += new System.EventHandler(this.BtnDesactivar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Crimson;
            this.btnEliminar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(48)))), ((int)(((byte)(230)))));
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(749, 421);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(104, 38);
            this.btnEliminar.TabIndex = 3;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // DgvListado
            // 
            this.DgvListado.AllowUserToAddRows = false;
            this.DgvListado.AllowUserToDeleteRows = false;
            this.DgvListado.AllowUserToOrderColumns = true;
            this.DgvListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Seleccionar});
            this.DgvListado.Location = new System.Drawing.Point(15, 56);
            this.DgvListado.Name = "DgvListado";
            this.DgvListado.ReadOnly = true;
            this.DgvListado.Size = new System.Drawing.Size(1254, 333);
            this.DgvListado.TabIndex = 2;
            this.DgvListado.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvListado_CellContentClick);
            this.DgvListado.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvListado_CellDoubleClick);
            // 
            // tabConsulta
            // 
            this.tabConsulta.Controls.Add(this.lblTotal);
            this.tabConsulta.Controls.Add(this.ChkSeleccionar);
            this.tabConsulta.Controls.Add(this.btnActivar);
            this.tabConsulta.Controls.Add(this.BtnDesactivar);
            this.tabConsulta.Controls.Add(this.btnEliminar);
            this.tabConsulta.Controls.Add(this.DgvListado);
            this.tabConsulta.Controls.Add(this.BtnBuscar);
            this.tabConsulta.Controls.Add(this.TxtBuscar);
            this.tabConsulta.Location = new System.Drawing.Point(4, 29);
            this.tabConsulta.Name = "tabConsulta";
            this.tabConsulta.Padding = new System.Windows.Forms.Padding(3);
            this.tabConsulta.Size = new System.Drawing.Size(1283, 504);
            this.tabConsulta.TabIndex = 0;
            this.tabConsulta.Text = "Consulta";
            this.tabConsulta.UseVisualStyleBackColor = true;
            // 
            // TabPrincipal
            // 
            this.TabPrincipal.Controls.Add(this.tabConsulta);
            this.TabPrincipal.Controls.Add(this.tabMantenimiento);
            this.TabPrincipal.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TabPrincipal.Location = new System.Drawing.Point(12, 108);
            this.TabPrincipal.Name = "TabPrincipal";
            this.TabPrincipal.SelectedIndex = 0;
            this.TabPrincipal.Size = new System.Drawing.Size(1291, 537);
            this.TabPrincipal.TabIndex = 4;
            // 
            // Titulo
            // 
            this.Titulo.AutoSize = true;
            this.Titulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Titulo.Font = new System.Drawing.Font("Century Gothic", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Titulo.ForeColor = System.Drawing.Color.White;
            this.Titulo.Location = new System.Drawing.Point(0, 0);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(550, 77);
            this.Titulo.TabIndex = 0;
            this.Titulo.Text = "Modulo Articulos";
            this.Titulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Titulo.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SteelBlue;
            this.panel2.Controls.Add(this.Titulo);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1317, 100);
            this.panel2.TabIndex = 3;
            // 
            // FrmArticulo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1317, 657);
            this.Controls.Add(this.TabPrincipal);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmArticulo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "15";
            this.Load += new System.EventHandler(this.FrmArticulo_Load);
            this.tabMantenimiento.ResumeLayout(false);
            this.tabMantenimiento.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureCodigoBarras)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureDelProducto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvListado)).EndInit();
            this.tabConsulta.ResumeLayout(false);
            this.tabConsulta.PerformLayout();
            this.TabPrincipal.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.TextBox TxtDescripcion;
        private System.Windows.Forms.TextBox TxtCodigo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label LblCódigo;
        private System.Windows.Forms.TabPage tabMantenimiento;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnBuscar;
        private System.Windows.Forms.TextBox TxtBuscar;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Seleccionar;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.CheckBox ChkSeleccionar;
        private System.Windows.Forms.Button btnActivar;
        private System.Windows.Forms.Button BtnDesactivar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView DgvListado;
        private System.Windows.Forms.TabPage tabConsulta;
        private System.Windows.Forms.TabControl TabPrincipal;
        private System.Windows.Forms.Label Titulo;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox ComboBoxCategoria;
        private System.Windows.Forms.TextBox TxtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label LblCategoria;
        private System.Windows.Forms.TextBox TxtImagenURL;
        private System.Windows.Forms.Label LblImagenUrl;
        private System.Windows.Forms.Label LblStock;
        private System.Windows.Forms.TextBox TxtPrecio;
        private System.Windows.Forms.Label LblPrecio;
        private System.Windows.Forms.TextBox TxtStock;
        private System.Windows.Forms.PictureBox PictureCodigoBarras;
        private System.Windows.Forms.PictureBox PictureDelProducto;
        private System.Windows.Forms.Label LblVistaPreviaProducto;
        private System.Windows.Forms.Label LblCodigoDeBarras;
        private System.Windows.Forms.Button BtnGenerarCodigo;
        private System.Windows.Forms.Button BtnGuardarCodigo;
        private System.Windows.Forms.Button BtnSeleccionarImagen;
    }
}