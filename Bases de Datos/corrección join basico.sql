create database pracicajoin2;
use pracicajoin2;

CREATE TABLE clientes (
    id_cliente INT PRIMARY KEY AUTO_INCREMENT,
    nombre_cliente VARCHAR(100),
    direccion VARCHAR(200),
    telefono VARCHAR(15),
    email VARCHAR(100)
);

CREATE TABLE envios (
    id_envio INT PRIMARY KEY AUTO_INCREMENT,
    id_cliente INT,
    fecha_envio DATE,
    estado ENUM('Pendiente', 'En tránsito', 'Entregado', 'Cancelado'),
    id_zona INT,
    FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente),
    FOREIGN KEY (id_zona) REFERENCES zonas(id_zona)
);

CREATE TABLE mensajeros (
    id_mensajero INT PRIMARY KEY AUTO_INCREMENT,
    nombre_mensajero VARCHAR(100),
    telefono VARCHAR(15),
    email VARCHAR(100)
);

CREATE TABLE asignaciones (
    id_asignacion INT PRIMARY KEY AUTO_INCREMENT,
    id_envio INT,
    id_mensajero INT,
    FOREIGN KEY (id_envio) REFERENCES envios(id_envio),
    FOREIGN KEY (id_mensajero) REFERENCES mensajeros(id_mensajero)
);

CREATE TABLE zonas (
    id_zona INT PRIMARY KEY AUTO_INCREMENT,
    nombre_zona VARCHAR(100)
);

INSERT INTO clientes (nombre_cliente, direccion, telefono, email) VALUES
('Juan Pérez', 'Calle Mayor 10, Valencia', '654321987', 'juan.perez@email.com'),
('Ana López', 'Avenida del Cid 34, Valencia', '612345678', 'ana.lopez@email.com'),
('Luis García', 'Calle San Vicente 12, Torrent', '678912345', 'luis.garcia@email.com'),
('María Martínez', 'Calle del Mar 45, Sagunto', '623987654', 'maria.martinez@email.com'),
('Carlos Ruiz', 'Calle Aragón 20, Valencia', '601234567', 'carlos.ruiz@email.com');

INSERT INTO zonas (nombre_zona) VALUES
('Valencia Centro'),
('Torrent'),
('Paterna'),
('Sagunto'),
('Alboraya');

INSERT INTO envios (id_cliente, fecha_envio, estado, id_zona) VALUES
(1, '2024-11-01', 'Pendiente', 1),
(2, '2024-11-02', 'En tránsito', 2),
(3, '2024-11-03', 'Entregado', 3),
(4, '2024-11-04', 'Cancelado', 4),
(5, '2024-11-05', 'Pendiente', 1),
(2, '2024-11-06', 'Entregado', 5),
(3, '2024-11-07', 'Pendiente', 4);

INSERT INTO mensajeros (nombre_mensajero, telefono, email) VALUES
('Carlos Ruiz', '622334455', 'carlos.ruiz@email.com'),
('María Fernández', '633445566', 'maria.fernandez@email.com'),
('Luis Gómez', '644556677', 'luis.gomez@email.com'),
('Sofía Martínez', '655667788', 'sofia.martinez@email.com');

INSERT INTO asignaciones (id_envio, id_mensajero) VALUES
(1, 1),
(2, 2),
(3, 3),
(4, 4),
(5, 1),
(6, 2),
(7, 3);

SELECT c.nombre_cliente AS NombreCliente,
c.direccion AS Direccion,
e.estado AS EstadoEnvio
FROM envios e
INNER JOIN clientes c
ON e.id_cliente = c.id_cliente;

-- ejemplo clase
SELECT c.nombre_cliente AS NombreCliente,
c.direccion AS Direccion,
e.estado AS EstadoEnvio
FROM clientes c
INNER JOIN envios e
ON c.id_cliente = e.id_cliente;

