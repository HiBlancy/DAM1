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
("Nacomi", 2013, "Polonia")
("Vitesse", 2018, "Polonia"),
("Evoluderm", 2018, "Polonia");

INSERT INTO Productos (Nombre, Tipo, Lugar, Rutina, ComponentePrincipal, Marcas_idMarcas)
VALUES ("Jabón Limpiador Facial Sólido", "Jabón de barra", "Cara", "Día y Noche", "Aceite de avellana", 0001);

INSERT INTO Productos (Nombre, Tipo, Lugar, Tipo_piel, Capacidad, Rutina, Precio, ComponentePrincipal, Marcas_idMarcas)
VALUES 
("Jabón Limpiador Facial Sólido", "Jabón de barra", "Cara", "Todo tipo de pieles", "50g", "Día y Noche", 8.90, "Aceite de avellana", 0001),
("Crema de ojos", "Crema", "Ojos", "Todo tipo de pieles", "15ml", "Noches", 1.75, "Extracto de aciano", 0004),  -- Ziaja
("Peeling líquido", "Peeling líquido", "Cara", "Pieles apagadas", "100ml", "Día", 20.00, "Vitamina C", 0005),  -- The Body Shop
("Agua Micelar", "Agua Micelar", "Cara", "Pieles grasa o con tendencia al acné", "400ml", "Día y Noche", 12.63, "Agua Termal La Roche-Posay", 0002),  -- La Roche-Posay
("Crema facial", "Crema", "Cara", "Mixta", "40ml", "Día o noche", 15.99, "Ácido salicílico, LHA y niacinamida", 0002),  -- La Roche-Posay
("Sérum facial", "Sérum", "Cara", "Mixta y grasa", "30ml", "Noches", 27.95, "Ácido glicólico + Ácido Salicílico + LHA con Niacinamida", 0002),  -- La Roche-Posay
("Corrector de imperfecciones", "Corrector", "Cara", "Mixta y grasa", "15ml", "Cuando sea necesario", 9.99, "Piroctona y glicacil", 0002),  -- La Roche-Posay
("Desmaquillante de ojos", "Desmaquillante", "Ojos", "Piel y ojos sensibles y maquillaje resistente al agua", "125ml", "Día, tarde o noche", 14.90, "Agua Termal La Roche-Posay", 0002),  -- La Roche-Posay
("Sérum contorno de ojos", "Sérum", "Contorno de ojos", "Piel opaca", "30ml", "Día", 6.49, "Cafeína", 0003),  -- Revox
("Tónico facial", "Tónico", "Cara", "Pieles sensibles", "1000ml", "Día y Noche", 4.50, "Caléndula", 0007),  -- Kueshi
("Sérum facial", "Sérum", "Cara", "Pieles con tendencia al acné, grasa", "30ml", "Día y Noche", 3.59, "Niacinamida", 0008),  -- Nacomi
("Sérum facial", "Sérum", "Cara", "Piel Madura", "30ml", "Día y Noche", 4.59, "Vitamina C", 0008),  -- Nacomi
("Crema de noche", "Crema", "Cara", "Piel con manchas", "50ml", "Noche", 4.99, "Vitamina C y B3", 0004),  -- Ziaja
("Gel contorno de ojos", "Gel", "Ojos", "Todo tipo de pieles", "15ml", "Noches", 2.49, "Salvia", 0004),  -- Ziaja
("Crema facial", "Crema", "Cara", "Piel mixta y normal", "50ml", "Día y Noche", 2.00, "Ácido Hialurónico", 0009),  -- Vitesse
("Sérum facial", "Sérum", "Cara", "Piel Seca y apagada", "30ml", "Día y Noche", 5.95, "Vitamina C", 0010);  -- Evoluderm


INSERT INTO Componentes () VALUES();
INSERT INTO Tamaño () VALUES ();


-- INSERT INTO Marcas (Nombre_Marca, FechaFundacion, Pais) VALUES ();
-- INSERT INTO Productos (Nombre, Tipo, Lugar, Rutina, ComponentePrincipal, Marcas_idMarcas) VALUES ();
-- INSERT INTO Componentes VALUES();
-- INSERT INTO Tamaño VALUES ();