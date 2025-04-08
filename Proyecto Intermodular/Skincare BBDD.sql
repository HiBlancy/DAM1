CREATE DATABASE IF NOT EXISTS Skincare;
USE Skincare;

-- Deshabilitar restricciones temporariamente para limpieza
SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS Tamaño;
DROP TABLE IF EXISTS Componentes;
DROP TABLE IF EXISTS Productos;
DROP TABLE IF EXISTS Marcas;
SET FOREIGN_KEY_CHECKS = 1;

-- Tabla Marcas con mejoras
CREATE TABLE Marcas (
    idMarcas INT PRIMARY KEY AUTO_INCREMENT,
    Nombre_Marca VARCHAR(155) NOT NULL,
    FechaFundacion YEAR,
    Pais VARCHAR(45),
    FechaCreacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FechaActualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_nombre (Nombre_Marca)
);

-- Tabla Productos con eliminación en cascada
CREATE TABLE Productos (
    idProductos INT PRIMARY KEY AUTO_INCREMENT,
    Nombre VARCHAR(45) NOT NULL,
    Tipo VARCHAR(45) NOT NULL,
    Lugar VARCHAR(45) NOT NULL,
    Tipo_piel VARCHAR(100),
    Rutina VARCHAR(45),
    ComponentePrincipal VARCHAR(100),
    Marcas_idMarcas INT NOT NULL,
    FechaCreacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FechaActualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (Marcas_idMarcas) 
        REFERENCES Marcas(idMarcas)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    INDEX idx_nombre (Nombre),
    INDEX idx_marca (Marcas_idMarcas)
);