SELECT m.nombre_mensajero AS NombreMensajero,
c.nombre_cliente AS NombreCliente,
e.estado AS EstadoEnvio
FROM asignaciones a
INNER JOIN envios e ON a.id_envio = e.id_envio
INNER JOIN clientes c ON e.id_envio = c.id_cliente
INNER JOIN mensajeros m on a.id_mensajero = m.id_mensajero;

-- ejemplo clase 
SELECT m.nombre_mensajero AS NombreMensajero,
c.nombre_cliente AS NombreCliente,
e.estado AS EstadoEnvio
FROM asignaciones a
JOIN envios e ON a.id_envio = e.id_envio
JOIN clientes c ON e.id_envio = c.id_cliente
JOIN mensajeros m on a.id_mensajero = m.id_mensajero;

SELECT c.nombre_cliente AS NombreCliente
FROM envios e
INNER JOIN clientes c ON e.id_cliente = c.id_cliente
INNER JOIN zonas z ON e.id_zona = z.id_zona
WHERE z.nombre_zona = "Torrent";

-- clase -> faltaba añadir el estadoy zona
SELECT c.nombre_cliente AS NombreCliente, e.estado AS NombreEstado, z.nombre_zona AS NombreZona
FROM clientes c
INNER JOIN envios e ON c.id_cliente = e.id_cliente
INNER JOIN zonas z ON e.id_zona = z.id_zona
WHERE z.nombre_zona = "Torrent" OR z.nombre_zona = "Paterna";
-- ejemplo añadiendo Paterna

SELECT m.nombre_mensajero AS NombreMensajero,
e.estado AS EstadoEnvio,
e.fecha_envio AS FehcaEnvio
FROM asignaciones a
INNER JOIN envios e ON a.id_envio = e.id_envio
INNER JOIN mensajeros m ON a.id_mensajero = m.id_mensajero;

-- CLASE 
SELECT m.nombre_mensajero AS NombreMensajero,
e.estado AS EstadoEnvio,
e.fecha_envio AS FehcaEnvio
FROM asignaciones a
INNER JOIN envios e ON a.id_envio = e.id_envio
INNER JOIN mensajeros m ON a.id_mensajero = m.id_mensajero
INNER JOIN zonas z ON e.id_zona = z.id_zona;
-- zonas?

SELECT c.nombre_cliente AS NombreCliente
FROM envios e
INNER JOIN clientes c ON e.id_cliente = c.id_cliente
INNER JOIN zonas z ON e.id_zona = z.id_zona
WHERE z.nombre_zona = "Valencia Centro"; 

-- clase
SELECT c.nombre_cliente AS NombreCliente
FROM envios e
INNER JOIN clientes c ON e.id_cliente = c.id_cliente
INNER JOIN zonas z ON e.id_zona = z.id_zona
WHERE z.nombre_zona = "Valencia Centro"; 

SELECT m.nombre_mensajero AS NombreMensajero,
COUNT(e.id_envio) AS TotalEnvios
FROM asignaciones a
INNER JOIN envios e ON a.id_envio = e.id_envio
INNER JOIN mensajeros m ON a.id_mensajero = m.id_mensajero
GROUP BY m.nombre_mensajero;

-- clase
SELECT m.nombre_mensajero AS NombreMensajero,
COUNT(*) AS TotalEnvios
FROM asignaciones a
INNER JOIN mensajeros m ON a.id_mensajero = m.id_mensajero
GROUP BY m.nombre_mensajero;

-- delimiter
DELIMITER //
CREATE PROCEDURE contar_envios_por_mensajero()
BEGIN
SELECT m.nombre_mensajero, COUNT(*) AS num_envios
FROM asignaciones a
INNER JOIN mansajero m ON a.id_mensajero = m.id_mensajero
GROUP BY m.nombre_mensajero;
END //
DELIMITER ;

DROP PROCEDURE contar_envios_por_mensajero;

CALL contar_envios_por_mensajero();
