CREATE database instituto;

USE instituto;

CREATE TABLE Alumnos (
expediente INT PRIMARY KEY,
nombre VARCHAR(50),
apellido VARCHAR(50),
fecha_nacimiento DATE,
grupo VARCHAR(20)
);

CREATE TABLE Matriculas (
expediente_alumno INT,
codigo_modulo INT,
FOREIGN KEY (expediente_alumno) REFERENCES Alumnos(expediente)
);

INSERT INTO Alumnos (expediente, nombre, apellido, fecha_nacimiento, grupo) VALUES
(1, "Antonio", "López", "2005-03-15", NULL),
(2, "Isabel", "Rodríguez", "2004-07-23", NULL),
(3, "Javier", "Díaz", "2005-11-05", NULL),
(4, "Marta", "Fernández", "2003-12-19", NULL);

INSERT INTO Matriculas (expediente_alumno, codigo_modulo) VALUES
(1, 101),
(1, 103),
(1, 105),
(2, 102),
(2, 104);

SELECT * FROM matriculas;
SELECT * FROM alumnos;

SELECT Alumnos.*, Matriculas.* FROM Alumnos LEFT JOIN Matriculas ON Alumnos.expediente = Matriculas.expediente_alumno;

SELECT alumnos.* FROM alumnos LEFT JOIN matriculas ON alumnos.expediente = matriculas.expediente_alumno WHERE matriculas.expediente_alumno IS NULL;

SET SQL_SAFE_UPDATES = 0;

DELETE Alumnos FROM Alumnos LEFT JOIN Matriculas ON Alumnos.expediente = Matriculas.expediente_alumno WHERE Matriculas.expediente_alumno IS NULL;

SET SQL_SAFE_UPDATES = 1;

-- DROP database instituto;

UPDATE alumnos
LEFT JOIN matriculas ON alumnos.expediente = matriculas.expediente_alumno 
SET alumnos.grupo = 
	CASE 
		WHEN matriculas.expediente_alumno  IS NOT NULL THEN "matriculado" 
        ELSE "sin matricula" 
	END;
