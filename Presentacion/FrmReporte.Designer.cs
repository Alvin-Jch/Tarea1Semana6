namespace Tarea1Semana6.Presentacion
{
    partial class FrmReporte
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
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnActualizar = new Button();
            btnExportar = new Button();
            btnImprimir = new Button();
            lblTotal = new Label();
            dgvReporte = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            //
            lblCategoria.AutoSize = true; lblCategoria.Location = new Point(12, 17); lblCategoria.Name = "lblCategoria"; lblCategoria.Text = "Categoría:";
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList; cboCategoria.Location = new Point(80, 14); cboCategoria.Name = "cboCategoria"; cboCategoria.Size = new Size(200, 23); cboCategoria.TabIndex = 0;
            cboCategoria.SelectionChangeCommitted += Filtrar;
            lblBuscar.AutoSize = true; lblBuscar.Location = new Point(300, 17); lblBuscar.Name = "lblBuscar"; lblBuscar.Text = "Buscar:";
            txtBuscar.Location = new Point(350, 14); txtBuscar.Name = "txtBuscar"; txtBuscar.Size = new Size(200, 23); txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += Filtrar;
            btnActualizar.Location = new Point(570, 12); btnActualizar.Name = "btnActualizar"; btnActualizar.Size = new Size(80, 28); btnActualizar.TabIndex = 2; btnActualizar.Text = "Actualizar"; btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += Filtrar;
            btnExportar.Location = new Point(656, 12); btnExportar.Name = "btnExportar"; btnExportar.Size = new Size(90, 28); btnExportar.TabIndex = 3; btnExportar.Text = "Exportar CSV"; btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            btnImprimir.Location = new Point(752, 12); btnImprimir.Name = "btnImprimir"; btnImprimir.Size = new Size(90, 28); btnImprimir.TabIndex = 4; btnImprimir.Text = "Imprimir"; btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            //
            dgvReporte.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.Location = new Point(12, 50);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dgvReporte.RowHeadersVisible = false;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporte.Size = new Size(830, 410);
            dgvReporte.TabIndex = 5;
            //
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true; lblTotal.Location = new Point(12, 472); lblTotal.Name = "lblTotal"; lblTotal.Text = "Total: 0 productos";
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(854, 497);
            Controls.Add(lblCategoria); Controls.Add(cboCategoria);
            Controls.Add(lblBuscar); Controls.Add(txtBuscar);
            Controls.Add(btnActualizar); Controls.Add(btnExportar); Controls.Add(btnImprimir);
            Controls.Add(dgvReporte); Controls.Add(lblTotal);
            MinimumSize = new Size(870, 400);
            Name = "FrmReporte";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reporte de productos";
            Load += FrmReporte_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblCategoria; private ComboBox cboCategoria;
        private Label lblBuscar; private TextBox txtBuscar;
        private Button btnActualizar; private Button btnExportar; private Button btnImprimir;
        private Label lblTotal;
        private DataGridView dgvReporte;
    }
}
