DROP DATABASE IF EXISTS practicas;
CREATE DATABASE practicas;
USE practicas;
CREATE TABLE practicas
(
 id INT AUTO_INCREMENT PRIMARY KEY,
 alumno VARCHAR(25) NOT NULL,
 empresa VARCHAR(25) NOT NULL
);
INSERT INTO practicas (alumno, empresa)
VALUES ('Ricardo Sornosa', 'Progresa');
INSERT INTO practicas (alumno, empresa)
VALUES ('Juanjo Casanova', 'Progresse');