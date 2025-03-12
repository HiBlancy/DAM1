CREATE DATABASE gestion_escolar_d;
USE gestion_escolar_d;

-- Tabla de Alumnos
CREATE TABLE alumnos (
    id_alumno INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    edad INT NOT NULL
);

-- Tabla de Asignaturas
CREATE TABLE asignaturas (
    id_asignatura INT AUTO_INCREMENT PRIMARY KEY,
    nombre_asignatura VARCHAR(100) NOT NULL
);

-- Tabla de Calificaciones con CASCADE en claves foráneas
CREATE TABLE calificaciones (
    id_calificacion INT AUTO_INCREMENT PRIMARY KEY,
    id_alumno INT,
    id_asignatura INT,
    nota DECIMAL(4,2),
    fecha_examen DATE,
    FOREIGN KEY (id_alumno) REFERENCES alumnos(id_alumno) 
        ON DELETE CASCADE 
        ON UPDATE CASCADE,
    FOREIGN KEY (id_asignatura) REFERENCES asignaturas(id_asignatura) 
        ON DELETE CASCADE 
        ON UPDATE CASCADE
);

-- Insertar datos en la tabla Alumnos
INSERT INTO alumnos (nombre, edad) VALUES
('Juan Pérez', 18),
('Ana García', 19),
('Carlos López', 20),
('Marta Fernández', 21),
('Luis González', 22);

-- Insertar datos en la tabla Asignaturas
INSERT INTO asignaturas (nombre_asignatura) VALUES
('Matemáticas'),
('Historia'),
('Biología'),
('Programación'),
('Inglés');

-- Insertar datos en la tabla Calificaciones
INSERT INTO calificaciones (id_alumno, id_asignatura, nota, fecha_examen) VALUES
(1, 1, 8.5, '2025-01-15'),
(1, 2, 7.0, '2025-01-20'),
(2, 3, 9.0, '2025-02-10'),
(3, 4, 5.5, '2025-02-15'),
(4, 5, 6.5, '2025-03-05'),
(5, 1, 4.0, '2025-03-10');

-- ACTIVIDAD 1 Vista de Alumnos con Promedio y Estado Académico

-- ACTIVIDAD 2 Procedimiento para Insertar Calificaciones y Actualizar Estado

-- ACTIVIDAD 3 Trigger para Registrar Cambios en Promedio

-- ACTIVIDAD 4 Vista de Historial de Promedios

-- ACTIVIDAD 5 Procedimiento para Eliminar un Alumno con Verificación
