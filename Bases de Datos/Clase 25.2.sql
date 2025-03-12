CREATE DATABASE gestion_escolar;
USE gestion_escolar;

CREATE TABLE alumnos (
    id_alumno INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    edad INT NOT NULL
);

CREATE TABLE asignaturas (
    id_asignatura INT AUTO_INCREMENT PRIMARY KEY,
    nombre_asignatura VARCHAR(100) NOT NULL
);

CREATE TABLE calificaciones (
    id_calificacion INT AUTO_INCREMENT PRIMARY KEY,
    id_alumno INT,
    id_asignatura INT,
    nota DECIMAL(4,2),
    fecha_examen DATE,
    FOREIGN KEY (id_alumno) REFERENCES alumnos(id_alumno),
    FOREIGN KEY (id_asignatura) REFERENCES asignaturas(id_asignatura)
);

INSERT INTO alumnos (nombre, edad) VALUES
('Juan Pérez', 18),
('Ana García', 19),
('Carlos López', 20),
('Marta Fernández', 21),
('Luis González', 22);

INSERT INTO asignaturas (nombre_asignatura) VALUES
('Matemáticas'),
('Historia'),
('Biología'),
('Programación'),
('Inglés');


INSERT INTO calificaciones (id_alumno, id_asignatura, nota, fecha_examen) VALUES
(1, 1, 8.5, '2025-01-15'),
(1, 2, 7.0, '2025-01-20'),
(2, 3, 9.0, '2025-02-10'),
(3, 4, 5.5, '2025-02-15'),
(4, 5, 6.5, '2025-03-05'),
(5, 1, 4.0, '2025-03-10');

-- Ejercicio 1: Registro de Cambios en Notas
CREATE TABLE historial_calificaciones (
	id_historial INT AUTO_INCREMENT PRIMARY KEY,
	id_calificacion INT,
    nota_anterior DECIMAL(4,2),
    nota_nueva DECIMAL(4,2),
    fecha_cambio TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_Calificacion) REFERENCES calificaciones(id_calificacion)
);

DELIMITER //
CREATE TRIGGER antes_actualizar_calificacion
BEFORE UPDATE ON calificaciones
FOR EACH ROW
BEGIN
    INSERT INTO historial_calificaciones (id_calificacion, nota_anterior, nota_nueva)
	VALUES (OLD.id_calificacion, OLD.nota, NEW.nota);
END //
DELIMITER ;

UPDATE calificaciones
SET nota = 5.6
WHERE id_alumno = 1;

SELECT * FROM historial_calificaciones WHERE id_alumno = 1;

-- Ejercicio 2: Registro de Nuevos Estudiantes
CREATE TABLE historial_estudiantes (
	id_historial INT AUTO_INCREMENT PRIMARY KEY,
    id_alumno INT,
    fecha_ingreso TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_alumno) REFERENCES alumnos(id_alumno)
);

DELIMITER //
CREATE TRIGGER despues_insertar_alumnos
AFTER INSERT ON alumnos
FOR EACH ROW
BEGIN
    INSERT INTO historial_estudiantes (id_alumno)
    VALUES (NEW.id_alumno);
END //
DELIMITER ;

INSERT INTO alumnos (id_alumno, nombre, edad)
VALUES (1, 'Nombre alumno', 19);

SELECT * FROM historial_alumnos;

-- Ejercicio 3: Validación de Notas
DELIMITER //
CREATE TRIGGER validar_nota
BEFORE INSERT ON calificaciones
FOR EACH ROW
BEGIN
    IF NEW.nota < 0 OR NEW.nota > 10 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'La nota debe estar entre 0 y 10';
    END IF;
END //
DELIMITER ;

DELIMITER //
CREATE TRIGGER validar_nota_update
BEFORE UPDATE ON calificaciones
FOR EACH ROW
BEGIN
    IF NEW.nota < 0 OR NEW.nota > 10 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'La nota debe estar entre 0 y 10';
    END IF;
END //
DELIMITER ;

-- Ejercicio 4: Auditoría de Eliminaciones de Alumnos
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

-- Ejercicio 5: Calcular Promedio de Notas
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

drop table promedio_notas;

-- Ejercicio 6: Mensaje si un Alumno Suspende
DELIMITER //
CREATE TRIGGER mensaje_suspenso
AFTER INSERT ON calificaciones
FOR EACH ROW
BEGIN
    IF NEW.nota < 5 THEN
        SIGNAL SQLSTATE '01000' SET MESSAGE_TEXT = 'El alumno ha suspendido';
    END IF;
END //
DELIMITER ;