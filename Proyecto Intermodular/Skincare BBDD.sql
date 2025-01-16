CREATE DATABASE Skincare;

USE Skincare;

DROP DATABASE Skincare;

SET SQL_SAFE_UPDATES = 0;
SET SQL_SAFE_UPDATES = 1;

CREATE TABLE Marcas (
    idMarcas INT PRIMARY KEY AUTO_INCREMENT,
    Nombre_Marca VARCHAR(45) NOT NULL,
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
    Descripcion VARCHAR(128),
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
VALUES ("Respire", 2018, "Francia");

INSERT INTO Productos (Nombre, Tipo, Lugar, Rutina, ComponentePrincipal, Marcas_idMarcas)
VALUES ("Jabón Limpiador Facial Sólido", "Jabón de barra", "Cara", "Día y Noche", "Aceite de avellana", 0001);

INSERT INTO Componentes () VALUES();
INSERT INTO Tamaño () VALUES ();


-- INSERT INTO Marcas (Nombre_Marca, FechaFundacion, Pais) VALUES ();
-- INSERT INTO Productos (Nombre, Tipo, Lugar, Rutina, ComponentePrincipal, Marcas_idMarcas) VALUES ();
-- INSERT INTO Componentes VALUES();
-- INSERT INTO Tamaño VALUES ();