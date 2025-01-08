CREATE DATABASE escuela;
USE escuela;

CREATE TABLE alumnos(
id int auto_increment NOT NULL PRIMARY KEY, 
nombre nvarchar(50),
apellidos nvarchar (50));

insert into alumnos values(null, "frank", "Valencia");
insert into alumnos values(null, "pedro", "tonton");
insert into alumnos values(null, "maria", "fuente");