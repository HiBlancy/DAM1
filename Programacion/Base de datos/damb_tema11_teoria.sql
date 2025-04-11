CREATE DATABASE damb_tema11_teoria;
USE damb_tema11_teoria;

CREATE TABLE alumnos (
	id INT AUTO_INCREMENT PRIMARY KEY,
	nombre VARCHAR(255),
	telefono VARCHAR(15),
	email VARCHAR(255)
);

INSERT INTO alumnos (nombre, telefono, email) VALUES
('Carlos Pérez', 5512345678, 'carlos.perez@example.com'),
('María López', 5523456789, 'maria.lopez@example.com'),
('José Hernández', 5534567890, 'jose.hernandez@example.com'),
('Laura García', 5545678901, 'laura.garcia@example.com'),
('Pedro Sánchez', 5556789012, 'pedro.sanchez@example.com'),
('Ana Torres', 5567890123, 'ana.torres@example.com'),
('Jorge Ramírez', 5578901234, 'jorge.ramirez@example.com'),
('Lucía Martínez', 5589012345, 'lucia.martinez@example.com'),
('Miguel Díaz', 5590123456, 'miguel.diaz@example.com'),
('Isabel Castillo', 5501234567, 'isabel.castillo@example.com'),
('Raúl Morales', 5511122233, 'raul.morales@example.com'),
('Patricia Gómez', 5522233344, 'patricia.gomez@example.com'),
('Andrés Vargas', 5533344455, 'andres.vargas@example.com'),
('Valeria Soto', 5544455566, 'valeria.soto@example.com'),
('Diego Navarro', 5555566677, 'diego.navarro@example.com'),
('Elena Rivas', 5566677788, 'elena.rivas@example.com'),
('Ricardo Peña', 5577788899, 'ricardo.pena@example.com'),
('Fernanda Aguilar', 5588899900, 'fernanda.aguilar@example.com'),
('Santiago Ruiz', 5599900112, 'santiago.ruiz@example.com'),
('Natalia Mendoza', 5500011223, 'natalia.mendoza@example.com');

select * from alumnos;

drop table alumnos;