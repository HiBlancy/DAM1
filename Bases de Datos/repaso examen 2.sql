
CREATE DATABASE tienda_libros;
USE tienda_libros;


CREATE TABLE autores (
    id_autor INT AUTO_INCREMENT PRIMARY KEY,
    nombre_autor VARCHAR(100) NOT NULL,
    nacionalidad VARCHAR(100)
);


CREATE TABLE libros (
    id_libro INT AUTO_INCREMENT PRIMARY KEY,
    titulo VARCHAR(200) NOT NULL,
    id_autor INT,
    precio DECIMAL(10, 2),
    FOREIGN KEY (id_autor) REFERENCES autores(id_autor)
);


CREATE TABLE ventas (
    id_venta INT AUTO_INCREMENT PRIMARY KEY,
    id_libro INT,
    cantidad INT,
    fecha_venta DATE,
    FOREIGN KEY (id_libro) REFERENCES libros(id_libro)
);


INSERT INTO autores (nombre_autor, nacionalidad) VALUES
('Gabriel García Márquez', 'Colombiana'),
('Isabel Allende', 'Chilena'),
('J.K. Rowling', 'Británica'),
('Haruki Murakami', 'Japonesa');


INSERT INTO libros (titulo, id_autor, precio) VALUES
('Cien años de soledad', 1, 20.00),
('La casa de los espíritus', 2, 15.00),
('Harry Potter y la piedra filosofal', 3, 25.00),
('Tokio Blues', 4, 18.00);

-- Insertar datos en ventas
INSERT INTO ventas (id_libro, cantidad, fecha_venta) VALUES
(1, 5, '2025-01-01'),
(2, 3, '2025-01-02'),
(3, 10, '2025-01-03'),
(4, 7, '2025-01-04');


-- ____________________________________________________________________________________________________

-- Mostrar el título de los libros junto con el nombre del autor:
SELECT l.titulo, a.nombre_autor
FROM libros l
JOIN autores a ON a.id_autor = l.id_autor;

-- Mostrar todas las ventas realizadas, incluyendo los libros que no tienen ventas registradas:
SELECT v.cantidad, v.fecha_venta, l.titulo
FROM ventas v
LEFT JOIN libros l ON l.id_libro = v.id_libro;

-- Encontrar el libro con el precio más alto:
SELECT titulo
FROM libros
ORDER BY precio DESC
LIMIT 1;

-- Insertar un nuevo autor con un procedimiento:
DELIMITER //

CREATE PROCEDURE insertar_nuevo_autor(
	IN  n_nombre_autor VARCHAR(100),
    IN n_nacionalidad VARCHAR(100))
    
    BEGIN
    
    INSERT INTO autores (nombre_autor, nacionalidad) VALUES (n_nombre_autor, n_nacionalidad);
    
    END //

DELIMITER ;

CALL insertar_nuevo_autor("Hermann Hesse", "Aleman");

SELECT * FROM autores;

-- transaccion inserta una venta  y confirma los cambios 
DELIMITER //

CREATE PROCEDURE nueva_venta(
	IN  n_nombre_libro VARCHAR(100),
    IN n_cantidad INT(3))
    
    BEGIN
    START TRANSACTION;
    
    INSERT INTO ventas (titulo, cantidad) VALUES (n_nombre_libro, n_cantidad);
    
    -- Si el libro que se quiere vender existe pues se hace la venta y se hace commit si no rollbakc
    COMMIT;
    
    -- si se quiere revertir
    -- ROLLBACK;
    
    END //

DELIMITER ;

-- llama al procedimiento:
