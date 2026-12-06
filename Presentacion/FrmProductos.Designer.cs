namespace Tarea1Semana6.Presentacion
{
    partial class FrmProductos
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblNumero = new Label();
            txtNumero = new TextBox();
            lblColor = new Label();
            txtColor = new TextBox();
            lblCosto = new Label();
            nudCosto = new NumericUpDown();
            lblPrecio = new Label();
            nudPrecio = new NumericUpDown();
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            lblModelo = new Label();
            cboModelo = new ComboBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            dgvProductos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudCosto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            //
            // Fila 1: nombre, número, color
            //
            lblNombre.AutoSize = true; lblNombre.Location = new Point(12, 18); lblNombre.Name = "lblNombre"; lblNombre.Text = "Nombre:";
            txtNombre.Location = new Point(90, 15); txtNombre.MaxLength = 50; txtNombre.Name = "txtNombre"; txtNombre.Size = new Size(210, 23); txtNombre.TabIndex = 0;
            lblNumero.AutoSize = true; lblNumero.Location = new Point(320, 18); lblNumero.Name = "lblNumero"; lblNumero.Text = "Número:";
            txtNumero.Location = new Point(385, 15); txtNumero.MaxLength = 25; txtNumero.Name = "txtNumero"; txtNumero.Size = new Size(120, 23); txtNumero.TabIndex = 1;
            lblColor.AutoSize = true; lblColor.Location = new Point(525, 18); lblColor.Name = "lblColor"; lblColor.Text = "Color:";
            txtColor.Location = new Point(575, 15); txtColor.MaxLength = 15; txtColor.Name = "txtColor"; txtColor.Size = new Size(100, 23); txtColor.TabIndex = 2;
            //
            // Fila 2: costo, precio
            //
            lblCosto.AutoSize = true; lblCosto.Location = new Point(12, 53); lblCosto.Name = "lblCosto"; lblCosto.Text = "Costo:";
            nudCosto.DecimalPlaces = 2; nudCosto.Location = new Point(90, 50); nudCosto.Maximum = 1000000M; nudCosto.Name = "nudCosto"; nudCosto.Size = new Size(110, 23); nudCosto.TabIndex = 3;
            lblPrecio.AutoSize = true; lblPrecio.Location = new Point(220, 53); lblPrecio.Name = "lblPrecio"; lblPrecio.Text = "Precio:";
            nudPrecio.DecimalPlaces = 2; nudPrecio.Location = new Point(275, 50); nudPrecio.Maximum = 1000000M; nudPrecio.Name = "nudPrecio"; nudPrecio.Size = new Size(110, 23); nudPrecio.TabIndex = 4;
            //
            // Fila 3: categoría, modelo
            //
            lblCategoria.AutoSize = true; lblCategoria.Location = new Point(12, 88); lblCategoria.Name = "lblCategoria"; lblCategoria.Text = "Categoría:";
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList; cboCategoria.Location = new Point(90, 85); cboCategoria.Name = "cboCategoria"; cboCategoria.Size = new Size(210, 23); cboCategoria.TabIndex = 5;
            lblModelo.AutoSize = true; lblModelo.Location = new Point(320, 88); lblModelo.Name = "lblModelo"; lblModelo.Text = "Modelo:";
            cboModelo.DropDownStyle = ComboBoxStyle.DropDownList; cboModelo.Location = new Point(385, 85); cboModelo.Name = "cboModelo"; cboModelo.Size = new Size(290, 23); cboModelo.TabIndex = 6;
            //
            // Botones
            //
            btnNuevo.Location = new Point(710, 13); btnNuevo.Name = "btnNuevo"; btnNuevo.Size = new Size(90, 28); btnNuevo.TabIndex = 7; btnNuevo.Text = "Nuevo"; btnNuevo.UseVisualStyleBackColor = true; btnNuevo.Click += btnNuevo_Click;
            btnGuardar.Location = new Point(710, 48); btnGuardar.Name = "btnGuardar"; btnGuardar.Size = new Size(90, 28); btnGuardar.TabIndex = 8; btnGuardar.Text = "Guardar"; btnGuardar.UseVisualStyleBackColor = true; btnGuardar.Click += btnGuardar_Click;
            btnEliminar.Location = new Point(710, 83); btnEliminar.Name = "btnEliminar"; btnEliminar.Size = new Size(90, 28); btnEliminar.TabIndex = 9; btnEliminar.Text = "Eliminar"; btnEliminar.UseVisualStyleBackColor = true; btnEliminar.Click += btnEliminar_Click;
            //
            // dgvProductos
            //
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.Location = new Point(12, 125);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(796, 343);
            dgvProductos.TabIndex = 10;
            dgvProductos.CellClick += dgvProductos_CellClick;
            //
            // FrmProductos
            //
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 480);
            Controls.Add(lblNombre); Controls.Add(txtNombre);
            Controls.Add(lblNumero); Controls.Add(txtNumero);
            Controls.Add(lblColor); Controls.Add(txtColor);
            Controls.Add(lblCosto); Controls.Add(nudCosto);
            Controls.Add(lblPrecio); Controls.Add(nudPrecio);
            Controls.Add(lblCategoria); Controls.Add(cboCategoria);
            Controls.Add(lblModelo); Controls.Add(cboModelo);
            Controls.Add(btnNuevo); Controls.Add(btnGuardar); Controls.Add(btnEliminar);
            Controls.Add(dgvProductos);
            MinimumSize = new Size(836, 400);
            Name = "FrmProductos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Productos";
            Load += FrmProductos_Load;
            ((System.ComponentModel.ISupportInitialize)nudCosto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label lblNombre; private TextBox txtNombre;
        private Label lblNumero; private TextBox txtNumero;
        private Label lblColor; private TextBox txtColor;
        private Label lblCosto; private NumericUpDown nudCosto;
        private Label lblPrecio; private NumericUpDown nudPrecio;
        private Label lblCategoria; private ComboBox cboCategoria;
        private Label lblModelo; private ComboBox cboModelo;
        private Button btnNuevo; private Button btnGuardar; private Button btnEliminar;
        private DataGridView dgvProductos;
    }
}