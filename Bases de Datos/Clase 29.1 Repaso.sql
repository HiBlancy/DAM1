CREATE DATABASE Escuelas;
USE Escuelas;

CREATE TABLE Profesores (
    id_profesor INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    especialidad VARCHAR(100) NOT NULL
);

CREATE TABLE Cursos (
    id_curso INT PRIMARY KEY AUTO_INCREMENT,
    nombre_curso VARCHAR(100) NOT NULL,
    id_profesor INT,
    FOREIGN KEY (id_profesor) REFERENCES Profesores(id_profesor)
);

CREATE TABLE Alumnos (
    id_alumno INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    id_curso INT,
    FOREIGN KEY (id_curso) REFERENCES Cursos(id_curso)
);

CREATE TABLE Calificaciones (
    id_calificacion INT PRIMARY KEY AUTO_INCREMENT,
    id_alumno INT,
    id_curso INT,
    calificacion DECIMAL(4, 2),
    FOREIGN KEY (id_alumno) REFERENCES Alumnos(id_alumno),
    FOREIGN KEY (id_curso) REFERENCES Cursos(id_curso)
);

INSERT INTO Profesores (nombre, apellido, especialidad) VALUES
('Juan', 'García', 'Matemáticas'),
('María', 'López', 'Literatura'),
('Carlos', 'Martínez', 'Ciencias');

-- Inserción de datos de prueba en la tabla Cursos
INSERT INTO Cursos (nombre_curso, id_profesor) VALUES
('Matemáticas Básicas', 1),
('Literatura Española', 2),
('Biología General', 3);

INSERT INTO Alumnos (nombre, apellido, fecha_nacimiento, id_curso) VALUES
('Ana', 'Sánchez', '2005-03-15', 1),
('Luis', 'Fernández', '2006-07-22', 2),
('Marta', 'Gómez', '2005-11-30', 3),
('Pablo', 'Díaz', '2006-05-10', 1);

INSERT INTO Calificaciones (id_alumno, id_curso, calificacion) VALUES
(1, 1, 9.5),
(2, 2, 8.0),
(3, 3, 7.5),
(4, 1, 6.0);

-- 1. Seleccionar todos los alumnos
-- Esta consulta devuelve todos los registros de la tabla Alumnos.
SELECT * FROM Alumnos;

-- 2. Seleccionar alumnos de un curso específico (Matemáticas Básicas)
-- Esta consulta muestra los nombres y apellidos de los alumnos que están en el curso de Matemáticas Básicas.
SELECT alumnos.nombre, alumnos.apellido 
FROM Alumnos alumnos
INNER JOIN Cursos cursos ON cursos.id_curso = alumnos.id_curso
WHERE cursos.nombre_curso = "Matemáticas Básicas";

-- 3. Obtener la calificación promedio de un alumno (Ana Sánchez)
-- Esta consulta calcula la calificación promedio de un alumno específico (en este caso, Ana Sánchez).
SELECT alumnos.nombre, alumnos.apellido, AVG(calificaciones.calificacion)
FROM  Alumnos alumnos
INNER JOIN Calificaciones calificaciones ON alumnos.id_alumno = calificaciones.id_alumno
WHERE alumnos.nombre = 'Ana' AND alumnos.apellido = 'Sánchez';


SELECT alumnos.nombre, alumnos.apellido, AVG(calificaciones.calificacion)
FROM  Alumnos alumnos
INNER JOIN Calificaciones calificaciones ON alumnos.id_alumno = calificaciones.id_alumno
WHERE alumnos.id_alumno = (alumnos.nombre = 'Ana' AND alumnos.apellido = 'Sánchez');

-- 4. Listar todos los cursos y sus profesores
-- Esta consulta muestra el nombre del curso junto con el nombre y apellido del profesor que lo imparte.
SELECT curso.nombre_curso, profesores.nombre, profesores.apellido
FROM Profesores profesores
INNER JOIN Cursos curso
ON curso.id_profesor = profesores.id_profesor;

-- 5. Encontrar alumnos que hayan obtenido una calificación superior a 8
-- Esta consulta devuelve los nombres y apellidos de los alumnos que han obtenido una calificación superior a 8.
SELECT alumnos.nombre, alumnos.apellido, calificaciones.calificacion
FROM Alumnos alumnos
INNER JOIN Calificaciones calificaciones
ON calificaciones.id_alumno = alumnos.id_alumno
WHERE calificaciones.calificacion > 8;

-- 6. Contar el num de alumnos en cada curso
SELECT COUNT(alumno.id_alumno) AS "Total alumnos", cursos.nombre_curso AS "Nombre del curso"
FROM Alumnos alumno
INNER JOIN Cursos cursos ON alumno.id_curso = cursos.id_curso
GROUP BY nombre_curso;


-- 7. Mostrar las calificaciones de todos los alumnos en todos los cursos
-- Esta consulta muestra el nombre del alumno, el nombre del curso y la calificación obtenida.
SELECT alumnos.nombre, curso.nombre_curso, calificaciones.calificacion
FROM Alumnos alumnos
INNER JOIN Cursos curso ON curso.id_curso = alumnos.id_curso
INNER JOIN Calificaciones calificaciones ON calificaciones.id_alumno = alumnos.id_alumno;