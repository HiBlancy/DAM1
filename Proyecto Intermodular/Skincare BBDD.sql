CREATE DATABASE Skincare;

USE Skincare;

DROP DATABASE Skincare;

SET SQL_SAFE_UPDATES = 0;
SET SQL_SAFE_UPDATES = 1;

CREATE TABLE Marcas (
    idMarcas INT PRIMARY KEY AUTO_INCREMENT,
    Nombre_Marca VARCHAR(155) NOT NULL,
    FechaFundacion YEAR,
    Pais VARCHAR(45)
);

CREATE TABLE Productos (
    idProductos INT PRIMARY KEY AUTO_INCREMENT,
    Nombre VARCHAR(45) NOT NULL,
    Tipo VARCHAR(45) NOT NULL,
    Lugar VARCHAR(45) NOT NULL,
    Tipo_piel VARCHAR(100),
    Rutina VARCHAR(45),
    ComponentePrincipal VARCHAR(45),
    Marcas_idMarcas INT,
    FOREIGN KEY (Marcas_idMarcas) REFERENCES Marcas(idMarcas),
    UNIQUE (idProductos, Marcas_idMarcas) -- Índice único necesario
);

CREATE TABLE Componentes (
    Descripcion VARCHAR(500),
    Productos_idProductos INT NOT NULL,
    Componentes TEXT,
    Beneficios TEXT,
    Precauciones TEXT,
    PRIMARY KEY (Productos_idProductos),
    FOREIGN KEY (Productos_idProductos)
        REFERENCES Productos(idProductos)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

CREATE TABLE Tamaño (
    Capacidad INT NOT NULL,
    Precio DOUBLE(4,2) NOT NULL,
    Productos_idProductos INT NOT NULL,
    Productos_Marcas_idMarcas INT NOT NULL,
    PRIMARY KEY (Capacidad, Productos_idProductos, Productos_Marcas_idMarcas),
    FOREIGN KEY (Productos_idProductos, Productos_Marcas_idMarcas)
        REFERENCES Productos(idProductos, Marcas_idMarcas)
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

-- CONSULTAS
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

