# Examen 2 — Aplicación Biblioteca

ASP.NET Web Forms · C# · SQL Server

Proyecto base del curso con las páginas de **Usuarios** y **Reservaciones** completadas.

## Cómo correrlo

1. Abrir `AppBiblioteca.slnx` en Visual Studio 2022 (carga de trabajo de ASP.NET y desarrollo web).
2. Ejecutar `AppBiblioteca/basedatos/bibliotecaBD.sql` en SQL Server o LocalDB para crear la base `biblioteca`.
3. La cadena de conexión `conexion` está en `Web.config` y apunta a LocalDB por defecto.
4. F5. `Libros.aspx` debería cargar la tabla — si eso funciona, la conexión está bien.

## Lo que se completó

**Usuarios.aspx** — CRUD sobre la tabla `Usuario`. La llave primaria es la cédula, así que se pide al insertar.

- `LlenarGrid()` — SELECT de todos los usuarios
- `consultarconfiltro()` — búsqueda por cédula
- `IngresarUsuario()` — INSERT
- `ActualizarUsuario()` — UPDATE de nombre y edad
- `BorrarUsuario()` — DELETE por cédula

**Reservaciones.aspx** — CRUD sobre la tabla `Reservacion`.

- `LlenarGrid()` — SELECT con INNER JOIN a `Libro` y `Usuario` para mostrar nombres en vez de IDs
- `consultarconfiltro()` — filtra por IdLibro
- `IngresarReservacion()` — INSERT
- `ActualizarReservacion()` — UPDATE de la fecha
- `BorrarReservacion()` — DELETE

Las reservaciones dependen de llaves foráneas: el libro y el usuario tienen que existir. Si no, la base rechaza el registro, así que el INSERT y el UPDATE van dentro de un `try/catch (SqlException)` que muestra un mensaje en pantalla en vez de dejar caer la página.

Todas las consultas usan `SqlCommand` con parámetros, y las conexiones y comandos van en bloques `using`.

## Base de datos

Tres tablas relacionadas:

- `Libro` — `id` (PK, autonumérica desde 100), `nombre`
- `Usuario` — `cedula` (PK, texto), `nombre`, `edad`
- `Reservacion` — `IdLibro` (FK → Libro), `cedulaUsuario` (FK → Usuario), `fecha_reserva`

Para probar reservaciones hay que tener libros y usuarios guardados primero.
