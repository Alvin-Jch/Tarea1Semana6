using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Tarea1Semana6.Negocio;

namespace Tarea1Semana6.Presentacion
{
    public partial class FrmCategorias : Form
    {
        private readonly CategoriaNegocio _negocio = new();
        private int _id;
        public FrmCategorias()
        {
            InitializeComponent();
        }
        private void FrmCategorias_Load(object sender, EventArgs e) => Cargar();

        private void Cargar()
        {
            dgvCategorias.DataSource = _negocio.Listar()
                .Select(c => new { Id = c.ProductCategoryId, Nombre = c.Name })
                .ToList();
            Nuevo();
        }
        private void Nuevo()
        {
            _id = 0;
            txtNombre.Clear();
            txtNombre.Focus();
        }
        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var fila = dgvCategorias.Rows[e.RowIndex];
            _id = (int)fila.Cells["Id"].Value;
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
        }
        private void btnNuevo_Click(object sender, EventArgs e) => Nuevo();

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Errores.Ejecutar(() => _negocio.Guardar(_id, txtNombre.Text), "Categoría guardada."))
            {
                Cargar();
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_id == 0 || !Errores.Confirmar("¿Eliminar la categoría seleccionada?")) return;
            if (Errores.Ejecutar(() => _negocio.Eliminar(_id), "Categoría eliminada."))
            {
                Cargar();
            }
        }
    }
}
