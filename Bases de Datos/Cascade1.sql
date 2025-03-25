create database clase;
use clase;

drop database clase;

 CREATE TABLE clientes (
      id_cliente INT PRIMARY KEY AUTO_INCREMENT,
      nombre_cliente VARCHAR(100)
  );

  CREATE TABLE pedidos (
      id_pedido INT PRIMARY KEY AUTO_INCREMENT,
      id_cliente INT, 
      descripcion VARCHAR(200),
      FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente)
  );

INSERT INTO clientes (nombre_cliente) VALUES ('Juan Pérez'), ('Ana López');
INSERT INTO pedidos (id_cliente, descripcion) VALUES
  (1, 'Pedido de Laptop'),
  (1, 'Pedido de Monitor'),
  (2, 'Pedido de Teclado');

SET SQL_SAFE_UPDATES = 0;

SET SQL_SAFE_UPDATES = 1;

UPDATE clientes SET id_cliente = 10 WHERE id_cliente = 1;

SELECT * FROM pedidos;
SELECT * FROM clientes;

DELETE FROM clientes WHERE id_cliente = 2;

ALTER TABLE pedidos DROP FOREIGN KEY fk_pedidos_clientes;

SHOW CREATE TABLE pedidos;

ALTER TABLE pedidos 
  ADD CONSTRAINT fk_pedidos_clientes 
  FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente)
  ON DELETE CASCADE
  ON UPDATE CASCADE;