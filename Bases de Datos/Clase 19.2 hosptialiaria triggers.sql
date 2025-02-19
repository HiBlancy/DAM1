SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0;
SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0;
SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';

CREATE SCHEMA IF NOT EXISTS `gestion_hospitalarias` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci ;
USE `gestion_hospitalarias` ;

CREATE TABLE IF NOT EXISTS `gestion_hospitalarias`.`pacientes` (
  `id_paciente` INT NOT NULL AUTO_INCREMENT,
  `nombre` VARCHAR(100) NOT NULL,
  `edad` INT NULL DEFAULT NULL,
  `ciudad` VARCHAR(100) NULL DEFAULT NULL,
  PRIMARY KEY (`id_paciente`))
ENGINE = InnoDB
AUTO_INCREMENT = 1
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS `gestion_hospitalarias`.`consultas` (
  `id_consulta` INT NOT NULL AUTO_INCREMENT,
  `id_paciente` INT NULL DEFAULT NULL,
  `especialidad` VARCHAR(100) NULL DEFAULT NULL,
  `fecha_consulta` DATE NULL DEFAULT NULL,
  PRIMARY KEY (`id_consulta`),
  INDEX `id_paciente` (`id_paciente` ASC) VISIBLE,
  CONSTRAINT `consultas_ibfk_1`
    FOREIGN KEY (`id_paciente`)
    REFERENCES `gestion_hospitalarias`.`pacientes` (`id_paciente`))
ENGINE = InnoDB
AUTO_INCREMENT = 1
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS `gestion_hospitalarias`.`doctores` (
  `id_doctor` INT NOT NULL AUTO_INCREMENT,
  `nombre_doctor` VARCHAR(100) NOT NULL,
  `especialidad` VARCHAR(100) NULL DEFAULT NULL,
  PRIMARY KEY (`id_doctor`))
ENGINE = InnoDB
AUTO_INCREMENT = 1
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS `gestion_hospitalarias`.`tratamientos` (
  `id_tratamiento` INT NOT NULL AUTO_INCREMENT,
  `id_paciente` INT NULL DEFAULT NULL,
  `descripcion` VARCHAR(255) NULL DEFAULT NULL,
  `fecha_inicio` DATE NULL DEFAULT NULL,
  PRIMARY KEY (`id_tratamiento`),
  INDEX `id_paciente` (`id_paciente` ASC) VISIBLE,
  CONSTRAINT `tratamientos_ibfk_1`
    FOREIGN KEY (`id_paciente`)
    REFERENCES `gestion_hospitalarias`.`pacientes` (`id_paciente`))
ENGINE = InnoDB
AUTO_INCREMENT = 1
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


SET SQL_MODE=@OLD_SQL_MODE;
SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS;
SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS;

drop database gestion_hospitalarias;

INSERT INTO pacientes (nombre, edad, ciudad) VALUES
('Juan Pérez', 35, 'Madrid'),
('María Gómez', 28, 'Barcelona'),
('Carlos López', 42, 'Valencia'),
('Ana Ruiz', 50, 'Sevilla'),
('Luis Martínez', 30, 'Zaragoza');

INSERT INTO doctores (nombre_doctor, especialidad) VALUES
('Dr. Alejandro Torres', 'Cardiología'),
('Dra. Sofía Ramírez', 'Pediatría'),
('Dr. Javier Méndez', 'Traumatología'),
('Dra. Lucía Fernández', 'Dermatología');

INSERT INTO consultas (id_paciente, especialidad, fecha_consulta) VALUES
(1, 'Cardiología', '2023-10-01'),
(2, 'Pediatría', '2023-10-02'),
(3, 'Traumatología', '2023-10-03'),
(4, 'Dermatología', '2023-10-04'),
(5, 'Cardiología', '2023-10-05');

INSERT INTO tratamientos (id_paciente, descripcion, fecha_inicio) VALUES
(1, 'Tratamiento para hipertensión', '2023-10-01'),
(2, 'Control de vacunación infantil', '2023-10-02'),
(3, 'Rehabilitación de fractura de brazo', '2023-10-03'),
(4, 'Tratamiento para dermatitis', '2023-10-04'),
(5, 'Seguimiento de arritmia cardíaca', '2023-10-05');

-- Ejercicios

SELECT * FROM pacientes;
SELECT * FROM doctores;
SELECT * FROM consultas;
SELECT * FROM tratamientos;

