CREATE DATABASE gestion_escolar_c;
USE gestion_escolar_c;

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


-- CORRECION 4

CREATE TABLE auditoria_alumnos (
	id_auditoria INT AUTO_INCREMENT PRIMARY KEY,
    id_alumno INT,
    nombre VARCHAR(100),
    fecha_eliminacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

DELIMITER //
CREATE TRIGGER antes_eliminar_alumno
BEFORE DELETE ON alumnos
FOR EACH ROW
BEGIN
    INSERT INTO auditoria_alumnos (id_alumno, nombre)
    VALUES (OLD.id_alumno, OLD.nombre);
END //
DELIMITER ;

DELETE FROM alumnos WHERE id_alumno = 3;

-- CORRECION 5 

CREATE TABLE promedio_notas (
    id_promedio INT AUTO_INCREMENT PRIMARY KEY,
    id_alumno INT UNIQUE,
    promedio DECIMAL(4,2),
    FOREIGN KEY (id_alumno) REFERENCES alumnos(id_alumno)
);

DELIMITER //
CREATE TRIGGER despues_insert_calificacion
AFTER INSERT ON calificaciones
FOR EACH ROW
BEGIN
    INSERT INTO promedio_notas (id_alumno, promedio)
    VALUES (NEW.id_alumno, (SELECT AVG(nota) FROM calificaciones WHERE id_alumno = NEW.id_alumno))
    ON DUPLICATE KEY UPDATE promedio = (SELECT AVG(nota) FROM calificaciones WHERE id_alumno = NEW.id_alumno);
END //
DELIMITER ;

INSERT INTO calificaciones (id_alumno, id_asignatura, nota, fecha_examen) VALUES (1, 1, 10, '2021-02-02');
INSERT INTO calificaciones (id_alumno, id_asignatura, nota, fecha_examen) VALUES (1, 3, 3, '2021-03-02');

SELECT * FROM promedio_notas;
SELECT * FROM calificaciones;

drop table promedio_notas;