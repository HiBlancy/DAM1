-- ===========================================
-- 📂 SIMULACRO DE EXAMEN - BASE DE DATOS BIBLIOTECA
-- ===========================================

CREATE DATABASE biblioteca;
USE biblioteca;

CREATE TABLE usuarios (
    id_usuario INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    direccion VARCHAR(255),
    telefono VARCHAR(20)
);

CREATE TABLE libros (
    id_libro INT AUTO_INCREMENT PRIMARY KEY,
    titulo VARCHAR(150) NOT NULL,
    autor VARCHAR(100),
    anio_publicacion INT,
    stock INT DEFAULT 1
);

CREATE TABLE prestamos (
    id_prestamo INT AUTO_INCREMENT PRIMARY KEY,
    id_usuario INT,
    id_libro INT,
    fecha_prestamo DATE,
    fecha_devolucion DATE NULL,
    FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario),
    FOREIGN KEY (id_libro) REFERENCES libros(id_libro)
);

INSERT INTO usuarios (nombre, direccion, telefono) VALUES
('Carlos Ruiz', 'Calle Mayor 5, Madrid', '600123456'),
('Elena Gómez', 'Av. de América 23, Barcelona', '611987654'),
('Pedro Sánchez', 'Paseo del Prado 12, Sevilla', '622345678');

INSERT INTO libros (titulo, autor, anio_publicacion, stock) VALUES
('Cien años de soledad', 'Gabriel García Márquez', 1967, 3),
('1984', 'George Orwell', 1949, 5),
('El Quijote', 'Miguel de Cervantes', 1605, 2),
('El Principito', 'Antoine de Saint-Exupéry', 1943, 4);

INSERT INTO prestamos (id_usuario, id_libro, fecha_prestamo, fecha_devolucion) VALUES
(1, 2, '2025-01-10', NULL),
(2, 1, '2025-01-12', NULL),
(3, 3, '2025-01-15', '2025-01-25');

-- ===========================================
-- 🔍 CONSULTAS PROPUESTAS
-- ===========================================

-- 3️ Mostrar los usuarios junto con los libros que han tomado prestados

SELECT usuarios.nombre, libros.titulo, prestamos.fecha_prestamo, prestamos.fecha_devolucion
FROM prestamos
LEFT JOIN libros ON libros.id_libro = prestamos.id_libro
LEFT JOIN usuarios ON prestamos.id_usuario = usuarios.id_usuario;

-- 4️ Mostrar todos los usuarios, incluso aquellos que no han tomado libros prestados

SELECT usuarios.nombre, libros.titulo, prestamos.fecha_prestamo, prestamos.fecha_devolucion
FROM prestamos
LEFT JOIN libros ON libros.id_libro = prestamos.id_libro
LEFT JOIN usuarios ON prestamos.id_usuario = usuarios.id_usuario;
-- Es lo mismo, todos han pillado libros 

-- 5️ Crear un procedimiento almacenado para registrar un nuevo préstamo

DELIMITER //
	CREATE PROCEDURE nuevoPrestamo(
		IN nuevo_nombre VARCHAR(100),
		IN nuevo_direccion VARCHAR(255),
		IN nuevo_telofono VARCHAR(20))
    BEGIN
		START TRANSACTION;
        INSERT INTO prestamos (id_usuario, id_libro, fecha_prestamo)
        VALUES (nuevo_id_usuario, nuevo_id_libro, nuevo_fecha_prestamo);
        COMMIT;
    END//
DELIMITER ;

CALL nuevoPrestamo (1, 3, '2025-01-25');

DROP PROCEDURE IF EXISTS nuevoPrestamo;
SHOW PROCEDURE STATUS WHERE Db = 'biblioteca';

SELECT * FROM prestamos;

-- 6️ Crear un procedimiento para registrar un nuevo usuario con control de inserción

DELIMITER //
	CREATE PROCEDURE nuevoUsuario(
		IN nuevo_nombre VARCHAR(100),
		IN nuevo_direccion VARCHAR(255),
		IN nuevo_telefono VARCHAR(20))
    BEGIN
		DECLARE nuevo_usuario INT;
        START TRANSACTION;
        SELECT COUNT(*) INTO nuevo_usuario 
        FROM usuarios
        WHERE nombre = nuevo_nombre AND telefono = nuevo_telefono;
        
        IF nuevo_usuario = 0 THEN
			INSERT INTO usuarios (nombre, direccion, telefono)
			VALUES (nuevo_nombre, nuevo_direccion, nuevo_telefono);
            COMMIT;
        ELSE
			ROLLBACK;
		END IF;
    END//
DELIMITER ;

DROP PROCEDURE IF EXISTS nuevoUsuario;
CALL nuevoUsuario("Pedro", "nueva direccion 123", "56456456");

SELECT * FROM usuarios;

-- 7️ Buscar los préstamos de un usuario específico utilizando una consulta normal

SELECT usuarios.nombre, prestamos.fecha_prestamo
FROM usuarios
JOIN prestamos ON usuarios.id_usuario = prestamos.id_usuario
WHERE usuarios.nombre = "Elena Gómez";

-- 8️ Buscar los préstamos de un usuario específico utilizando una subconsulta

SELECT nombre, titulo, fecha_prestamo, fecha_devolucion
FROM usuarios
JOIN libros ON libros.id_libro = usuarios.id_usuario
WHERE id_usuario IN (SELECT id_usuario FROM prestamos WHERE id_usuario = 1);

-- 9 Crear un procedimiento almacenado para obtener los préstamos de un usuario por su nombre

DELIMITER //

CREATE PROCEDURE obtenerPrestamosPorNombre(
    IN nombre_usuario VARCHAR(100)
)
BEGIN
    SELECT 
        u.nombre AS usuario,
        l.titulo AS libro,
        p.fecha_prestamo,
        p.fecha_devolucion
    FROM prestamos p
    JOIN usuarios u ON p.id_usuario = u.id_usuario
    JOIN libros l ON p.id_libro = l.id_libro
    WHERE u.nombre = nombre_usuario;
END //

DELIMITER ;

CALL obtenerPrestamosPorNombre('Carlos Ruiz');


-- SUBCONSULTAS EXTRAS
-- a) Mostrar los usuarios que NO han realizado ningún préstamo
-- b) Obtener los libros que han sido prestados al menos una vez
-- c) Obtener el libro más prestado
-- d) Mostrar la cantidad total de libros prestados hasta ahora