-- el current_timestamp pone la fecha actual
CREATE TABLE historial_pacientes (
    id_historial INT AUTO_INCREMENT PRIMARY KEY,
    id_paciente INT,
    nombre_anterior VARCHAR(100),
    nombre_nuevo VARCHAR(100),
    fecha_cambio TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO historial_pacientes (id_paciente, nombre_anterior, nombre_nuevo)
VALUES (1, 'Juan Pérez', 'Juan Gómez');

-- 
DELIMITER //
CREATE TRIGGER before_delete_paciente
BEFORE UPDATE ON pacientes
FOR EACH ROW
BEGIN
    INSERT INTO historial_pacientes (id_paciente, nombre_anterior, nombre_nuevo)
	VALUES (OLD.id_paciente, OLD.nombre, NEW.nombre);
END //
DELIMITER ;

SELECT * FROM historial_pacientes WHERE id_paciente = 1;

UPDATE pacientes
SET nombre = 'Juan Gómez'
WHERE id_paciente = 1;

-- Ejercicio 1: Registro de Cambios en la Edad de los Pacientes
CREATE TABLE historial_edades (
    id_historial INT AUTO_INCREMENT PRIMARY KEY,
    id_paciente INT,
    edad_anterior VARCHAR(3),
    edad_nuevo VARCHAR(3),
    fecha_cambio TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_paciente) REFERENCES pacientes(id_paciente)
);

DELIMITER //
CREATE TRIGGER before_delete_edad
BEFORE UPDATE ON pacientes
FOR EACH ROW
BEGIN
    INSERT INTO historial_edades (id_paciente, edad_anterior, edad_nuevo)
	VALUES (OLD.id_paciente, OLD.edad, NEW.edad);
END //
DELIMITER ;

UPDATE pacientes
SET edad = 86
WHERE id_paciente = 1;

SELECT * FROM historial_edades WHERE id_paciente = 1;

-- Ejercicio 2: Registro de Nuevas Consultas de Pacientes

CREATE TABLE historial_consultas (
    id_historial INT AUTO_INCREMENT PRIMARY KEY,
    id_consulta INT,
    id_paciente INT,
    fecha_consulta TIMESTAMP,                     
    especialidad VARCHAR(100),                         
    fecha_registro TIMESTAMP DEFAULT CURRENT_TIMESTAMP 
);

DELIMITER //
CREATE TRIGGER after_insert_consulta
BEFORE UPDATE ON consultas
FOR EACH ROW
BEGIN
    INSERT INTO historial_consultas (id_consulta, id_paciente, fecha_consulta, motivo_consulta)
	VALUES (NEW.id_consulta, NEW.id_paciente, NEW.fecha_consulta, NEW.motivo_consulta);
END //
DELIMITER ;

INSERT INTO consultas (id_paciente, fecha_consulta, motivo_consulta)
VALUES (1, '2023-10-25 10:00:00', 'Control de presión arterial');

SELECT * FROM historial_consultas;

-- Ejercicio 3: Evitar la Eliminación de Doctores con Consultas Activas

DELIMITER //
CREATE TRIGGER before_delete_doctores
BEFORE DELETE ON doctores
FOR EACH ROW
BEGIN
    IF (SELECT COUNT(*) FROM consultas WHERE id_doctor = OLD.id_doctor) > 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'No se puede eliminar un paciente con consultas registradas';
    END IF;
END //
DELIMITER ;

ALTER TABLE consultas
ADD COLUMN id_doctor INT NULL,
ADD CONSTRAINT consultas_ibfk_2
FOREIGN KEY (id_doctor) REFERENCES doctores(id_doctor);

SELECT * FROM doctores;

UPDATE consultas
SET id_doctor = 3
WHERE id_consulta = 1;

DELETE FROM doctores WHERE id_doctor = 3;

-- Ejercicio 4: Registro de Altas de Nuevos Paciente
CREATE TABLE historial_altas (
    id_historial INT AUTO_INCREMENT PRIMARY KEY, 
    id_paciente INT,
    nombre VARCHAR(100),
    edad INT,
    ciudad VARCHAR(100),
    fecha_alta TIMESTAMP DEFAULT CURRENT_TIMESTAMP 
);

DELIMITER //
CREATE TRIGGER after_insert_paciente
AFTER INSERT ON pacientes
FOR EACH ROW
BEGIN
    INSERT INTO historial_altas (id_paciente, nombre, edad, ciudad)
    VALUES (NEW.id_paciente, NEW.nombre, NEW.edad, NEW.ciudad);
END //
DELIMITER ;

INSERT INTO pacientes (nombre, edad, ciudad)
VALUES ('Laura Sánchez', 29, 'Bilbao');

SELECT * FROM historial_altas;