-- Tabla Componentes optimizada
CREATE TABLE Componentes (
    idComponente INT AUTO_INCREMENT PRIMARY KEY,
    Productos_idProductos INT NOT NULL,
    Descripcion VARCHAR(500),
    Componentes TEXT,
    Beneficios TEXT,
    Precauciones TEXT,
    FechaCreacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (Productos_idProductos)
        REFERENCES Productos(idProductos)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

-- Tabla Tamaño mejorada
CREATE TABLE Tamaño (
    idTamaño INT AUTO_INCREMENT PRIMARY KEY,
    Capacidad INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Productos_idProductos INT NOT NULL,
    Moneda VARCHAR(3) DEFAULT 'EUR',
    FechaCreacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE KEY uk_producto_capacidad (Productos_idProductos, Capacidad),
    FOREIGN KEY (Productos_idProductos)
        REFERENCES Productos(idProductos)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

SELECT * FROM Marcas;
SELECT * FROM Productos;
SELECT * FROM Componentes;
SELECT * FROM Tamaño;

INSERT INTO Marcas (Nombre_Marca, FechaFundacion, Pais) 
VALUES 
("Respire", 2018, "Francia"),
("La Roche-Posay", 1975, "Francia"), 
("CLINIQUE", 1968, "Estados Unidos"),
("Revox", 2017, "Polonia"), 
("Ziaja", 1989, "Polonia"),  
("The Body Shop", 1976, "Reino Unido"), 
("Kueshi", 2018, "Polonia"),
("Nacomi", 2013, "Polonia"),
("Vitesse", 2018, "Polonia"),
("Evoluderm", 2018, "Polonia");

INSERT INTO Productos (Nombre, Tipo, Lugar, Tipo_piel, Rutina, ComponentePrincipal, Marcas_idMarcas)
VALUES 
("Jabón Limpiador Facial Sólido", "Jabón de barra", "Cara", "Todo tipo de pieles", "Día y Noche", "Aceite de avellana", 0001),
("Crema de ojos", "Crema", "Ojos", "Todo tipo de pieles", "Noches", "Extracto de aciano", 0004),  -- Ziaja
("Peeling líquido", "Peeling líquido", "Cara", "Pieles apagadas", "Día", "Vitamina C", 0005),  -- The Body Shop
("Agua Micelar", "Agua Micelar", "Cara", "Pieles grasa o con tendencia al acné", "Día y Noche",  "Agua Termal La Roche-Posay", 0002),  -- La Roche-Posay
("Crema facial", "Crema", "Cara", "Mixta", "Día o noche", "Ácido salicílico, LHA y niacinamida", 0002),  -- La Roche-Posay
("Sérum facial", "Sérum", "Cara", "Mixta y grasa", "Noches", "Ácido glicólico + Ácido Salicílico + LHA con Niacinamida", 0002),  -- La Roche-Posay
("Corrector de imperfecciones", "Corrector", "Cara", "Mixta y grasa", "Cuando sea necesario", "Piroctona y glicacil", 0002),  -- La Roche-Posay
("Desmaquillante de ojos", "Desmaquillante", "Ojos", "Piel y ojos sensibles y maquillaje resistente al agua", "Día, tarde o noche", "Agua Termal La Roche-Posay", 0002),  -- La Roche-Posay
("Sérum contorno de ojos", "Sérum", "Contorno de ojos", "Piel opaca", "Día", "Cafeína", 0003),  -- Revox
("Tónico facial", "Tónico", "Cara", "Pieles sensibles", "Día y Noche", "Caléndula", 0007),  -- Kueshi
("Sérum facial", "Sérum", "Cara", "Pieles con tendencia al acné, grasa", "Día y Noche", "Niacinamida", 0008),  -- Nacomi
("Sérum facial", "Sérum", "Cara", "Piel Madura", "Día y Noche", "Vitamina C", 0008),  -- Nacomi
("Crema de noche", "Crema", "Cara", "Piel con manchas", "Noche", "Vitamina C y B3", 0004),  -- Ziaja
("Gel contorno de ojos", "Gel", "Ojos", "Todo tipo de pieles", "Noches", "Salvia", 0004),  -- Ziaja
("Crema facial", "Crema", "Cara", "Piel mixta y normal", "Día y Noche", "Ácido Hialurónico", 0009),  -- Vitesse
("Sérum facial", "Sérum", "Cara", "Piel Seca y apagada", "Día y Noche", "Vitamina C", 0010);  -- Evoluderm


INSERT INTO Componentes () VALUES();
-- hay muchos componentes y hace falta buscar info para conocerlos todos e insertarlos
INSERT INTO Tamaño () VALUES ();
-- cada producto puede tener diferentes tamaños, habrá que investigar cuales existen


-- INSERT INTO Marcas (Nombre_Marca, FechaFundacion, Pais) VALUES ();
-- INSERT INTO Productos (Nombre, Tipo, Lugar, Rutina, ComponentePrincipal, Marcas_idMarcas) VALUES ();
-- INSERT INTO Componentes VALUES();
-- INSERT INTO Tamaño VALUES ();

SELECT m.Nombre_Marca, m.FechaFundacion, m.Pais,
	p.idProductos, p.Nombre, p.Tipo, p.Lugar, p.Tipo_piel, 
    p.Rutina, p.ComponentePrincipal
FROM Productos p
JOIN Marcas m ON p.Marcas_idMarcas = m.idMarcas;

-- CONSULTAS
-- Procedimiento para eliminar marca y sus productos
DELIMITER //
CREATE PROCEDURE EliminarMarcaConProductos(IN p_idMarca INT)
BEGIN
    DECLARE v_productos_afectados INT;
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;
    
    START TRANSACTION;
    
    -- Contar productos asociados a la marca
    SELECT COUNT(*) INTO v_productos_afectados 
    FROM Productos 
    WHERE Marcas_idMarcas = p_idMarca;
    
    -- Eliminar la marca (los productos se eliminarán en cascada)
    DELETE FROM Marcas WHERE idMarcas = p_idMarca;
    
    COMMIT;
    
    -- Devolver el número de productos eliminados
    SELECT v_productos_afectados AS productos_eliminados;
END //
DELIMITER ;

-- Procedimiento para eliminar solo un producto
DELIMITER //
CREATE PROCEDURE EliminarProducto(IN p_idProducto INT)
BEGIN
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        SELECT CONCAT('Error al eliminar el producto ', p_idProducto) AS Resultado;
    END;
    
    START TRANSACTION;
    
    DELETE FROM Productos WHERE idProductos = p_idProducto;
    
    COMMIT;
    SELECT CONCAT('Producto ', p_idProducto, ' eliminado correctamente') AS Resultado;
END //
DELIMITER ;





-- obtener todas las marcas
SELECT * FROM Marcas;

-- Listar todos los productos y la marca a la que pertenecen
SELECT p.idProductos, p.Nombre, p.Tipo, p.Lugar, p.Tipo_piel, p.Rutina, p.ComponentePrincipal, m.Nombre_Marca 
FROM Productos p
JOIN Marcas m ON p.Marcas_idMarcas = m.idMarcas;

-- Buscar productos por tipo de piel
SELECT Nombre, Tipo, Lugar, Rutina, ComponentePrincipal 
FROM Productos 
WHERE Tipo_piel LIKE '%grasa%';

-- Contar cuántos productos tiene cada marca
SELECT m.Nombre_Marca, COUNT(p.idProductos) AS Cantidad_Productos
FROM Marcas m
LEFT JOIN Productos p ON m.idMarcas = p.Marcas_idMarcas
GROUP BY m.Nombre_Marca
ORDER BY Cantidad_Productos DESC;

-- Buscar productos con un ingrediente específico (Ej: Niacinamida)
SELECT * FROM Productos WHERE ComponentePrincipal LIKE '%Niacinamida%';


-- Mostrar los productos y sus respectivos tamaños y precios
SELECT p.Nombre, t.Capacidad, t.Precio 
FROM Tamaño t
JOIN Productos p ON t.Productos_idProductos = p.idProductos;

-- Mostrar los productos junto con sus beneficios y precauciones
SELECT p.Nombre, c.Componentes, c.Beneficios, c.Precauciones 
FROM Componentes c
JOIN Productos p ON c.Productos_idProductos = p.idProductos;

-- Obtener los productos más caros por capacidad
SELECT p.Nombre, t.Capacidad, MAX(t.Precio) AS Precio_Maximo
FROM Tamaño t
JOIN Productos p ON t.Productos_idProductos = p.idProductos
GROUP BY p.Nombre, t.Capacidad
ORDER BY Precio_Maximo DESC;

-- Contar cuántos productos hay por tipo de rutina
SELECT Rutina, COUNT(*) AS Cantidad 
FROM Productos 
GROUP BY Rutina
ORDER BY Cantidad DESC;

-- Mostrar los productos ordenados por marca y tipo de producto
SELECT m.Nombre_Marca, p.Tipo, p.Nombre 
FROM Productos p
JOIN Marcas m ON p.Marcas_idMarcas = m.idMarcas
ORDER BY m.Nombre_Marca, p.Tipo;

