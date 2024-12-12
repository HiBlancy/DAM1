create database clase;
use clase;

drop database clase;

CREATE TABLE usuarios (id_usuario INT PRIMARY KEY auto_increment, nombre_usuario VARCHAR (100));

CREATE TABLE ordenes (id_orden INT PRIMARY KEY AUTO_INCREMENT, 
id_usuario INT, descripcion VARCHAR (20), 
FOREIGN KEY (id_usuario) REFERENCES usuarios (id_usuario));

INSERT INTO usuarios(nombre_usuario) VALUES 
    ("Juan Perez"), 
    ("Ana Lopez");

INSERT INTO ordenes (id_usuario, descripcion) VALUES  
    (1, "Orden de Laptop"), 
    (1, "Orden de Teclado"), 
    (2, "Orden de Monitor");

SET SQL_SAFE_UPDATES = 0;

SET SQL_SAFE_UPDATES = 1;

UPDATE usuarios SET id_usuario = 10 WHERE nombre_usuario = "Juan Perez";
SELECT * FROM ordenes;

DELETE FROM usuarios WHERE nombre_usuario = "Ana Lopez";

ALTER TABLE ordenes 
	DROP FOREIGN KEY fk_ordenes_usuarios;

ALTER TABLE ordenes 
	ADD CONSTRAINT fk_ordenes_usuarios 
    FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario) 
    ON DELETE CASCADE 
    ON UPDATE CASCADE;