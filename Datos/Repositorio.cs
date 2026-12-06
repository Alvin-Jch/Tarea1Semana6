using System;
using System.Collections.Generic;
using System.Text;
using Tarea1Semana6.Datos.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Tarea1Semana6.Datos
{
    public class Repositorio<T> where T : class
    {
        public List<T> Listar()
        {
            using var db = new AdventureWorksContext();
            return db.Set<T>().AsNoTracking().ToList();
        }
        public void Agregar(T entidad)
        {
            using var db = new AdventureWorksContext();
            db.Set<T>().Add(entidad);
            Guardar(db);
        }
        //Carga el registro y aplica solo los cambios indicados que se indiquen
        public void Actualizar(int id, Action<T> cambios)
        {
            using var db = new AdventureWorksContext();
            var entidad = db.Set<T>().Find(id) ?? throw new InvalidOperationException("Registro no encontrado.");
            cambios(entidad);
            Guardar(db);
        }

        public void Eliminar(int id)
        {
            using var db = new AdventureWorksContext();
            var entidad = db.Set<T>().Find(id);
            if (entidad is null) return;
            db.Remove(entidad);
            Guardar(db);
        }

        private static void Guardar(AdventureWorksContext db)
        {
            try { db.SaveChanges(); }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sql)
            {
                throw new InvalidOperationException(sql.Number switch
                {
                    2601 or 2627 => "Ya existe un registro con el mismo nombre o número.",
                    547 => "No se puede completar: el registro está en uso o la referencia no existe.",
                    _ => "Error al guardar en la base de datos."
                });
            }
        }
    }
}
