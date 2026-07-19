namespace Sistema.Presentacion
{
    partial class Dashboard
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Roles = new System.Windows.Forms.Button();
            this.Iconos = new System.Windows.Forms.ImageList(this.components);
            this.LblNombreUsuario = new System.Windows.Forms.Label();
            this.BtnCliente = new System.Windows.Forms.Button();
            this.BtnSalir = new System.Windows.Forms.Button();
            this.BtnVentas = new System.Windows.Forms.Button();
            this.BtnProveedores = new System.Windows.Forms.Button();
            this.BtnIngresos = new System.Windows.Forms.Button();
            this.BtnUsuario = new System.Windows.Forms.Button();
            this.BtnArticulo = new System.Windows.Forms.Button();
            this.BtnCategoria = new System.Windows.Forms.Button();
            this.PnlPrincipal = new System.Windows.Forms.Panel();
            this.BtnMinimizar = new System.Windows.Forms.PictureBox();
            this.BtnCerrar = new System.Windows.Forms.PictureBox();
            this.BtnMaximizar = new System.Windows.Forms.PictureBox();
            this.BtnRestaurar = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BtnMinimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnCerrar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnMaximizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnRestaurar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(207, 100);
            this.panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Sistema.Presentacion.Properties.Resources.Logo__1_;
            this.pictureBox1.Location = new System.Drawing.Point(3, -47);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(200, 200);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.PowderBlue;
            this.panel2.Controls.Add(this.Roles);
            this.panel2.Controls.Add(this.LblNombreUsuario);
            this.panel2.Controls.Add(this.BtnCliente);
            this.panel2.Controls.Add(this.BtnSalir);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.BtnVentas);
            this.panel2.Controls.Add(this.BtnProveedores);
            this.panel2.Controls.Add(this.BtnIngresos);
            this.panel2.Controls.Add(this.BtnUsuario);
            this.panel2.Controls.Add(this.BtnArticulo);
            this.panel2.Controls.Add(this.BtnCategoria);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.ForeColor = System.Drawing.Color.Crimson;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(207, 885);
            this.panel2.TabIndex = 0;
            this.panel2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel2_MouseDown);
            // 
            // Roles
            // 
            this.Roles.BackColor = System.Drawing.Color.PowderBlue;
            this.Roles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Roles.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.Roles.FlatAppearance.BorderSize = 0;
            this.Roles.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.Roles.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.Roles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Roles.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Roles.ForeColor = System.Drawing.Color.Black;
            this.Roles.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Roles.ImageKey = "manage_accounts_50dp_000000_FILL0_wght400_GRAD0_opsz48.png";
            this.Roles.ImageList = this.Iconos;
            this.Roles.Location = new System.Drawing.Point(20, 650);
            this.Roles.Name = "Roles";
            this.Roles.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.Roles.Size = new System.Drawing.Size(175, 40);
            this.Roles.TabIndex = 18;
            this.Roles.Text = "   Rol";
            this.Roles.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Roles.UseVisualStyleBackColor = false;
            this.Roles.Click += new System.EventHandler(this.button1_Click);
            // 
            // Iconos
            // 
            this.Iconos.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("Iconos.ImageStream")));
            this.Iconos.TransparentColor = System.Drawing.Color.Transparent;
            this.Iconos.Images.SetKeyName(0, "agregar-producto.png");
            this.Iconos.Images.SetKeyName(1, "agregar-usuario.png");
            this.Iconos.Images.SetKeyName(2, "carrito-de-compras.png");
            this.Iconos.Images.SetKeyName(3, "menu.png");
            this.Iconos.Images.SetKeyName(4, "menu-principal.png");
            this.Iconos.Images.SetKeyName(5, "nueva-cuenta.png");
            this.Iconos.Images.SetKeyName(6, "proveedor.png");
            this.Iconos.Images.SetKeyName(7, "productos-de-limpieza.png");
            this.Iconos.Images.SetKeyName(8, "close_50dp_E3E3E3_FILL0_wght400_GRAD0_opsz48.png");
            this.Iconos.Images.SetKeyName(9, "category_50dp_000000_FILL0_wght400_GRAD0_opsz48.png");
            this.Iconos.Images.SetKeyName(10, "box_add_50dp_000000_FILL0_wght400_GRAD0_opsz48.png");
            this.Iconos.Images.SetKeyName(11, "browse_50dp_000000_FILL0_wght400_GRAD0_opsz48.png");
            this.Iconos.Images.SetKeyName(12, "logout_50dp_000000_FILL0_wght400_GRAD0_opsz48.png");
            this.Iconos.Images.SetKeyName(13, "person_50dp_000000_FILL0_wght400_GRAD0_opsz48.png");
            this.Iconos.Images.SetKeyName(14, "person_celebrate_50dp_000000_FILL0_wght400_GRAD0_opsz48.png");
            this.Iconos.Images.SetKeyName(15, "shopping_cart_checkout_50dp_000000_FILL0_wght400_GRAD0_opsz48.png");
            this.Iconos.Images.SetKeyName(16, "trolley_50dp_000000_FILL0_wght400_GRAD0_opsz48.png");
            this.Iconos.Images.SetKeyName(17, "manage_accounts_50dp_000000_FILL0_wght400_GRAD0_opsz48.png");
            // 
            // LblNombreUsuario
            // 
            this.LblNombreUsuario.Font = new System.Drawing.Font("Century Gothic", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblNombreUsuario.ForeColor = System.Drawing.Color.MidnightBlue;
            this.LblNombreUsuario.Location = new System.Drawing.Point(16, 159);
            this.LblNombreUsuario.Name = "LblNombreUsuario";
            this.LblNombreUsuario.Size = new System.Drawing.Size(184, 53);
            this.LblNombreUsuario.TabIndex = 17;
            this.LblNombreUsuario.Text = "Hola, \r\nNombre de Usuario";
            // 
            // BtnCliente
            // 
            this.BtnCliente.BackColor = System.Drawing.Color.PowderBlue;
            this.BtnCliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCliente.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.BtnCliente.FlatAppearance.BorderSize = 0;
            this.BtnCliente.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.BtnCliente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.BtnCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCliente.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCliente.ForeColor = System.Drawing.Color.Black;
            this.BtnCliente.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnCliente.ImageKey = "person_celebrate_50dp_000000_FILL0_wght400_GRAD0_opsz48.png";
            this.BtnCliente.ImageList = this.Iconos;
            this.BtnCliente.Location = new System.Drawing.Point(20, 537);
            this.BtnCliente.Name = "BtnCliente";
            this.BtnCliente.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.BtnCliente.Size = new System.Drawing.Size(150, 40);
            this.BtnCliente.TabIndex = 16;
            this.BtnCliente.Text = "   Cliente";
            this.BtnCliente.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnCliente.UseVisualStyleBackColor = false;
            this.BtnCliente.Click += new System.EventHandler(this.BtnCliente_Click);
            // 
            // BtnSalir
            // 
            this.BtnSalir.BackColor = System.Drawing.Color.PowderBlue;
            this.BtnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSalir.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.BtnSalir.FlatAppearance.BorderSize = 0;
            this.BtnSalir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.BtnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.BtnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSalir.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSalir.ForeColor = System.Drawing.Color.Black;
            this.BtnSalir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnSalir.ImageKey = "logout_50dp_000000_FILL0_wght400_GRAD0_opsz48.png";
            this.BtnSalir.ImageList = this.Iconos;
            this.BtnSalir.Location = new System.Drawing.Point(20, 762);
            this.BtnSalir.Name = "BtnSalir";
            this.BtnSalir.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.BtnSalir.Size = new System.Drawing.Size(150, 40);
            this.BtnSalir.TabIndex = 15;
            this.BtnSalir.Text = "   Salir";
            this.BtnSalir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnSalir.UseVisualStyleBackColor = false;
            this.BtnSalir.Click += new System.EventHandler(this.BtnSalir_Click);
            // 
            // BtnVentas
            // 
            this.BtnVentas.BackColor = System.Drawing.Color.PowderBlue;
            this.BtnVentas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnVentas.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.BtnVentas.FlatAppearance.BorderSize = 0;
            this.BtnVentas.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.BtnVentas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.BtnVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnVentas.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnVentas.ForeColor = System.Drawing.Color.Black;
            this.BtnVentas.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnVentas.ImageKey = "shopping_cart_checkout_50dp_000000_FILL0_wght400_GRAD0_opsz48.png";
            this.BtnVentas.ImageList = this.Iconos;
            this.BtnVentas.Location = new System.Drawing.Point(20, 427);
            this.BtnVentas.Name = "BtnVentas";
            this.BtnVentas.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.BtnVentas.Size = new System.Drawing.Size(150, 40);
            this.BtnVentas.TabIndex = 14;
            this.BtnVentas.Text = "   Ventas";
            this.BtnVentas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnVentas.UseVisualStyleBackColor = false;
            this.BtnVentas.Click += new System.EventHandler(this.BtnVentas_Click);
            // 
            // BtnProveedores
            // 
            this.BtnProveedores.BackColor = System.Drawing.Color.PowderBlue;
            this.BtnProveedores.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnProveedores.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.BtnProveedores.FlatAppearance.BorderSize = 0;
            this.BtnProveedores.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.BtnProveedores.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.BtnProveedores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnProveedores.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnProveedores.ForeColor = System.Drawing.Color.Black;
            this.BtnProveedores.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnProveedores.ImageKey = "trolley_50dp_000000_FILL0_wght400_GRAD0_opsz48.png";
            this.BtnProveedores.ImageList = this.Iconos;
            this.BtnProveedores.Location = new System.Drawing.Point(20, 592);
            this.BtnProveedores.Name = "BtnProveedores";
            this.BtnProveedores.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.BtnProveedores.Size = new System.Drawing.Size(175, 40);
            this.BtnProveedores.TabIndex = 13;
            this.BtnProveedores.Text = "   Proveedores";
            this.BtnProveedores.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnProveedores.UseVisualStyleBackColor = false;
            this.BtnProveedores.Click += new System.EventHandler(this.BtnProveedores_Click);
            // 
            // BtnIngresos
            // 
            this.BtnIngresos.BackColor = System.Drawing.Color.PowderBlue;
            this.BtnIngresos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnIngresos.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.BtnIngresos.FlatAppearance.BorderSize = 0;
            this.BtnIngresos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.BtnIngresos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.BtnIngresos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnIngresos.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnIngresos.ForeColor = System.Drawing.Color.Black;
            this.BtnIngresos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnIngresos.ImageKey = "box_add_50dp_000000_FILL0_wght400_GRAD0_opsz48.png";
            this.BtnIngresos.ImageList = this.Iconos;
            this.BtnIngresos.Location = new System.Drawing.Point(20, 372);
            this.BtnIngresos.Name = "BtnIngresos";
            this.BtnIngresos.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.BtnIngresos.Size = new System.Drawing.Size(150, 40);
            this.BtnIngresos.TabIndex = 12;
            this.BtnIngresos.Text = "   Ingresos";
            this.BtnIngresos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnIngresos.UseVisualStyleBackColor = false;
            this.BtnIngresos.Click += new System.EventHandler(this.BtnIngresos_Click);
            // 
            // BtnUsuario
            // 
            this.BtnUsuario.BackColor = System.Drawing.Color.PowderBlue;
            this.BtnUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnUsuario.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.BtnUsuario.FlatAppearance.BorderSize = 0;
            this.BtnUsuario.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.BtnUsuario.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.BtnUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnUsuario.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnUsuario.ForeColor = System.Drawing.Color.Black;
            this.BtnUsuario.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnUsuario.ImageKey = "person_50dp_000000_FILL0_wght400_GRAD0_opsz48.png";
            this.BtnUsuario.ImageList = this.Iconos;
            this.BtnUsuario.Location = new System.Drawing.Point(20, 482);
            this.BtnUsuario.Name = "BtnUsuario";
            this.BtnUsuario.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.BtnUsuario.Size = new System.Drawing.Size(150, 40);
            this.BtnUsuario.TabIndex = 11;
            this.BtnUsuario.Text = "   Usuario";
            this.BtnUsuario.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnUsuario.UseVisualStyleBackColor = false;
            this.BtnUsuario.Click += new System.EventHandler(this.BtnUsuario_Click);
            // 
            // BtnArticulo
            // 
            this.BtnArticulo.BackColor = System.Drawing.Color.PowderBlue;
            this.BtnArticulo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnArticulo.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.BtnArticulo.FlatAppearance.BorderSize = 0;
            this.BtnArticulo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.BtnArticulo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.BtnArticulo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnArticulo.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnArticulo.ForeColor = System.Drawing.Color.Black;
            this.BtnArticulo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnArticulo.ImageKey = "category_50dp_000000_FILL0_wght400_GRAD0_opsz48.png";
            this.BtnArticulo.ImageList = this.Iconos;
            this.BtnArticulo.Location = new System.Drawing.Point(20, 317);
            this.BtnArticulo.Name = "BtnArticulo";
            this.BtnArticulo.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.BtnArticulo.Size = new System.Drawing.Size(150, 40);
            this.BtnArticulo.TabIndex = 10;
            this.BtnArticulo.Text = "   Articulos";
            this.BtnArticulo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnArticulo.UseVisualStyleBackColor = false;
            this.BtnArticulo.Click += new System.EventHandler(this.button7_Click);
            // 
            // BtnCategoria
            // 
            this.BtnCategoria.BackColor = System.Drawing.Color.PowderBlue;
            this.BtnCategoria.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCategoria.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.BtnCategoria.FlatAppearance.BorderSize = 0;
            this.BtnCategoria.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.BtnCategoria.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.BtnCategoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCategoria.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCategoria.ForeColor = System.Drawing.Color.Black;
            this.BtnCategoria.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnCategoria.ImageKey = "browse_50dp_000000_FILL0_wght400_GRAD0_opsz48.png";
            this.BtnCategoria.ImageList = this.Iconos;
            this.BtnCategoria.Location = new System.Drawing.Point(20, 262);
            this.BtnCategoria.Name = "BtnCategoria";
            this.BtnCategoria.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.BtnCategoria.Size = new System.Drawing.Size(150, 40);
            this.BtnCategoria.TabIndex = 3;
            this.BtnCategoria.Text = "  Categorias";
            this.BtnCategoria.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnCategoria.UseVisualStyleBackColor = false;
            this.BtnCategoria.Click += new System.EventHandler(this.BtnCategoria_Click);
            // 
            // PnlPrincipal
            // 
            this.PnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlPrincipal.Location = new System.Drawing.Point(207, 0);
            this.PnlPrincipal.Name = "PnlPrincipal";
            this.PnlPrincipal.Size = new System.Drawing.Size(1314, 885);
            this.PnlPrincipal.TabIndex = 1;
            this.PnlPrincipal.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlPrincipal_Paint);
            this.PnlPrincipal.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PnlPrincipal_MouseDown);
            // 
            // BtnMinimizar
            // 
            this.BtnMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnMinimizar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnMinimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnMinimizar.Image = global::Sistema.Presentacion.Properties.Resources.check_indeterminate_small_50dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            this.BtnMinimizar.Location = new System.Drawing.Point(1388, 32);
            this.BtnMinimizar.Name = "BtnMinimizar";
            this.BtnMinimizar.Size = new System.Drawing.Size(25, 25);
            this.BtnMinimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnMinimizar.TabIndex = 5;
            this.BtnMinimizar.TabStop = false;
            this.BtnMinimizar.Click += new System.EventHandler(this.BtnMinimizar_Click);
            // 
            // BtnCerrar
            // 
            this.BtnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnCerrar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCerrar.Image = global::Sistema.Presentacion.Properties.Resources.close_50dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            this.BtnCerrar.Location = new System.Drawing.Point(1468, 32);
            this.BtnCerrar.Name = "BtnCerrar";
            this.BtnCerrar.Size = new System.Drawing.Size(25, 25);
            this.BtnCerrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnCerrar.TabIndex = 2;
            this.BtnCerrar.TabStop = false;
            this.BtnCerrar.Click += new System.EventHandler(this.BtnCerrar_Click);
            // 
            // BtnMaximizar
            // 
            this.BtnMaximizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnMaximizar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnMaximizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnMaximizar.Image = global::Sistema.Presentacion.Properties.Resources.fullscreen_50dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            this.BtnMaximizar.Location = new System.Drawing.Point(1428, 32);
            this.BtnMaximizar.Name = "BtnMaximizar";
            this.BtnMaximizar.Size = new System.Drawing.Size(25, 25);
            this.BtnMaximizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnMaximizar.TabIndex = 4;
            this.BtnMaximizar.TabStop = false;
            this.BtnMaximizar.Click += new System.EventHandler(this.BtnMaximizar_Click);
            // 
            // BtnRestaurar
            // 
            this.BtnRestaurar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnRestaurar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtnRestaurar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRestaurar.Image = global::Sistema.Presentacion.Properties.Resources.fullscreen_exit_50dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            this.BtnRestaurar.Location = new System.Drawing.Point(1428, 32);
            this.BtnRestaurar.Name = "BtnRestaurar";
            this.BtnRestaurar.Size = new System.Drawing.Size(25, 25);
            this.BtnRestaurar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnRestaurar.TabIndex = 3;
            this.BtnRestaurar.TabStop = false;
            this.BtnRestaurar.Click += new System.EventHandler(this.BtnRestaurar_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1521, 885);
            this.Controls.Add(this.BtnMinimizar);
            this.Controls.Add(this.BtnCerrar);
            this.Controls.Add(this.BtnMaximizar);
            this.Controls.Add(this.BtnRestaurar);
            this.Controls.Add(this.PnlPrincipal);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Dashboard_MouseDown);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.BtnMinimizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnCerrar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnMaximizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnRestaurar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button BtnCategoria;
        private System.Windows.Forms.ImageList Iconos;
        private System.Windows.Forms.Button BtnArticulo;
        private System.Windows.Forms.Button BtnVentas;
        private System.Windows.Forms.Button BtnProveedores;
        private System.Windows.Forms.Button BtnIngresos;
        private System.Windows.Forms.Button BtnUsuario;
        private System.Windows.Forms.Panel PnlPrincipal;
        private System.Windows.Forms.PictureBox BtnCerrar;
        private System.Windows.Forms.PictureBox BtnRestaurar;
        private System.Windows.Forms.PictureBox BtnMinimizar;
        private System.Windows.Forms.PictureBox BtnMaximizar;
        private System.Windows.Forms.Button BtnSalir;
        private System.Windows.Forms.Button BtnCliente;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label LblNombreUsuario;
        private System.Windows.Forms.Button Roles;
    }
}