-- Crear la base de datos
CREATE DATABASE examen_practico;
USE examen_practico;

-- Crear tabla de clientes
CREATE TABLE clientes (
    id_cliente INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    ciudad VARCHAR(100)
);

-- Crear tabla de pedidos
CREATE TABLE pedidos (
    id_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_cliente INT,
    producto VARCHAR(100),
    cantidad INT,
    fecha_pedido DATE,
    FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente)
);

-- Crear tabla de productos
CREATE TABLE productos (
    id_producto INT AUTO_INCREMENT PRIMARY KEY,
    nombre_producto VARCHAR(100) NOT NULL,
    precio DECIMAL(10, 2)
);

-- Crear tabla de ventas
CREATE TABLE ventas (
    id_venta INT AUTO_INCREMENT PRIMARY KEY,
    id_producto INT,
    cantidad INT,
    fecha_venta DATE,
    FOREIGN KEY (id_producto) REFERENCES productos(id_producto)
);

-- Insertar datos en clientes
INSERT INTO clientes (nombre, ciudad) VALUES
('Juan Pérez', 'Madrid'),
('Ana García', 'Barcelona'),
('Luis Fernández', 'Valencia'),
('María López', 'Sevilla');

-- Insertar datos en pedidos
INSERT INTO pedidos (id_cliente, producto, cantidad, fecha_pedido) VALUES
(1, 'Laptop', 1, '2025-01-01'),
(2, 'Teléfono', 2, '2025-01-02'),
(3, 'Teclado', 3, '2025-01-03'),
(4, 'Ratón', 1, '2025-01-04');

-- Insertar datos en productos
INSERT INTO productos (nombre_producto, precio) VALUES
('Laptop', 1200.50),
('Teléfono', 600.00),
('Teclado', 50.00),
('Ratón', 25.00);

-- Insertar datos en ventas
INSERT INTO ventas (id_producto, cantidad, fecha_venta) VALUES
(1, 1, '2025-01-05'),
(2, 2, '2025-01-06'),
(3, 5, '2025-01-07'),
(4, 10, '2025-01-08');

-- ----------------------------------------------------------------------------------------

-- Mostrar los nombres de los clientes junto con los productos que han pedido:
SELECT c.nombre, pe.producto
FROM clientes c
INNER JOIN pedidos pe ON c.id_cliente = pe.id_cliente;

-- Mostrar todos los clientes, incluso los que no tienen pedidos:
SELECT c.nombre, pe.producto
FROM clientes c
LEFT JOIN pedidos pe ON c.id_cliente = pe.id_cliente;

-- Crear un procedimiento para insertar un pedido:

DELIMITER //
	CREATE PROCEDURE insertar_pedido(
		IN n_id_cliente INT,
		IN n_producto VARCHAR (100),
        IN n_cantidad INT (3),
        IN n_fecha_pedido DATE)
    
        BEGIN
			INSERT INTO pedidos (id_cliente, producto, cantidad, fecha_pedido) 
            VALUES (n_id_cliente, n_producto, n_cantidad, n_fecha_pedido);
        END//
DELIMITER ;

-- Haz la llamada

CALL insertar_pedido(1, "Microfono", 2, '2025-02-05');

SELECT * FROM pedidos;
 -- he insertado el pedido de dos microfonos para el usuario 1

-- busca en la tabla solo los pedidos realizados por el cliente seleccionado 

SELECT producto FROM pedidos WHERE id_cliente IN (SELECT id_cliente FROM clientes WHERE nombre =  "Juan Pérez") ;
-- subconsulta para obtener lo que ha pedido esa persona, y viendo que en la actvidad anterior le he insertado otro producto
-- ahora sale que tiene 2

-- crea una transaccion con un condicional ( verifica inserción)

DELIMITER //
	CREATE PROCEDURE transaccion_condicional(
		IN n_id_cliente VARCHAR (100),
        IN n_producto VARCHAR (100),
        IN n_cantidad INT (3),
        IN n_fecha_pedido DATE)
	BEGIN
		DECLARE v_id_cliente INT; -- ALMACENA EL ID DEL CLIENTE
        DECLARE cliente_existe BOOL DEFAULT FALSE; -- VERIFICA SI EXISTE
        
        SELECT id_cliente INTO v_id_cliente -- verifica si el usuario existe y su id
        FROM clientes
        WHERE id_cliente = n_id_cliente;
        
        IF v_id_cliente IS NOT NULL THEN -- si el id del cliente existe, pues es true
			SET cliente_existe = TRUE;
		END IF;
        
        IF cliente_existe THEN
			START TRANSACTION;
            INSERT INTO pedidos (id_cliente, producto, cantidad, fecha_pedido) 
            VALUES (n_id_cliente, n_producto, n_cantidad, n_fecha_pedido);
            COMMIT; -- Si el cliente existe pues le inserta todos los datos
            SELECT "USUARIO INCERTADO";
		ELSE
			ROLLBACK;
            SELECT "no existe tal usuario";
		END IF;
    END//
DELIMITER ;

DROP PROCEDURE IF EXISTS transaccion_condicional;
-- realiza la llamada

CALL transaccion_condicional(7, "Microfono", 2, '2025-02-05');

CALL transaccion_condicional(1, "Alfombrilla", 2, '2025-02-05');

SELECT * FROM pedidos;