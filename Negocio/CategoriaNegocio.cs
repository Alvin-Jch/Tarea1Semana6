using System;
using System.Collections.Generic;
using System.Text;
using Tarea1Semana6.Datos;
using Tarea1Semana6.Datos.Modelos;

namespace Tarea1Semana6.Negocio
{
    public class CategoriaNegocio
    {
        private readonly Repositorio<ProductCategory> _repo = new();

        public List<ProductCategory> Listar() => _repo.Listar().OrderBy(c => c.Name).ToList();
        //id = 0 crea una categoria nueva y cuando no crea otro valor la actualiza.
        public void Guardar(int id, string nombre)
        {
            nombre = nombre.Trim();
            if (nombre == "") throw new ArgumentException("El nombre de la categoria es obligatorio.");

            if (id == 0) _repo.Agregar(new ProductCategory { Name = nombre });
            else _repo.Actualizar(id, c => { c.Name = nombre; c.ModifiedDate = DateTime.Now; });
        }

        public void Eliminar(int id) => _repo.Eliminar(id);
    }
}
