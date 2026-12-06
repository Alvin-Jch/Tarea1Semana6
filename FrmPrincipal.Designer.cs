namespace Tarea1Semana6
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCategorias = new Button();
            btnProductos = new Button();
            btnReporte = new Button();
            SuspendLayout();
            //
            // btnCategorias
            //
            btnCategorias.Location = new Point(50, 25);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(200, 45);
            btnCategorias.TabIndex = 0;
            btnCategorias.Text = "Categorías";
            btnCategorias.UseVisualStyleBackColor = true;
            btnCategorias.Click += btnCategorias_Click;
            //
            // btnProductos
            //
            btnProductos.Location = new Point(50, 85);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(200, 45);
            btnProductos.TabIndex = 1;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            //
            // btnReporte
            //
            btnReporte.Location = new Point(50, 145);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(200, 45);
            btnReporte.TabIndex = 2;
            btnReporte.Text = "Reporte de productos";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            //
            // FrmPrincipal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 215);
            Controls.Add(btnCategorias);
            Controls.Add(btnProductos);
            Controls.Add(btnReporte);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdventureWorks - Menú principal";
            ResumeLayout(false);
        }

        #endregion

        private Button btnCategorias;
        private Button btnProductos;
        private Button btnReporte;
    }
}
