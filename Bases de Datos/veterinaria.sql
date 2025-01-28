CREATE DATABASE veterinaria;
USE veterinaria;

CREATE TABLE `DUEÑO` (
  `idDueño` INT NOT NULL,
  `nombre` VARCHAR(45) NOT NULL,
  `apellidos` VARCHAR(45) NOT NULL,
  `domicilio` VARCHAR(45) NOT NULL,
  `telefono` INT NOT NULL,
  PRIMARY KEY (`idDueño`)
) ENGINE = InnoDB;

CREATE TABLE `MES` (
  `idMes` INT NOT NULL,
  `nombre` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`idMes`)
) ENGINE = InnoDB;

CREATE TABLE `ESPECIE` (
  `idEspecie` INT NOT NULL,
  `nombre` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`idEspecie`)
) ENGINE = InnoDB;

CREATE TABLE `RAZA` (
  `idRAZA` INT NOT NULL,
  `nombre` VARCHAR(45) NOT NULL,
  `ESPECIE_idEspecie` INT NOT NULL,
  PRIMARY KEY (`idRAZA`, `ESPECIE_idEspecie`),
  FOREIGN KEY (`ESPECIE_idEspecie`) REFERENCES `ESPECIE` (`idEspecie`)
) ENGINE = InnoDB;

CREATE TABLE `MASCOTA` (
  `idMascota` INT NOT NULL,
  `nombre` VARCHAR(45) NOT NULL,
  `peso` VARCHAR(45) NOT NULL,
  `edad` VARCHAR(45) NOT NULL,
  `color` VARCHAR(45) NOT NULL,
  `Mes_idMes` INT NOT NULL,
  `DUEÑO_idDueño` INT NOT NULL,
  `RAZA_idRAZA` INT NOT NULL,
  PRIMARY KEY (`idMascota`, `Mes_idMes`, `DUEÑO_idDueño`, `RAZA_idRAZA`),
  FOREIGN KEY (`DUEÑO_idDueño`) REFERENCES `DUEÑO` (`idDueño`),
  FOREIGN KEY (`Mes_idMes`) REFERENCES `MES` (`idMes`),
  FOREIGN KEY (`RAZA_idRAZA`) REFERENCES `RAZA` (`idRAZA`)
) ENGINE = InnoDB;

CREATE TABLE `HISTORIAL` (
  `idHistorial` INT NOT NULL,
  `fecha` DATE NOT NULL,
  `motivoAtencion` VARCHAR(45) NOT NULL,
  `diagnostico` VARCHAR(45) NOT NULL,
  `MASCOTA_idMascota` INT NOT NULL,
  PRIMARY KEY (`idHistorial`, `MASCOTA_idMascota`),
  FOREIGN KEY (`MASCOTA_idMascota`) REFERENCES `MASCOTA` (`idMascota`)
) ENGINE = InnoDB;

CREATE TABLE `VETERINARIO` (
  `idVeterinario` INT NOT NULL,
  `nombre` VARCHAR(45) NOT NULL,
  `apellido` VARCHAR(45) NOT NULL,
  `telefono` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`idVeterinario`)
) ENGINE = InnoDB;

CREATE TABLE `CITA` (
  `idCita` INT NOT NULL,
  `fechaAtencion` DATE NOT NULL,
  `proximaCita` DATE,
  `VETERINARIO_idVeterinario` INT NOT NULL,
  `HISTORIAL_idHistorial` INT NOT NULL,
  PRIMARY KEY (`idCita`, `VETERINARIO_idVeterinario`, `HISTORIAL_idHistorial`),
  FOREIGN KEY (`VETERINARIO_idVeterinario`) REFERENCES `VETERINARIO` (`idVeterinario`),
  FOREIGN KEY (`HISTORIAL_idHistorial`) REFERENCES `HISTORIAL` (`idHistorial`)
) ENGINE = InnoDB;

