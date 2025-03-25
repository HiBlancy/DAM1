CREATE DATABASE gestion_ventas;
USE gestion_ventas;

CREATE TABLE comerciales (
    id_comercial INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    telefono VARCHAR(20),
    comision DECIMAL(5,2) DEFAULT 5.00
);

CREATE TABLE productos (
    id_producto INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    precio DECIMAL(10,2) NOT NULL
);

CREATE TABLE clientes (
    id_cliente INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    telefono VARCHAR(20)
);

CREATE TABLE ventas (
    id_venta INT AUTO_INCREMENT PRIMARY KEY,
    id_comercial INT,
    id_cliente INT,
    fecha_venta DATE NOT NULL,
    total DECIMAL(10,2),
    FOREIGN KEY (id_comercial) REFERENCES comerciales(id_comercial)
);
 
CREATE TABLE pagos (
    id_pago INT AUTO_INCREMENT PRIMARY KEY,
    id_venta INT,
    monto DECIMAL(10,2),
    fecha_pago DATE
);

-- EJERCICIO 1
-- tabla adicional necesaria para registrar los productos de cada venta
CREATE TABLE detalles_venta (
    id_detalle INT AUTO_INCREMENT PRIMARY KEY,
    id_venta INT NOT NULL,
    id_producto INT NOT NULL,
    cantidad INT NOT NULL DEFAULT 1,
    precio_unitario DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (id_venta) REFERENCES ventas(id_venta),
    FOREIGN KEY (id_producto) REFERENCES productos(id_producto)
);

-- anadir relacion faltante en ventas
ALTER TABLE ventas
ADD FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente);

-- anadir columna para control de pagos
ALTER TABLE ventas
ADD COLUMN total_pagado DECIMAL(10,2) DEFAULT 0.00;

-- EJERCICIO 2
-- vista para mostrar el detalle de ventas con nombres de comercial y cliente
-- combina info de ventas, comeciales y clientes
CREATE VIEW ventas_detalle AS
SELECT 
    v.id_venta,                -- ID unico de la venta
    c.nombre AS comercial,     -- nombre del comercial
    cl.nombre AS cliente,      -- nombre del cliente
    v.fecha_venta,             -- fecha que se realizo la venta
    v.total,                   -- cantidad total de la venta
    (v.total - v.total_pagado) AS pendiente_pago  -- cantidad de pago restante
FROM ventas v                  -- tabla principal ventas
-- este join relaciona las ventas con los comerciales
JOIN comerciales c ON v.id_comercial = c.id_comercial
-- este relaciona las ventas con los clientes
JOIN clientes cl ON v.id_cliente = cl.id_cliente;
-- une mediante el id_cliente que existe de ambas tablas

-- consulta todos los registros de la vista
SELECT * FROM ventas_detalle;

-- Vista para listar productos mas vendidos
CREATE VIEW productos_mas_vendidos AS
SELECT 
    p.nombre AS producto,                   -- nombre del producto
    COUNT(dv.id_producto) AS veces_vendido, -- cuantas veces fue vendido
    SUM(dv.cantidad) AS unidades_vendidas,  -- total de unidades vendidas
    SUM(dv.cantidad * dv.precio_unitario) AS importe_total  -- valor total vendido
FROM productos p
JOIN detalles_venta dv ON p.id_producto = dv.id_producto  -- une con detalles
GROUP BY p.id_producto, p.nombre          -- agrupa por producto
ORDER BY unidades_vendidas DESC;          -- ordena por volumen descendente

SELECT * FROM productos_mas_vendidos;

-- Vista para mostrar ventas por comercial
CREATE VIEW ventas_por_comercial AS
SELECT 
    c.id_comercial,                      -- ID del comercial
    c.nombre AS comercial,               -- nombre del vendedor
    COUNT(v.id_venta) AS total_ventas,   -- cantidad de ventas realizadas
    SUM(v.total) AS recaudacion_total,   -- monto total vendido
    SUM(v.total * c.comision / 100) AS comision_total  -- comisiones generadas
FROM comerciales c
LEFT JOIN ventas v ON c.id_comercial = v.id_comercial  -- une con ventas
GROUP BY c.id_comercial, c.nombre;       -- agrupa por comercial

SELECT * FROM ventas_por_comercial;

-- EJERCICIO 3
-- Procedimiento para registrar un pago
DELIMITER $$
CREATE PROCEDURE registrar_pago(
    IN venta_id INT,               -- ID de la venta a la que se aplica el pago
    IN monto_pago DECIMAL(10,2)    -- monto del pago a registrar
)
BEGIN
    -- registrar el pago en la tabla de pagos
    INSERT INTO pagos (id_venta, monto, fecha_pago)
    VALUES (venta_id, monto_pago, CURDATE());
    
    -- actualizar el total pagado en la tabla de ventas
    UPDATE ventas
    SET total_pagado = total_pagado + monto_pago
    WHERE id_venta = venta_id;
END $$
DELIMITER ;

CALL registrar_pago();

-- Procedimiento para calcular la comisión de un comercial
DELIMITER $$
CREATE PROCEDURE calcular_comision(
    IN comercial_id INT  -- ID del comercial
)
BEGIN
    -- calcula las comisiones del comercial especificado
    SELECT 
        c.nombre AS comercial,            -- muestra el nombre
        SUM(v.total * c.comision / 100) AS comision_total,  -- calcula comisiones
        COUNT(v.id_venta) AS cantidad_ventas,  -- cuenta cuantas ventas ha realizado
        SUM(v.total) AS total_ventas      -- suma el monto total de todas sus ventas
    FROM 
        comerciales c
    LEFT JOIN                             -- LEFT JOIN incluir comerciales sin ventas
        ventas v ON c.id_comercial = v.id_comercial
    WHERE 
        c.id_comercial = comercial_id     -- filtra solo por el comercial especificado
    GROUP BY 
        c.id_comercial, c.nombre;         -- agrupa resultados por comercial
END $$
DELIMITER ;

CALL calcular_comision();

-- EJERCICIO 4
-- Cada vez que se inserta un pago, actualizar el total pagado.
DELIMITER $$
CREATE TRIGGER actualizar_total_venta
AFTER INSERT ON pagos  -- se activa automaticamente despues de insertar un pago
FOR EACH ROW           -- se ejecuta para cada fila insertada
BEGIN
    -- actualiza el total pagado en la tabla ventas
    UPDATE ventas
    SET total_pagado = total_pagado + NEW.monto  -- suma el nuevo monto al total existente
    WHERE id_venta = NEW.id_venta;  -- solo para la venta relacionada con el pago
    
END $$
DELIMITER ;

-- No permitir insertar una venta sin comercial asignado.
DELIMITER $$
CREATE TRIGGER evitar_ventas_sin_comercial
BEFORE INSERT ON ventas  -- se ejecuta antes de insertar en la tabla ventas
FOR EACH ROW             -- aplica a cada fila 
BEGIN
    -- verifica que el campo id_comercial tenga un valor
    IF NEW.id_comercial IS NULL THEN
        -- cancela la operacion de insercion si no hay comercial asignado
        SET MESSAGE_TEXT = 'asignacion de comercial requerida';
    END IF;
END $$
DELIMITER ;