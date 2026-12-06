# Universidad Regional Autonoma de los andes UNIANDES 4.º nivel de Ingeniería en Software

**Asignatura:** Programación Orientada a Objetos 2
**Estudiante:** Alvin Steven Jaramillo Checa


## Descripcion

Aplicación de escritorio en Windows Forms (.NET 10) que realiza el CRUD de productos de la base de datos **AdventureWorksLT2022** (SQL Server) usando Entity Framework Core con el enfoque **Database First** con arquitectura de tres capas.

## Tablas utilizadas

| Tabla | Uso |
|---|---|
| `SalesLT.ProductCategory` | CRUD completo (formulario *Categorías*) |
| `SalesLT.Product` | CRUD completo (formulario *Productos*), con combos de categoría y modelo |
| `SalesLT.ProductModel` | Tabla de apoyo: llena el combo de modelo y se muestra en el reporte |

Relaciones: `Product → ProductCategory` y `Product → ProductModel`.

## Funcionalidades

- **Categorías:** crear, editar, listar y eliminar.
- **Productos:** crear, editar, listar y eliminar (nombre, número, color, costo, precio, categoría y modelo).
- **Reporte de productos:** filtro por categoría y por texto, actualización de datos, exportación a CSV e impresión con vista previa (encabezado, logotipo y número de página).
- Mensajes claros ante errores, por ejemplo nombre duplicado o registro en uso.

## Arquitectura

```
AdventureWorksCrud.sln
├─ Datos          Modelos EF Core, contexto, repositorio genérico y consulta de productos
├─ Negocio        Validaciones y reglas (CategoriaNegocio, ProductoNegocio)
└─ Presentacion   Formularios Windows Forms
```

Flujo: `Presentacion → Negocio → Datos → SQL Server`.

## Requisitos

- Windows 10 u 11
- Visual Studio Community con la carga de trabajo *Desarrollo de escritorio de .NET*
- .NET 10 SDK
- SQL Server (LocalDB, Express o Developer) y SQL Server Management Studio (SSMS)

## Instalación y ejecución

### 1. Restaurar la base de datos

1. Abre SSMS y conéctate a tu servidor.
2. Clic derecho en *Databases → Restore Database… → Device* y selecciona `BaseDatos/AdventureWorksLT2022.bak`.
3. Verifica que la base quede con el nombre `AdventureWorksLT2022`.

### 2. Configurar la conexión

La cadena de conexión está en `Datos/Conexion.cs`:

```csharp
Server=(localdb)\MSSQLLocalDB;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True
```

Si usas SQL Server Express, cambia el servidor por `.\SQLEXPRESS`.

### 3. Ejecutar

1. Abre `AdventureWorksCrud.sln` en Visual Studio.
2. Restaura los paquetes NuGet si no se hace automáticamente.
3. Deja `Presentacion` como proyecto de inicio y pulsa **F5**.

## Generar el modelo (Database First)

En *Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes*, con **Proyecto predeterminado = Datos** y `Presentacion` como proyecto de inicio:

```powershell
Scaffold-DbContext "Server=localhost;Database=AdventureWorksLT2022;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Modelos -Context AdventureWorksContext -Tables "SalesLT.ProductCategory","SalesLT.ProductModel","SalesLT.Product" -NoOnConfiguring -Force
```

## Paquetes NuGet

| Proyecto | Paquete |
|---|---|
| Datos | `Microsoft.EntityFrameworkCore.SqlServer` |
| Presentacion | `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.Tools` (solo para el scaffold) |

## Seguridad de datos

- Todo el acceso a datos usa LINQ y EF Core, que envían consultas parametrizadas. No se concatena SQL, por lo que no hay riesgo de inyección.
- Conexión con autenticación de Windows, sin usuario ni contraseña en el código.
- Validación de campos obligatorios en la capa de negocio y traducción de errores de la base de datos (duplicados y claves foráneas) a mensajes comprensibles.

## Evidencia

- Capturas de pantalla en la carpeta capturas
