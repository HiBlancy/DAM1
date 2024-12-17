create database vistas;
use vistas;

-- Crear tabla clientes
  CREATE TABLE clientes (
      id_cliente INT PRIMARY KEY AUTO_INCREMENT,
      nombre_cliente VARCHAR(100),
      correo_cliente VARCHAR(100),
      estado VARCHAR(20) -- Puede ser 'activo' o 'inactivo'
  );

  -- Crear tabla productos
  CREATE TABLE productos (
      id_producto INT PRIMARY KEY AUTO_INCREMENT,
      nombre_producto VARCHAR(100),
      precio DECIMAL(10, 2)
  );

  -- Crear tabla ordenes
  CREATE TABLE ordenes (
      id_orden INT PRIMARY KEY AUTO_INCREMENT,
      id_cliente INT,
      descripcion_orden VARCHAR(200),
      FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente)
  );

  -- Insertar datos en clientes
  INSERT INTO clientes (nombre_cliente, correo_cliente, estado) VALUES
  ('Juan Pérez', 'juan@gmail.com', 'activo'),
  ('Ana López', 'ana@gmail.com', 'inactivo'),
  ('Luis García', 'luis@gmail.com', 'activo');

  -- Insertar datos en productos
  INSERT INTO productos (nombre_producto, precio) VALUES
  ('Laptop', 1500.00),
  ('Monitor', 300.00),
  ('Teclado', 50.00);

  -- Insertar datos en ordenes
  INSERT INTO ordenes (id_cliente, descripcion_orden) VALUES
  (1, 'Compra de Laptop'),
  (3, 'Compra de Monitor');

-- Sintaxis de las vitas
/*CREATE VIEW nombre_vista AS
SELECT columnas
FROM tabla
WHERE condiciones;*/

CREATE VIEW vista_clientes_activos AS
SELECT nombre_cliente, correo_cliente
FROM clientes
WHERE estado = "activo";

-- Consultarlo
SELECT * FROM vista_clientes_activos;

-- Eliminar la tabla de la vista
DROP VIEW vista_clientes_activos;

--
CREATE VIEW vista_productos_precios AS
SELECT nombre_producto, precio, precio * 0.9 AS precio_descuento
FROM productos;

SELECT * FROM vista_productos_precios;

DESC vista_productos_precios;

--  Motrar que coinciden los datos que se piden de las dos tablas
CREATE VIEW vista_clientes_ordenes AS
SELECT c.nombre_cliente, o.id_orden, o.descripcion_orden
FROM clientes c
JOIN ordenes o ON c.id_cliente = o.id_cliente;

SELECT * FROM vista_clientes_ordenes;
SELECT nombre_cliente, descripcion_orden FROM vista_clientes_ordenes;

DESC vista_clientes_ordenes;

CREATE VIEW vista_clientes_ordenes_activas AS
SELECT c.nombre_cliente, o.id_orden, o.descripcion_orden
FROM clientes c
JOIN ordenes o ON c.id_cliente = o.id_cliente
WHERE estado = "activo";

