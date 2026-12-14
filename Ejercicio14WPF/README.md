# Ejercicio 14 · WPF con base de datos · Cinekistan

Versión del formulario de inscripción hecho en clase, adaptada a **Cinekistan**: un formulario para dar de alta películas en tu filmografía personal, guardadas en SQLite.

## Equivalencia con el ejemplo de clase

| Inscripciones (clase)            | Cinekistan                                  |
|----------------------------------|---------------------------------------------|
| Nombre / Apellidos / Edad        | Título / Director / Año                     |
| Password + Repetir password      | PIN control parental + Repetir PIN          |
| Frecuencia (radio) + precio      | Formato: Streaming / DVD / Blu-ray + precio |
| Pago (radio)                     | Estado: Vista / Pendiente                   |
| Slider + TextBox enlazado        | Nota (0-10) con Slider + TextBox enlazado   |
| ListBox de inscripciones         | ListBox de películas (ItemTemplate)         |
| Segundo ListBox                  | ListBox de formatos para filtrar            |
| CheckBox de condiciones          | CheckBox de confirmación (activa Añadir)    |
| Añadir / Eliminar / Limpiar      | Añadir / Eliminar / Limpiar                 |

## Base de datos

- Archivo `cinekistan.db` (se copia a la carpeta de salida). Si no existe, la aplicación crea la tabla al arrancar con `CREATE TABLE IF NOT EXISTS`.
- Script equivalente en `cinekistan.sql` (tabla `Peliculas` + 6 películas de ejemplo).
- Todas las consultas usan parámetros (`@titulo`, `@formato`, `@id`...).

## Estructura

- `Ejercicio14.xaml` / `.xaml.cs`: ventana con el formulario.
- `Models/Pelicula.cs`: clase de la película.
- `Database/Db.cs`: conexión y creación de la tabla.
- `Database/PeliculaDb.cs`: CRUD (listar, filtrar por formato, insertar, eliminar).

## Ejecutar

Abrir `Cinekistan.csproj` en Visual Studio 2022 (.NET 8) y pulsar F5. El paquete `Microsoft.Data.Sqlite` se restaura solo desde NuGet.
