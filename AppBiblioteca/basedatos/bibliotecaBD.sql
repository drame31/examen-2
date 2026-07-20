
-- crear bases de datos

create database biblioteca
go

use  biblioteca
go

---- tabla   libros

create table Libro
(
  id int primary Key identity(100,1),  -- autonumeracion 
  nombre varchar(50) not null
)

create table Usuario
(
  cedula varchar(12) primary key,
  nombre varchar(50) not null,
  edad int default 1
)

create table Reservacion
(
   IdLibro int,
   cedulaUsuario varchar(12),
   fecha_reserva  datetime
   CONSTRAINT FK_LIBRO FOREIGN KEY (IdLibro) REFERENCES LIBRO(ID),
   CONSTRAINt FK_CEDULAUSUARIO FOREIGN KEY (cedulaUsuario) REFERENCES USUARIO(cedula)
)
go

-- datos de prueba

-- el id de Libro es identity, por eso se indica la columna nombre
INSERT INTO Libro (nombre) VALUES ('Cien anios de soledad'),('Don Quijote de la Mancha'),('Harry Potter')

-- usuarios de prueba para poder demostrar las reservaciones
INSERT INTO Usuario (cedula, nombre, edad) VALUES ('118220345','Ana Rojas',25),('204550789','Luis Vargas',31)

SELECT * FROM LIBRO
SELECT * FROM USUARIO

--  SELECT     INSERT     DELETE      UPDATE
/*

C CREATE
R READ
U UPDATE
D DELETE

*/