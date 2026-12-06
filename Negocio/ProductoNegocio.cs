using System;
using System.Collections.Generic;
using System.Text;
using Tarea1Semana6.Datos;
using Tarea1Semana6.Datos.Modelos;

namespace Tarea1Semana6.Negocio
{
    public class ProductoNegocio
    {
        private readonly ProductoRepositorio _repo = new();
        private readonly Repositorio<ProductCategory> _categorias = new();
        private readonly Repositorio<ProductModel> _modelos = new();

        public List<ProductoVista> Listar(int? categoriaId = null, string? texto = null)
            => _repo.Consultar(categoriaId, texto?.Trim());

        public List<ProductCategory> Categorias() => _categorias.Listar().OrderBy(c => c.Name).ToList();
        public List<ProductModel> Modelos() => _modelos.Listar().OrderBy(m => m.Name).ToList();

        public void Guardar(Product p)
        {
            p.Name = p.Name.Trim();
            p.ProductNumber = p.ProductNumber.Trim();
            p.Color = string.IsNullOrWhiteSpace(p.Color) ? null : p.Color.Trim();

            if (p.Name == "" || p.ProductNumber == "")
                throw new ArgumentException("El nombre y el número de producto son obligatorios.");
            if (p.ProductCategoryId is null || p.ProductModelId is null)
                throw new ArgumentException("Seleccione la categoría y el modelo.");

            if (p.ProductId == 0)
            {
                p.SellStartDate = DateTime.Now;
                _repo.Agregar(p);
            }
            else
            {
                _repo.Actualizar(p.ProductId, e =>
                {
                    e.Name = p.Name;
                    e.ProductNumber = p.ProductNumber;
                    e.Color = p.Color;
                    e.StandardCost = p.StandardCost;
                    e.ListPrice = p.ListPrice;
                    e.ProductCategoryId = p.ProductCategoryId;
                    e.ProductModelId = p.ProductModelId;
                    e.ModifiedDate = DateTime.Now;
                });
            }
        }

        public void Eliminar(int id) => _repo.Eliminar(id);
    }
}
