CREATE database insti;
USE insti;

CREATE TABLE profesores (
dni VARCHAR(9) PRIMARY KEY,
nombre VARCHAR(100),
direccion VARCHAR(150),
telefono VARCHAR(15));

INSERT INTO profesores (dni, nombre, direccion, telefono) VALUES
('12345678A', 'Juan Pérez', 'Calle Mayor, 1', '600000001'),
('23456789B', 'María García', 'Avenida Libertad, 2', '600000002'),
('34567890C', 'Luis López', 'Plaza España, 3', '600000003'),
('45678901D', 'Ana Sánchez', 'Calle Real, 4', '600000004'),
('56789012E', 'Pedro Martín', 'Calle Nueva, 5', '600000005'),
('67890123F', 'Laura Jiménez', 'Avenida del Sol, 6', '600000006'),
('78901234G', 'Raúl Torres', 'Callejón del Agua, 7', '600000007'),
('89012345H', 'Sonia Romero', 'Ronda Norte, 8', '600000008'),
('90123456I', 'Manuel Díaz', 'Calle Castilla, 9', '600000009');

CREATE TABLE modulos (
codigo INT PRIMARY KEY AUTO_INCREMENT,
nombre VARCHAR(100),
dni_profesor VARCHAR(9),
FOREIGN KEY (dni_profesor) REFERENCES profesores(dni));

INSERT INTO modulos (nombre, dni_profesor) VALUES
('Matemáticas', '12345678A'),
('Historia', '23456789B'),
('Química', '34567890C'),
('Física', '45678901D'),
('Biología', '56789012E'),
('Geografía', '67890123F'),
('Educación Física', '78901234G'),
('Inglés', '89012345H'),
('Francés', '90123456I');

CREATE TABLE alumnos (
expediente INT PRIMARY KEY AUTO_INCREMENT,
nombre VARCHAR(100),
apellidos VARCHAR(150),
fecha_nacimiento DATE);

INSERT INTO alumnos (nombre, apellidos, fecha_nacimiento) VALUES
('Antonio', 'López Martínez', '2005-03-15'),
('Isabel', 'Rodríguez Gómez', '2004-07-23'),
('Javier', 'Díaz Hernández', '2005-11-05'),
('Marta', 'Fernández Ruiz', '2003-12-19'),
('Carlos', 'García Sánchez', '2004-06-30'),
('Paula', 'Martín Pérez', '2005-01-25'),
('Diego', 'Jiménez López', '2003-10-14'),
('Sara', 'Torres Morales', '2005-05-06'),
('David', 'Romero Gómez', '2004-08-21'),
('Lucía', 'Morales Díaz', '2005-02-17'),
('Alberto', 'Vázquez Muñoz', '2003-09-30'),
('Elena', 'Delgado Jiménez', '2004-04-12'),
('Raúl', 'Castro Fernández', '2003-11-23'),
('Clara', 'Sánchez Hernández', '2005-06-08'),
('María', 'López García', '2004-10-11');

CREATE TABLE matriculas (
expediente_alumno INT,
codigo_modulo INT,
PRIMARY KEY (expediente_alumno, codigo_modulo),
FOREIGN KEY (expediente_alumno) REFERENCES alumnos(expediente),
FOREIGN KEY (codigo_modulo) REFERENCES modulos(codigo));

INSERT INTO matriculas (expediente_alumno, codigo_modulo) VALUES
(1, 1), -- Antonio se matricula en Matemáticas
(2, 2), -- Isabel se matricula en Historia
(3, 3), -- Javier se matricula en Química
(4, 4), -- Marta se matricula en Física
(5, 5), -- Carlos se matricula en Biología
(6, 6), -- Paula se matricula en Geografía
(7, 7), -- Diego se matricula en Educación Física
(8, 8), -- Sara se matricula en Inglés
(9, 9), -- David se matricula en Francés
(10, 1), -- Lucía se matricula en Matemáticas
(11, 2), -- Alberto se matricula en Historia
(12, 3), -- Elena se matricula en Química
(13, 4), -- Raúl se matricula en Física
(14, 5), -- Clara se matricula en Biología
(15, 6); -- María se matricula en Geografía

DESC profesores;
DESC modulos;
DESC alumnos;
DESC matriculas;

SELECT * FROM profesores;
SELECT * FROM modulos;
SELECT * FROM alumnos;
SELECT * FROM matriculas;

SELECT * FROM alumnos WHERE fecha_nacimiento > "2005-01-04";

SELECT COUNT(*) FROM profesores;

SELECT DISTINCT codigo_modulo FROM matriculas;

SELECT * FROM modulos ORDER BY nombre ASC;

SELECT * FROM modulos LIMIT 3;

SET SQL_SAFE_UPDATES = 0;

UPDATE modulos SET nombre = "Bases de dato" WHERE nombre = "Historia";

SET SQL_SAFE_UPDATES = 1;

DELETE FROM profesores WHERE dni = "90123456I";

INSERT INTO alumnos (nombre, apellidos, fecha_nacimiento) VALUES ("Ieva", "Rituma", "2001-08-17");

SELECT * FROM alumnos WHERE nombre LIKE "C%";

SELECT * FROM alumnos WHERE nombre LIKE "%A" AND fecha_nacimiento > "2004-12-03";

ALTER TABLE alumnos ADD COLUMN dni varchar(10);

UPDATE alumnos SET dni = "123456987A" WHERE nombre = "Ieva";

ALTER TABLE alumnos DROP COLUMN dni;
