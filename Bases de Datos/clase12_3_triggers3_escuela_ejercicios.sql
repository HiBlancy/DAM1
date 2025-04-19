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
-- Crear la vista que muestra nombre, promedio y estado
CREATE VIEW vista_estado_alumnos AS
SELECT 
    a.id_alumno,
    a.nombre,
    IFNULL(AVG(c.nota), 0) AS promedio,
    CASE 
        WHEN IFNULL(AVG(c.nota), 0) >= 6.0 THEN 'Aprobado'
        ELSE 'Reprobado'
    END AS estado
FROM 
    alumnos a
LEFT JOIN 
    calificaciones c ON a.id_alumno = c.id_alumno
GROUP BY 
    a.id_alumno, a.nombre;

-- Consultar la vista para verificar
SELECT * FROM vista_estado_alumnos;

-- ACTIVIDAD 2 Procedimiento para Insertar Calificaciones y Actualizar Estado
DELIMITER //
CREATE PROCEDURE insertar_calificacion_actualizar_estado(
    IN p_id_alumno INT,
    IN p_id_asignatura INT,
    IN p_nota DECIMAL(4,2),
    IN p_fecha_examen DATE
)
BEGIN
    -- Insertar la nueva calificación
    INSERT INTO calificaciones (id_alumno, id_asignatura, nota, fecha_examen)
    VALUES (p_id_alumno, p_id_asignatura, p_nota, p_fecha_examen);
    
    -- No es necesario actualizar nada más ya que la vista se calcula dinámicamente
    -- Pero podríamos crear una tabla de estados si fuera necesario
END //
DELIMITER ;

-- Ejemplo de uso del procedimiento
CALL insertar_calificacion_actualizar_estado(1, 3, 7.5, '2025-04-01');

-- ACTIVIDAD 3 Trigger para Registrar Cambios en Promedio
-- Crear tabla para historial de promedios
CREATE TABLE historial_promedios (
    id_historial INT AUTO_INCREMENT PRIMARY KEY,
    id_alumno INT,
    promedio_anterior DECIMAL(4,2),
    promedio_nuevo DECIMAL(4,2),
    fecha_cambio TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_alumno) REFERENCES alumnos(id_alumno)
);

-- Crear el trigger (nota: en MySQL no podemos disparar sobre vistas, necesitamos una tabla de estados)
-- Primero creamos una tabla de estados real
CREATE TABLE estados_alumnos (
    id_alumno INT PRIMARY KEY,
    promedio DECIMAL(4,2),
    estado VARCHAR(20),
    FOREIGN KEY (id_alumno) REFERENCES alumnos(id_alumno)
);

-- Llenamos la tabla inicialmente
INSERT INTO estados_alumnos (id_alumno, promedio, estado)
SELECT id_alumno, promedio, estado FROM vista_estado_alumnos;

-- Ahora creamos el trigger
DELIMITER //
CREATE TRIGGER after_update_promedio
AFTER UPDATE ON estados_alumnos
FOR EACH ROW
BEGIN
    IF OLD.promedio <> NEW.promedio THEN
        INSERT INTO historial_promedios (id_alumno, promedio_anterior, promedio_nuevo)
        VALUES (NEW.id_alumno, OLD.promedio, NEW.promedio);
    END IF;
END //
DELIMITER ;

-- También necesitamos un procedimiento para actualizar los promedios
DELIMITER //
CREATE PROCEDURE actualizar_promedios()
BEGIN
    DECLARE done INT DEFAULT FALSE;
    DECLARE alumno_id INT;
    DECLARE alumno_promedio DECIMAL(4,2);
    DECLARE alumno_estado VARCHAR(20);
    DECLARE cur CURSOR FOR 
        SELECT id_alumno, promedio, estado FROM vista_estado_alumnos;
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;
    
    OPEN cur;
    read_loop: LOOP
        FETCH cur INTO alumno_id, alumno_promedio, alumno_estado;
        IF done THEN
            LEAVE read_loop;
        END IF;
        
        -- Insertar o actualizar en estados_alumnos
        INSERT INTO estados_alumnos (id_alumno, promedio, estado)
        VALUES (alumno_id, alumno_promedio, alumno_estado)
        ON DUPLICATE KEY UPDATE 
            promedio = alumno_promedio,
            estado = alumno_estado;
    END LOOP;
    CLOSE cur;
END //
DELIMITER ;

-- ACTIVIDAD 4 Vista de Historial de Promedios
-- Crear la vista del historial
CREATE VIEW vista_historial_promedios AS
SELECT 
    h.id_historial,
    a.nombre AS alumno,
    h.promedio_anterior,
    h.promedio_nuevo,
    h.fecha_cambio
FROM 
    historial_promedios h
JOIN 
    alumnos a ON h.id_alumno = a.id_alumno
ORDER BY 
    h.fecha_cambio DESC;

-- Consultar la vista
SELECT * FROM vista_historial_promedios;

-- ACTIVIDAD 5 Procedimiento para Eliminar un Alumno con Verificación
DELIMITER //
CREATE PROCEDURE eliminar_alumno_reprobado(IN p_id_alumno INT)
BEGIN
    DECLARE alumno_estado VARCHAR(20);
    DECLARE tiene_calificaciones INT;
    
    -- Obtener el estado del alumno
    SELECT estado INTO alumno_estado 
    FROM vista_estado_alumnos 
    WHERE id_alumno = p_id_alumno;
    
    -- Verificar si tiene calificaciones
    SELECT COUNT(*) INTO tiene_calificaciones
    FROM calificaciones
    WHERE id_alumno = p_id_alumno;
    
    -- Validar y eliminar
    IF alumno_estado = 'Aprobado' THEN
        SIGNAL SQLSTATE '45000' 
        SET MESSAGE_TEXT = 'No se puede eliminar un alumno aprobado';
    ELSEIF tiene_calificaciones > 0 THEN
        SIGNAL SQLSTATE '45000' 
        SET MESSAGE_TEXT = 'El alumno tiene calificaciones activas';
    ELSE
        DELETE FROM alumnos WHERE id_alumno = p_id_alumno;
        SELECT CONCAT('Alumno con ID ', p_id_alumno, ' eliminado correctamente') AS mensaje;
    END IF;
END //
DELIMITER ;

-- Ejemplo de uso
CALL eliminar_alumno_reprobado(5);
