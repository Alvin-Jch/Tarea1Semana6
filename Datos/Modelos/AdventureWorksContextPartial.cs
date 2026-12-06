using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tarea1Semana6.Datos.Modelos
{
    // Le indica a EF a que base debe conectarse cuando se abre el contexto sin pasarle la conexion desde otro lado siempre que aun no este configurado.
    public partial class AdventureWorksContext
    {
        public AdventureWorksContext() { }
        protected override void OnConfiguring(DbContextOptionsBuilder opciones)
        {
            if (!opciones.IsConfigured) opciones.UseSqlServer(Conexion.Cadena);
        }
    }
}
