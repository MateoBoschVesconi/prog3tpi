# Explicación del Proyecto "Wiser"

Este proyecto es una aplicación web desarrollada con **ASP.NET Core MVC** y **Entity Framework Core**, utilizando **PostgreSQL** como base de datos relacional para gestionar la asignación y búsqueda de profesores particulares.

---

## 1. Estructura General del Proyecto

El proyecto sigue el patrón de diseño **MVC (Model-View-Controller)**:

- **Models**:
  - `Profesor`: Representa los datos del profesor (Nombre, Apellido, Email, Edad, Precio por hora, Zona geográfica, Descripción y Foto). Posee una relación de muchos a muchos con `Materia`.
  - `Materia`: Asignatura dictada por los profesores.
  - `Alumno`: Representa a los alumnos registrados en el sistema.

- **Data / Contexto (`AppDbContext`)**:
  - Configura la base de datos con EF Core.
  - Define las tablas (`Profesores`, `Materias`, `Alumnos`) y modela la relación de muchos a muchos (`MateriaProfesor`) usando Fluent API.

- **Repositories**:
  - Sigue el patrón Repository para abstraer las consultas a la base de datos.
  - `IProfesorRepositorio`: Interfaz que define los métodos de obtención y búsqueda.
  - `ProfesorRepositorioEF`: Implementación real que se conecta a la base de datos PostgreSQL utilizando consultas con LINQ.
  - `ProfesorRepositorioMock`: Proveedor de datos en memoria para pruebas rápidas y desarrollo offline.

- **Controllers**:
  - `ProfesorController`: Maneja las vistas principales de la aplicación y el perfil de detalle de los profesores.
  - `AlumnoController`: Controla la sección del alumno, permitiendo buscar y filtrar profesores en tiempo real.

- **Views**:
  - Vistas escritas en Razor (.cshtml) con estilos de **Bootstrap 5** y **Bootstrap Icons** integrados para lograr un diseño totalmente responsivo y limpio.

---

## 2. Cómo Funcionan las Consultas y Filtros

Las búsquedas y filtros se ejecutan de manera eficiente mediante consultas dinámicas utilizando LINQ a través de Entity Framework Core en el repositorio:

### Búsqueda Inteligente de Nombre y Apellido
En la búsqueda del portal del alumno, se unificó la caja de búsqueda para que sea más intuitiva:
- Si el alumno ingresa un valor en el campo "Nombre o Apellido", el repositorio evalúa la condición de búsqueda:
  ```csharp
  if (!string.IsNullOrWhiteSpace(nombre) && string.IsNullOrWhiteSpace(apellido))
  {
      query = query.Where(p => p.Nombre.Contains(nombre) || p.Apellido.Contains(nombre));
  }
  ```
  Esto permite encontrar al profesor tanto por su nombre como por su apellido de manera automática con un solo input.

### Filtros Adicionales
Los demás filtros se añaden a la consulta de forma incremental si tienen valores provistos:
1. **Materia**: Filtra los profesores que enseñan la materia elegida en el menú desplegable (`materiaId`):
   ```csharp
   query = query.Where(p => p.Materias.Any(m => m.Id == materiaId.Value));
   ```
2. **Edad**: Filtra por la edad exacta del profesor (`edad`):
   ```csharp
   query = query.Where(p => p.Edad == edad.Value);
   ```
3. **Precio Máximo**: Limita los resultados a aquellos profesores cuyo costo por hora sea menor o igual al ingresado (`precioMaximo`):
   ```csharp
   query = query.Where(p => p.PrecioHora <= precioMaximo.Value);
   ```
4. **Zona Geográfica**: Filtra por coincidencia parcial de texto en la zona de cobertura (`zona`):
   ```csharp
   query = query.Where(p => p.Zona.Contains(zona));
   ```

Toda la consulta se compone en un objeto `IQueryable<Profesor>` y solo se materializa en la base de datos al invocar `.ToList()`, optimizando el tráfico de red y el rendimiento del servidor.
