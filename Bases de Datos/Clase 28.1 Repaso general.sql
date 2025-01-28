CREATE DATABASE clinica_veterinaria;
USE clinica_veterinaria;

DROP DATABASE clinica_veterinaria;

SET sql_safe_updates = 1;
SET sql_safe_updates = 0;

CREATE TABLE duenos (
    id_dueno INT AUTO_INCREMENT PRIMARY KEY,  
    nombre_dueno VARCHAR(100) NOT NULL,       
    telefono VARCHAR(15),                     
    direccion VARCHAR(150)                    
);


CREATE TABLE pacientes (
    id_paciente INT AUTO_INCREMENT PRIMARY KEY, 
    nombre_paciente VARCHAR(100) NOT NULL,      
    especie VARCHAR(50),                       
    id_dueno INT,                               
    FOREIGN KEY (id_dueno) REFERENCES duenos(id_dueno) 
);


CREATE TABLE visitas (
    id_visita INT AUTO_INCREMENT PRIMARY KEY,   
    id_paciente INT,                            
    motivo VARCHAR(200),                        
    fecha DATE,                                 
    FOREIGN KEY (id_paciente) REFERENCES pacientes(id_paciente) 
);


INSERT INTO duenos (nombre_dueno, telefono, direccion) VALUES
('Carlos Ruiz', '600123456', 'Calle Principal 123'),
('Ana García', '611234567', 'Avenida Secundaria 456'),
('Luis Fernández', '622345678', 'Calle Tercera 789');


INSERT INTO pacientes (nombre_paciente, especie, id_dueno) VALUES
('Max', 'Perro', 1),
('Luna', 'Gato', 2),
('Rocky', 'Perro', 3);

-- Insertar datos en la tabla de visitas
INSERT INTO visitas (id_paciente, motivo, fecha) VALUES
(1, 'Vacunación', '2025-01-01'),
(2, 'Chequeo General', '2025-01-02'),
(3, 'Desparasitación', '2025-01-03');

INSERT INTO duenos (nombre_dueno, telefono, direccion) VALUES
('Laura Gómez', '644567890', 'Calle Quinta 222'),
('Pedro Martínez', '655678901', 'Calle Sexta 333');

INSERT INTO pacientes (nombre_paciente, especie, id_dueno) VALUES
('Bobby', 'Perro', 4), 
('Misha', 'Gato', 5); 

INSERT INTO pacientes (nombre_paciente, especie, id_dueno) VALUES
('CARLOS', 'RATA', 4);

-- Ejercicios

-- Joins
-- Mostrar el nombre de cada paciente junto con el nombre de su dueño
SELECT pacientes.nombre_paciente, duenos.nombre_dueno
FROM pacientes
INNER JOIN duenos ON pacientes.id_dueno = duenos.id_dueno;

-- Mostrar todas las vistas realizadas, incluyendo los pacientes que no tienen visitas registradas
SELECT pacientes.nombre_paciente, visitas.motivo, visitas.fecha
FROM pacientes
LEFT JOIN visitas ON pacientes.id_paciente = visitas.id_paciente;

-- Subconsultas
-- Encontrar el paciente que mas visitas tiene
SELECT nombre_paciente, id_paciente
FROM pacientes
WHERE id_paciente =(
	SELECT id_paciente 
    GROUP BY id_paciente
    ORDER BY COUNT(*) DESC
    LIMIT 1
);

INSERT INTO visitas (id_paciente, motivo, fecha) VALUES
(2, "Revision total", '2025-01-01');

-- Los dueños que tienen mas de un paciente
SELECT nombre_dueno, id_dueno
FROM duenos
WHERE id_dueno IN (
	SELECT id_dueno
    FROM pacientes
    GROUP BY id_dueno
    HAVING COUNT(*) > 1
);

-- Delimiter
-- Insertar nuevo deño
DELIMITER //

CREATE PROCEDURE insertar_dueno (
	IN dueno_nombre VARCHAR(100),
    IN dueno_telefono VARCHAR(15),
    IN dueno_direccion VARCHAR(150)
)
BEGIN
	INSERT INTO duenos (nombre_dueno, telefono, direccion)
    VALUES (dueno_nombre, dueno_telefono, dueno_direccion);
END //

DELIMITER ;

CALL insertar_dueno ("Maria Lopez", "63345678", "Calle Cuarta 101");
SELECT * FROM duenos;

-- Insertar un nuevo paciente
CALL insertar_paciente("Tommy", "Perro", 1);

-- Consulta de transaccion
DELIMITER //

CREATE PROCEDURE insertar_dueno_paciente(
	IN dueno_nombre VARCHAR(100),
    IN dueno_telefono VARCHAR(15),
    IN dueno_direccion VARCHAR(150),
    IN paciente_nombre VARCHAR(100),
    IN paciente_especie VARCHAR(50)
)
BEGIN
	DECLARE dueno_insertado INT;
    DECLARE paciente_insertado INT;
    
    START TRANSACTION;
    
    INSERT INTO duenos (nombre_dueno, telefono, direccion)
    VALUES (dueno_nombre, dueno_telefono, dueno_direccion);
    
    SELECT COUNT(*) INTO dueno_insertado
    FROM duenos
    WHERE nombre_dueno = dueno_nombre AND telefono = dueno_telefono;
    
    IF dueno_insertado > 0 THEN
		INSERT INTO pacientes (nombre_paciente, especie, id_dueno)
        VALUES (paciente_nombre, paciente_especie,
        (SELECT id_dueno FROM duenos WHERE nombre_dueno = dueno_nombre
			AND telefono = dueno_telefono LIMIT 1));
		
		SELECT COUNT(*) INTO paciente_insertado
        FROM pacientes
        WHERE nombre_paciente = paciente_nombre AND especie = paciente_especie;
        
        IF paciente_insertado > 0 THEN 
			COMMIT;
		ELSE
			ROLLBACK;
		END IF;
	ELSE
		ROLLBACK;
	END IF;
    
    SELECT duenos.nombre_dueno AS Nombre_Dueno, pacientes.nombre_paciente AS Nombre_Paciente
    FROM duenos
    INNER JOIN pacientes ON duenos.id_dueno = pacientes.id_dueno
    WHERE duenos.nombre_dueno = dueno_nombre
    AND pacientes.nombre_paciente = paciente_nombre;
    
END //

DELIMITER ;

DROP PROCEDURE IF EXISTS insertar_dueno_paciente;

CALL insertar_dueno_paciente("estalingrado", "677890123", "Calle 888", "sarnosillo", "GATO");