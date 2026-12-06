using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using Tarea1Semana6.Datos.Modelos;
using Tarea1Semana6.Datos;
using Tarea1Semana6.Negocio;

namespace Tarea1Semana6.Presentacion
{
        public partial class FrmReporte : Form
        {
            private readonly ProductoNegocio _negocio = new();
            private readonly PrintDocument _doc = new();
            private List<ProductoVista> _datos = new();
            private int _fila;
            private int _pagina;
            private readonly string _rutaLogo = Path.Combine(AppContext.BaseDirectory, "logo.png");

            public FrmReporte()
            {
                InitializeComponent();
                _doc.BeginPrint += (s, e) => _fila = _pagina = 0;
                _doc.PrintPage += ImprimirPagina;
            }

            private void FrmReporte_Load(object sender, EventArgs e)
            {
                var categorias = _negocio.Categorias();
                categorias.Insert(0, new ProductCategory { ProductCategoryId = 0, Name = "(Todas)" });
                cboCategoria.DisplayMember = "Name";
                cboCategoria.ValueMember = "ProductCategoryId";
                cboCategoria.DataSource = categorias;
                Filtrar(this, EventArgs.Empty);
            }

            //Recarga el reporte aplicando los filtros de categoria y texto
            private void Filtrar(object? sender, EventArgs e)
            {
                int? categoria = cboCategoria.SelectedValue is int id && id != 0 ? id : null;
                _datos = _negocio.Listar(categoria, txtBuscar.Text);
                dgvReporte.DataSource = _datos;
                lblTotal.Text = $"Total: {_datos.Count} productos";
            }

            // Exporta en Excel
            private static string Csv(string? s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";

            private void btnExportar_Click(object sender, EventArgs e)
            {
                using var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "reporte_productos.csv" };
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var lineas = new List<string> { "Nombre;Número;Color;Categoría;Modelo;Costo;Precio" };
                lineas.AddRange(_datos.Select(p => string.Join(";",
                    Csv(p.Nombre), Csv(p.Numero), Csv(p.Color), Csv(p.Categoria), Csv(p.Modelo),
                    p.Costo.ToString("F2"), p.Precio.ToString("F2"))));

                Errores.Ejecutar(() => File.WriteAllLines(dlg.FileName, lineas, new UTF8Encoding(true)), "Reporte exportado.");
            }

            // Para imprimir
            private void btnImprimir_Click(object sender, EventArgs e)
            {
                using var vista = new PrintPreviewDialog { Document = _doc, WindowState = FormWindowState.Maximized };
                vista.ShowDialog();
            }

            private void ImprimirPagina(object? sender, PrintPageEventArgs e)
            {
                var g = e.Graphics!;
                var m = e.MarginBounds;
                using var fTitulo = new Font("Segoe UI", 16, FontStyle.Bold);
                using var fNormal = new Font("Segoe UI", 9);
                using var fNegrita = new Font("Segoe UI", 9, FontStyle.Bold);
                using var formato = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

                // Encabezado con un logotipo
                float y = m.Top;
                if (File.Exists(_rutaLogo))
                {
                    using var logo = Image.FromFile(_rutaLogo);
                    g.DrawImage(logo, m.Left, y, 50, 50);
                }
                g.DrawString("Reporte de Productos - AdventureWorks", fTitulo, Brushes.Black, m.Left + 60, y + 10);
                y += 65;

                var cols = new (string Titulo, float X, float Ancho)[]
                {
                ("Nombre", m.Left, 230), ("Número", m.Left + 235, 100),
                ("Categoría", m.Left + 340, 170), ("Precio", m.Left + 515, 100)
                };
                foreach (var c in cols) g.DrawString(c.Titulo, fNegrita, Brushes.Black, new RectangleF(c.X, y, c.Ancho, 18), formato);
                y += 20;
                g.DrawLine(Pens.Black, m.Left, y, m.Right, y);
                y += 4;

                // Filas
                while (_fila < _datos.Count && y + 20 < m.Bottom - 25)
                {
                    var p = _datos[_fila++];
                    var valores = new[] { p.Nombre, p.Numero, p.Categoria ?? "", p.Precio.ToString("C2") };
                    for (int i = 0; i < cols.Length; i++)
                        g.DrawString(valores[i], fNormal, Brushes.Black, new RectangleF(cols[i].X, y, cols[i].Ancho, 18), formato);
                    y += 20;
                }

                // Pie con un numero de pagina
                _pagina++;
                g.DrawString($"Página {_pagina}", fNormal, Brushes.Black, m.Right - 60, m.Bottom - 15);
                e.HasMorePages = _fila < _datos.Count;
            }
        }
    }
