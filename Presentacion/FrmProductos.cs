using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Tarea1Semana6.Datos;
using Tarea1Semana6.Datos.Modelos;
using Tarea1Semana6.Negocio;

namespace Tarea1Semana6.Presentacion
{
    public partial class FrmProductos : Form
    {
        private readonly ProductoNegocio _negocio = new(); // Ajusta al nombre exacto de la clase de negocio
        private int _id;
        public FrmProductos()
        {
            InitializeComponent();
        }
        private void FrmProductos_Load(object sender, EventArgs e)
        {
            cboCategoria.DisplayMember = "Name";
            cboCategoria.ValueMember = "ProductCategoryId";
            cboCategoria.DataSource = _negocio.Categorias();

            cboModelo.DisplayMember = "Name";
            cboModelo.ValueMember = "ProductModelId";
            cboModelo.DataSource = _negocio.Modelos();

            Cargar();
        }
        private void Cargar()
        {
            dgvProductos.DataSource = _negocio.Listar();
            Nuevo();
        }
        private void Nuevo()
        {
            _id = 0;
            txtNombre.Clear();
            txtNumero.Clear();
            txtColor.Clear();
            nudCosto.Value = 0;
            nudPrecio.Value = 0;
            cboCategoria.SelectedIndex = -1;
            cboModelo.SelectedIndex = -1;
            txtNombre.Focus();
        }
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvProductos.Rows[e.RowIndex].DataBoundItem is not ProductoVista p) return;

            _id = p.Id;
            txtNombre.Text = p.Nombre;
            txtNumero.Text = p.Numero;
            txtColor.Text = p.Color ?? string.Empty;
            nudCosto.Value = Math.Min(Math.Max(p.Costo, nudCosto.Minimum), nudCosto.Maximum);
            nudPrecio.Value = Math.Min(Math.Max(p.Precio, nudPrecio.Minimum), nudPrecio.Maximum);
            cboCategoria.SelectedValue = p.CategoriaId ?? -1;
            cboModelo.SelectedValue = p.ModeloId ?? -1;
        }
        private void btnNuevo_Click(object sender, EventArgs e) => Nuevo();

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var producto = new Product
            {
                ProductId = _id,
                Name = txtNombre.Text,
                ProductNumber = txtNumero.Text,
                Color = string.IsNullOrWhiteSpace(txtColor.Text) ? null : txtColor.Text.Trim(),
                StandardCost = nudCosto.Value,
                ListPrice = nudPrecio.Value,
                ProductCategoryId = cboCategoria.SelectedValue is int catId ? catId : null,
                ProductModelId = cboModelo.SelectedValue is int modId ? modId : null
            };

            if (Errores.Ejecutar(() => _negocio.Guardar(producto), "Producto guardado."))
            {
                Cargar();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_id == 0 || !Errores.Confirmar("¿Eliminar el producto seleccionado?")) return;
            if (Errores.Ejecutar(() => _negocio.Eliminar(_id), "Producto eliminado."))
            {
                Cargar();
            }
        }
    }
}
