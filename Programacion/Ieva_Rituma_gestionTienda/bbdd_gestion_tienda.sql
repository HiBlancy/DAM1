CREATE DATABASE IF NOT EXISTS gestionTienda;
USE gestionTienda;

CREATE TABLE usuarios(
	id_usuario INT PRIMARY KEY NOT NULL auto_increment,
	nombre VARCHAR(100),
    email VARCHAR(100),
    contrasenia VARCHAR(100),
    rol VARCHAR(100)
);

CREATE TABLE productos(
	id_producto INT PRIMARY KEY NOT NULL auto_increment,
	nombre VARCHAR(100),
    descripcion VARCHAR(200),
    precio double(10,2),
    cantidad int(5)
);

select * from usuarios;
select * from productos;

delete from productos where nombre = "lapiz";
delete from usuarios where nombre = "ieva";

SET SQL_SAFE_UPDATES = 0;