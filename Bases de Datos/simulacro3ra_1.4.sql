CREATE DATABASE tienda_online;
USE tienda_online;

CREATE TABLE productos (
id_producto INT AUTO_INCREMENT PRIMARY KEY,
nombre VARCHAR(100) NOT NULL,
precio DECIMAL(10,2) NOT NULL
);

CREATE TABLE clientes (
id_cliente INT AUTO_INCREMENT PRIMARY KEY,
nombre VARCHAR(100) NOT NULL,
email VARCHAR(100) UNIQUE NOT NULL
);

CREATE TABLE pedidos (
id_pedido INT AUTO_INCREMENT PRIMARY KEY,
id_cliente INT,
id_producto INT,
fecha_pedido DATE NOT NULL,
cantidad INT NOT NULL,
total DECIMAL(10,2),
-- Añadir claves foráneas aquí
FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente),
FOREIGN KEY (id_producto) REFERENCES productos(id_producto)
);

CREATE TABLE pagos (
id_pago INT AUTO_INCREMENT PRIMARY KEY,
id_pedido INT,
monto DECIMAL(10,2),
fecha_pago DATE DEFAULT '2025-04-01',
-- Añadir clave foránea aquí
 FOREIGN KEY (id_pedido) REFERENCES pedidos(id_pedido)
);

INSERT INTO productos(nombre, precio) VALUES
("Ratón inalámbrico", 20.00),
("Teclado mecánico", 50.00);

INSERT INTO clientes(nombre, email) VALUES
("Laura Gómez", "laura@gmail.com"),
("Pedro Torres", "pedro@gmail.com");

INSERT INTO pedidos(id_cliente, id_producto, fecha_pedido, cantidad, total) VALUES
(1, 1, "2025-04-10", 2, 40.00),
(2, 2, "2025-04-11", 1, 50.00);

INSERT INTO pagos(id_pedido, monto) VALUES
(1, 40.00),
(2, 50.00);


-- Ejercicio 1: Creación de la estructura de la base de datos (10 puntos)
-- Tu tarea es completar las claves foráneas y restricciones faltantes.
-- 2 a tabla de pedidos y 1 a pagos

-- Ejercicio 2: Creación de Vistas (20 puntos)
-- vista_pedidos_detalle: Mostrar el nombre del cliente, nombre del producto, fecha y total del pedido.
CREATE VIEW vista_pedidos_detalle AS
SELECT
	c.nombre AS NombreCliente,
    pr.nombre AS NombreProducto,
    p.fecha_pedido,
    p.total
FROM clientes c
JOIN
	pedidos p ON p.id_cliente = c.id_cliente
JOIN 
	productos pr ON pr.id_producto = p.id_producto;

SELECT * FROM vista_pedidos_detalle;

-- vista_productos_mas_vendidos: Mostrar los productos ordenados por cantidad vendida.

CREATE VIEW vista_productos_mas_vendidos AS
SELECT
    pr.id_producto,
    pr.nombre AS NombreProducto,
    pr.precio,
    SUM(p.cantidad) AS TotalVendido
FROM productos pr
LEFT JOIN pedidos p ON pr.id_producto = p.id_producto
GROUP BY pr.id_producto, pr.nombre, pr.precio
ORDER BY TotalVendido DESC;

SELECT * FROM vista_productos_mas_vendidos;

-- vista_clientes_con_pagos: Mostrar los clientes que han pagado al menos un pedido.

CREATE VIEW vista_clientes_con_pagos AS
SELECT
	c.nombre AS NombreCliente,
    c.email
FROM 
    clientes c
JOIN 
    pedidos p ON c.id_cliente = p.id_cliente
JOIN 
    pagos pg ON p.id_pedido = pg.id_pedido
WHERE 
    pg.monto > 0;
    
SELECT * FROM vista_clientes_con_pagos;

-- Ejercicio 3: Procedimientos Almacenados (30 puntos)
-- Crear un procedimiento para calcular el total de ingresos.

DELIMITER //
CREATE PROCEDURE calcular_ingresos_totales()
BEGIN
    SELECT SUM(total) AS ingresos_totales FROM pedidos;
END //
DELIMITER ;

CALL calcular_ingresos_totales();

-- Crear un procedimiento para registrar un nuevo pago.

DELIMITER //
CREATE PROCEDURE registrar_pago(
    IN p_id_pedido INT,
    IN p_monto DECIMAL(10,2)
)
BEGIN
    DECLARE total_pedido DECIMAL(10,2);
    
    SELECT total INTO total_pedido FROM pedidos WHERE id_pedido = p_id_pedido;
    
    IF p_monto <= 0 THEN
        SELECT 'Error - Monto debe ser positivo' AS resultado;
	ELSEIF p_monto > total_pedido THEN
        SELECT 'Error -  excede el total del pedido' AS resultado;
    ELSE
        INSERT INTO pagos(id_pedido, monto, fecha_pago)
        VALUES (p_id_pedido, p_monto, CURDATE()); -- crudate para la fecha actual
        
        SELECT 'registrado correctamente' AS resultado;
    END IF;
END //
DELIMITER ;

CALL registrar_pago(1, 12.00);
SELECT * FROM pedidos;


-- Crear un procedimiento que muestre todos los pedidos de un cliente (pasando su id como parámetro).

DELIMITER //
CREATE PROCEDURE mostrar_pedidos_cliente(
    IN p_id_cliente INT
)
BEGIN
    SELECT 
        p.id_pedido,
        pr.nombre AS producto,
        p.cantidad,
        p.total,
        p.fecha_pedido
    FROM 
        pedidos p
    JOIN 
        productos pr ON p.id_producto = pr.id_producto
    WHERE 
        p.id_cliente = p_id_cliente
    ORDER BY 
        p.fecha_pedido DESC;
END //
DELIMITER ;

CALL mostrar_pedidos_cliente(1);

-- Ejercicio 4: Triggers (30 puntos)
-- Trigger evitar_pedidos_sin_cantidad: Evitar que se inserten pedidos con cantidad menor o igual a 0.

DELIMITER //
CREATE TRIGGER evitar_pedidos_sin_cantidad
BEFORE INSERT ON pedidos
FOR EACH ROW
BEGIN
    IF NEW.cantidad <= 0 THEN
        SIGNAL SQLSTATE '45000' 
        SET MESSAGE_TEXT = 'Error: La cantidad debe ser mayor que 0';
    END IF;
END //
DELIMITER ;

-- Esto debería fallar
INSERT INTO pedidos(id_cliente, id_producto, fecha_pedido, cantidad) 
VALUES (1, 1, '2025-04-15', 0);

-- Trigger actualizar_total_pedido: Al insertar un pedido, calcular el total multiplicando cantidad * precio del producto.

DELIMITER //
CREATE TRIGGER actualizar_total_pedido
BEFORE INSERT ON pedidos
FOR EACH ROW
BEGIN
    DECLARE precio_producto DECIMAL(10,2);
    
    SELECT precio INTO precio_producto 
    FROM productos 
    WHERE id_producto = NEW.id_producto;
    
    SET NEW.total = NEW.cantidad * precio_producto;
END //
DELIMITER ;

INSERT INTO pedidos(id_cliente, id_producto, fecha_pedido, cantidad) 
VALUES (1, 1, '2025-04-15', 2);

-- Verificar el resultado
SELECT * FROM pedidos WHERE id_pedido = LAST_INSERT_ID();