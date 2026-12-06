using System;
using System.Collections.Generic;
using System.Text;

namespace Tarea1Semana6.Datos.Modelos
{
    internal class ProductoRepositorio : Repositorio<Product>
    {
        public List<ProductoVista> Consultar(int? categoriaId = null, string? texto = null)
        {
            using var db = new AdventureWorksContext();
            var q = db.Products.AsQueryable();

            if (categoriaId is not null) q = q.Where(p => p.ProductCategoryId == categoriaId);
            if (!string.IsNullOrWhiteSpace(texto))
                q = q.Where(p => p.Name.Contains(texto) || p.ProductNumber.Contains(texto));

            return q.OrderBy(p => p.Name)
                    .Select(p => new ProductoVista(
                        p.ProductId, p.Name, p.ProductNumber, p.Color, p.StandardCost, p.ListPrice,
                        p.ProductCategoryId, p.ProductCategory!.Name,
                        p.ProductModelId, p.ProductModel!.Name))
                    .ToList();
        }
    }
}
