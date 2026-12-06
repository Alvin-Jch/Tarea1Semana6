using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Tarea1Semana6.Datos
{
    public record ProductoVista(
    [property: Browsable(false)] int Id,
    string Nombre,
    string Numero,
    string? Color,
    decimal Costo,
    decimal Precio,
    [property: Browsable(false)] int? CategoriaId,
    string? Categoria,
    [property: Browsable(false)] int? ModeloId,
    string? Modelo);
}