CREATE TABLE `ENFERMEDAD` (
  `idEnfermedad` INT NOT NULL,
  `nombre` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`idEnfermedad`)
) ENGINE = InnoDB;

CREATE TABLE `VACUNA` (
  `idVacuna` INT NOT NULL,
  `tipoVacuna` VARCHAR(45) NOT NULL,
  `numDosis` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`idVacuna`)
) ENGINE = InnoDB;

CREATE TABLE IF NOT EXISTS `veterinaria`.`HISTORIAL_has_VACUNA` (
  `HISTORIAL_idHistorial` INT(11) NOT NULL,
  `VACUNA_idVacuna` INT(11) NOT NULL,
  PRIMARY KEY (`HISTORIAL_idHistorial`, `VACUNA_idVacuna`),
  INDEX `fk_HISTORIAL_has_VACUNAS_VACUNAS1_idx` (`VACUNA_idVacuna` ASC) VISIBLE,
  INDEX `fk_HISTORIAL_has_VACUNAS_HISTORIAL1_idx` (`HISTORIAL_idHistorial` ASC) VISIBLE,
  CONSTRAINT `fk_HISTORIAL_has_VACUNAS_HISTORIAL1`
    FOREIGN KEY (`HISTORIAL_idHistorial`)
    REFERENCES `veterinaria`.`HISTORIAL` (`idHistorial`),
  CONSTRAINT `fk_HISTORIAL_has_VACUNAS_VACUNAS1`
    FOREIGN KEY (`VACUNA_idVacuna`)
    REFERENCES `veterinaria`.`VACUNA` (`idVacuna`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8;

CREATE TABLE IF NOT EXISTS `veterinaria`.`HISTORIAL_has_ENFERMEDAD` (
  `HISTORIAL_idHistorial` INT(11) NOT NULL,
  `ENFERMEDAD_idEnfermedad` INT(11) NOT NULL,
  PRIMARY KEY (`HISTORIAL_idHistorial`, `ENFERMEDAD_idEnfermedad`),
  INDEX `fk_HISTORIAL_has_ENFERMEDAD_ENFERMEDAD1_idx` (`ENFERMEDAD_idEnfermedad` ASC) VISIBLE,
  INDEX `fk_HISTORIAL_has_ENFERMEDAD_HISTORIAL1_idx` (`HISTORIAL_idHistorial` ASC) VISIBLE,
  CONSTRAINT `fk_HISTORIAL_has_ENFERMEDAD_HISTORIAL1`
    FOREIGN KEY (`HISTORIAL_idHistorial`)
    REFERENCES `veterinaria`.`HISTORIAL` (`idHistorial`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_HISTORIAL_has_ENFERMEDAD_ENFERMEDAD1`
    FOREIGN KEY (`ENFERMEDAD_idEnfermedad`)
    REFERENCES `veterinaria`.`ENFERMEDAD` (`idEnfermedad`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8;


insert into DUEÑO values(1,"Laura","Velez","Av Siempre Viva 123",32495734);
insert into DUEÑO values(2,"Camilo","Perez","Cra 34 # 34-56",34078956);
insert into DUEÑO values(3,"Lorena","Goméz","Cll 9a # 234-56",30095876);
insert into DUEÑO values(4,"Andres","Murcia","Av 17 %# 5 -67",32043570);
insert into DUEÑO values(5,"Hanna","Velandia","Transversal 5 # 45-87",32960395);
insert into DUEÑO values(6,"Lady","Vargas","Cra 34 # 7 - 34",34508909);

insert into VETERINARIO values(11,"Santiago","Avella",34374814);
insert into VETERINARIO values(22,"Diana","Rodrigues",30290566);
insert into VETERINARIO values(33,"Alejanda","Mora",32156734);


insert into ENFERMEDAD(idEnfermedad,nombre) values(1,"Leishmaniosis");
insert into ENFERMEDAD(idEnfermedad,nombre) values(2,"Parvovirus");
insert into ENFERMEDAD(idEnfermedad,nombre) values(3,"Moquillo");
insert into ENFERMEDAD(idEnfermedad,nombre) values(4,"Artrosis");
insert into ENFERMEDAD(idEnfermedad,nombre) values(5,"Problemas digestivos");
insert into ENFERMEDAD(idEnfermedad,nombre) values(6,"Problemas urinarios");
insert into ENFERMEDAD(idEnfermedad,nombre) values(7,"Brucelosis");
insert into ENFERMEDAD(idEnfermedad,nombre) values(8,"Psitacosis");
insert into ENFERMEDAD(idEnfermedad,nombre) values(9,"Tularemia");
insert into ENFERMEDAD(idEnfermedad,nombre) values(10,"Leucemia felina");
insert into ENFERMEDAD(idEnfermedad,nombre) values(11,"Inmunodeficiencia felina (SIDA felino)");
insert into ENFERMEDAD(idEnfermedad,nombre) values(12,"(FUS o FLUTD)");
insert into ENFERMEDAD(idEnfermedad,nombre) values(0,"Desconocido");

insert into MES values(1,"Enero");
insert into MES values(2,"Febrero");
insert into MES values(3,"Marzo");
insert into MES values(4,"Abril");
insert into MES values(5,"Mayo");
insert into MES values(6,"Junio");
insert into MES values(7,"Julio");
insert into MES values(8,"Agosto");
insert into MES values(9,"Septiembre");
insert into MES values(10,"Octubre");
insert into MES values(11,"Noviembre");
insert into MES values(12,"Diciembre");

-- perros
INSERT INTO VACUNA VALUES (1,'Parvovirosis',1) ;
INSERT INTO VACUNA VALUES  (2,'Moquillo',2);
INSERT INTO VACUNA VALUES (3,'Leptospirosis',1);
-- gatos
INSERT INTO VACUNA VALUES (4,'Calcivirosis',2) ;
INSERT INTO VACUNA VALUES  (5,'Clamidiosis felina',3);
INSERT INTO VACUNA VALUES (6,'Bordetelosis felina',1);
-- otros
INSERT INTO VACUNA VALUES (7,'Rabia',1) ;
INSERT INTO VACUNA VALUES  (8,'Mixomatisis',1);
INSERT INTO VACUNA VALUES (9,'Bordetellas',1);

-- Especies
insert into ESPECIE values(1,"Cánidos"); #Perros domesticos
insert into ESPECIE values(2,"Felino");  
insert into ESPECIE values(3,"Équidos"); #caballos
insert into ESPECIE values(4,"Leporidae"); #roedores
insert into ESPECIE values(0,"General"); #caballos

insert into RAZA values(1,"Bulldog",1);
insert into RAZA values(2,"Beagle",1);
insert into RAZA values(3,"Golde Retriever",1);
insert into RAZA values(4,"Pug",1);
insert into RAZA values(5,"Pastor Alemán",1);
insert into RAZA values(6,"Dóberma",1);
insert into RAZA values(7,"Ruso",2);
insert into RAZA values(8,"Persa",2);
insert into RAZA values(9,"Siamés",2);
insert into RAZA values(10,"Maine Coon",2);
insert into RAZA values(11,"Purasangre",3);
insert into RAZA values(12,"Frisón",3);
insert into RAZA values(13,"French Poodle",1);
insert into RAZA values(0,"Cruze",0);

-- INSERT MASCOTA
INSERT INTO MASCOTA VALUES (1,'maiky','4.5 kilos','7 años','blaco',5,5,0);
INSERT INTO MASCOTA VALUES (2,'chiripa','4.5 kilos','5 años','blaco-cafe',1,1,13);
INSERT INTO MASCOTA VALUES (3,'zeus','30.7 kilos','6 años','cafe-negro',7,4,5);
INSERT INTO MASCOTA VALUES (4,'max','10.5 kilos','8 meses','cafe',12,4,3);
INSERT INTO MASCOTA VALUES (5,'spool','6 kilos','2 años','cafe',4,4,1);
INSERT INTO MASCOTA VALUES (6,'pelusas','2.7 kilos','4 años','negro',7,6,8);
INSERT INTO MASCOTA VALUES (7,'Rayo','259.7 kilos','4 años','negro',10,2,11);
INSERT INTO MASCOTA VALUES (8,'faraon','1.5 kilos','1 años','blanco',3,3,9);

insert into HISTORIAL values(1,"2017-05-21","Vacuna","-",1); #perro
insert into HISTORIAL values(2,"2015-12-12","Vomito","Intoxicación por alimentos en mal estado",6);#gato
insert into HISTORIAL values(3,"2018-10-01","Consulta General","Todo en orden",7);#caba
insert into HISTORIAL values(4,"2018-10-01","Consulta General","Todo en orden",8);#caba
insert into HISTORIAL values(5,"2018-05-21","Vacuna","-",1); #perro
insert into HISTORIAL values(6,"2012-09-29","Vacuna","-",4);#perro
insert into HISTORIAL values(7,"2017-02-02","Corte Pelo","-",3);#perro
insert into HISTORIAL values(8,"2018-05-15","Corte Pelo","Vacuna",3);#perro
insert into HISTORIAL values(9,"2013-08-18","Corte Pelo","-",2);#perro
insert into HISTORIAL values(10,"2016-09-29","Vacuna","-",4);#perro
insert into HISTORIAL values(11,"2018-09-29","Esterilización","-",5);#perro
insert into HISTORIAL values(12,"2018-07-11","Enfermedad","Reservado",3);#perro
insert into HISTORIAL values(13,"2013-08-18","Enfermedad","Critico",2);#perro
insert into HISTORIAL values(14,"2016-09-29","Enfermedad","Reservado",4);#perro
insert into HISTORIAL values(15,"2018-09-29","Enfermedad","Sin riesgo",5);#perro

insert into HISTORIAL_has_VACUNA values(1,7);
insert into HISTORIAL_has_VACUNA values(5,7);
insert into HISTORIAL_has_VACUNA values(6,2);
insert into HISTORIAL_has_VACUNA values(10,3);

insert into Historial_has_Enfermedad values(12,3);
insert into Historial_has_Enfermedad values(14,3);
insert into Historial_has_Enfermedad values(13,1);
insert into Historial_has_Enfermedad values(15,6);
insert into Historial_has_Enfermedad values(1,3);

insert into CITA values(34,"2018-05-21","2019-05-21",11,1);
insert into CITA values(57,"2019-02-02","2019-02-02",11,7);
insert into CITA values(26,"2018-09-29","2019-09-29",22,15);
insert into CITA values(67,"2018-09-29","2018-10-03",33,14);

-- ACTIVIDADES 18/12

SELECT nombre FROM especie;

SELECT nombre FROM raza;

SELECT nombre, telefono FROM dueño;

SELECT nombre FROM especie GROUP BY nombre;

SELECT * FROM mascota WHERE nombre LIKE "m%";

SELECT * FROM raza WHERE nombre LIKE "%e";

SELECT * FROM especie WHERE nombre NOT LIKE "%r%";

SELECT COUNT(*) AS total_duenos FROM dueño;

SELECT COUNT(*) AS total_veterinarios FROM veterinario;

SELECT DISTINCT nombre AS enfermedad FROM enfermedad;

SELECT AVG(LENGTH(nombre)) AS promedio_longitud FROM dueño;

SELECT d.nombre, m.nombre 
FROM dueño d
INNER JOIN mascota m on m.dueño_iddueño = d.iddueño;

SELECT d.nombre, m.nombre, h.diagnostico, h.fecha as fecha_consulta
FROM historial h
INNER JOIN mascota m ON h.mascota_idMascota = m.idMascota
INNER JOIN dueño d ON  m.dueño_iddueño = d.iddueño;

DELIMITER //
CREATE PROCEDURE fecha_consulta_usuario(IN nombre_dueno VARCHAR(25), IN apellido_dueno VARCHAR(25))
BEGIN
SELECT d.nombre, m.nombre, h.diagnostico, h.fecha as fecha_consulta
FROM historial h
INNER JOIN mascota m ON h.mascota_idMascota = m.idMascota
INNER JOIN dueño d ON  m.dueño_iddueño = d.iddueño
WHERE d.nombre = nombre_dueno AND d.apellidos = apellido_dueno;
END //
DELIMITER ;

CALL fecha_consulta_usuario("Hanna", "Velandia");

SELECT * FROM dueño;

-- Actividades 15/1
START TRANSACTION;

insert into DUEÑO values(101,"Carlos","Perez","Calle principal 123", 1234567890);
INSERT INTO MASCOTA VALUES (201,'Luna','12 kilos','3 años','negro',1,101,1);

SELECT * FROM DUEÑO WHERE idDueño = 101;
SELECT * FROM MASCOTA WHERE idMascota = 201;

COMMIT; -- Confirmar que todo esta correcto
ROLLBACK; -- Revertir si hay errores

DELIMITER $$
CREATE PROCEDURE registrar_dueno_mascota(
IN p_idDueño INT,
IN p_nombreDueño VARCHAR(45),
IN p_apellidos VARCHAR(45),
IN p_domicilio VARCHAR(45),
IN p_telefono INT,
IN p_idMascota INT,
IN p_nombreMascota VARCHAR(45),
IN p_peso VARCHAR(45),
IN p_edad VARCHAR(45),
IN p_color VARCHAR(45),
IN p_Mes_idMes INT,
IN p_RAZA_idRAZA INT
)
BEGIN
-- Declarar variable local para verificar la operacion
DECLARE exit_status INT; -- Iniciar la transacción
START TRANSACTION;

-- Insertar los datos del dueño
INSERT INTO DUEÑO (idDueño, nombre, apellidos, domicilio, telefono)
VALUES (p_idDueño, p_nombreDueño, p_apellidos, p_domicilio, p_telefono);

-- Insertar los datos de la mascota
INSERT INTO MASCOTA (idMascota, nombre, peso, edad, color, Mes_idMes, DUEÑO_idDueño, RAZA_idRAZA)
VALUES (p_idMascota, p_nombreMascota, p_peso, p_edad, p_color, p_Mes_idMes, p_idDueño, p_RAZA_idRAZA);

-- Verificar si la mascota fue insertada
SET exit_status = (SELECT COUNT(*) FROM MASCOTA WHERE idMascota = p_idMascota);

-- Condicional para confirmar o revertir
IF exit_status > 0 THEN 
COMMIT; -- Confirmar cambios
ELSE
ROLLBACK; -- Revertir cambios
END IF;
END$$
DELIMITER ;

-- Ejericio 1
INSERT INTO DUEÑO (idDueño, nombre, apellidos, domicilio, telefono)
VALUES (101, 'Carlos', 'Pérez', 'Calle Principal 123', 1234567890);

INSERT INTO MASCOTA (idMascota, nombre, peso, edad, color, Mes_idMes, DUEÑO_idDueño, RAZA_idRAZA)
VALUES (201, 'Luna', '12kg', '3 años', 'Negro', 1, 101, 1);

-- Verificar
SELECT * FROM DUEÑO WHERE idDueño = 101;
SELECT * FROM MASCOTA WHERE idMascota = 201;

COMMIT; -- Confirmar si todo está correcto
-- ROLLBACK; -- Revertir si hay errores

-- Ejercicio 2

DELIMITER $$

CREATE PROCEDURE actualizar_proxima_cita(
    IN p_idCita INT,
    IN p_proximaCita DATE
)
BEGIN
    -- Declarar variables locales
    DECLARE fecha_atencion DATE;

    -- Iniciar la transacción
    START TRANSACTION;

    -- Obtener la fecha de atención de la cita
    SELECT fechaAtencion INTO fecha_atencion
    FROM CITA
    WHERE idCita = p_idCita;

    -- Validar que la nueva fecha sea posterior a la fecha de atención
    IF p_proximaCita > fecha_atencion THEN
        -- Actualizar la próxima cita
        UPDATE CITA
        SET proximaCita = p_proximaCita
        WHERE idCita = p_idCita;

        -- Confirmar cambios
        COMMIT;
    ELSE
        -- Revertir cambios si la fecha es inválida
        ROLLBACK;
    END IF;
END$$

DELIMITER ;

-- Ejercicio 3

DELIMITER $$

CREATE PROCEDURE eliminar_historial_clinico(
    IN p_idHistorial INT
)
BEGIN
    -- Iniciar la transacción
    START TRANSACTION;

    -- Eliminar relaciones con vacunas
    DELETE FROM HISTORIAL_has_VACUNA
    WHERE HISTORIAL_idHistorial = p_idHistorial;

    -- Eliminar relaciones con enfermedades
    DELETE FROM HISTORIAL_has_ENFERMEDAD
    WHERE HISTORIAL_idHistorial = p_idHistorial;

    -- Eliminar el historial clínico
    DELETE FROM HISTORIAL
    WHERE idHistorial = p_idHistorial;

    -- Validar que el historial se haya eliminado correctamente
    IF NOT EXISTS (SELECT 1 FROM HISTORIAL WHERE idHistorial = p_idHistorial) THEN
        -- Confirmar cambios
        COMMIT;
    ELSE
        -- Revertir cambios
        ROLLBACK;
    END IF;
END$$

DELIMITER ;

-- Ejercicio 4

DELIMITER $$

CREATE PROCEDURE registrar_consulta(
    IN p_idCita INT,
    IN p_fechaAtencion DATE,
    IN p_proximaCita DATE,
    IN p_idVeterinario INT,
    IN p_idHistorial INT,
    IN p_motivoAtencion VARCHAR(100)
)
BEGIN
    -- Iniciar la transacción
    START TRANSACTION;

    -- Registrar la nueva consulta
    INSERT INTO CITA (idCita, fechaAtencion, proximaCita, VETERINARIO_idVeterinario, HISTORIAL_idHistorial)
    VALUES (p_idCita, p_fechaAtencion, p_proximaCita, p_idVeterinario, p_idHistorial);

    -- Actualizar el historial médico
    UPDATE HISTORIAL
    SET motivoAtencion = p_motivoAtencion
    WHERE idHistorial = p_idHistorial;

    -- Validar la operación
    IF EXISTS (SELECT 1 FROM CITA WHERE idCita = p_idCita) THEN
        -- Confirmar cambios
        COMMIT;
    ELSE
        -- Revertir cambios
        ROLLBACK;
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'No se pudo registrar la consulta.';
    END IF;
END$$

DELIMITER ;

-- Ejercicio 5

DELIMITER $$

CREATE PROCEDURE aplicar_vacuna(
    IN p_idHistorial INT,
    IN p_idVacuna INT
)
BEGIN
    -- Iniciar la transacción
    START TRANSACTION;

    -- Registrar la aplicación de la vacuna
    INSERT INTO HISTORIAL_has_VACUNA (HISTORIAL_idHistorial, VACUNA_idVacuna)
    VALUES (p_idHistorial, p_idVacuna);

    -- Validar que la vacuna se registró correctamente
    IF EXISTS (
        SELECT 1
        FROM HISTORIAL_has_VACUNA
        WHERE HISTORIAL_idHistorial = p_idHistorial AND VACUNA_idVacuna = p_idVacuna
    ) THEN
        -- Confirmar cambios
        COMMIT;
    ELSE
        -- Revertir cambios
        ROLLBACK;
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'La vacuna no pudo ser registrada.';
    END IF;
END$$

DELIMITER ;
