CREATE DATABASE olimpiadasActividadClase;

USE olimpiadasActividadClase;

CREATE TABLE Competition (
  Competition_id INT PRIMARY KEY NOT NULL,
  name VARCHAR(128),
  start_date DATE,
  end_date DATE,
  year INT,
  location VARCHAR(128));

CREATE TABLE Discipline (
  Discipline_id INT PRIMARY KEY NOT NULL,
  name VARCHAR(128) NOT NULL,
  is_men BOOLEAN NOT NULL,
  distance INT NOT NULL);

CREATE TABLE Event (
  Event_id INT PRIMARY KEY NOT NULL,
  final_date DATE,
  wind DECIMAL(6,2),
  Competition_id INT,
  Discipline_id INT,
  FOREIGN KEY (Competition_id) REFERENCES Competition(Competition_id),
  FOREIGN KEY (Discipline_id) REFERENCES Discipline(Discipline_id));

CREATE TABLE Nationality (
  Nationality_id INT PRIMARY KEY NOT NULL,
  country_name VARCHAR(128),
  country_abbr VARCHAR(3));

CREATE TABLE Athlete (
  Athlete_id INT PRIMARY KEY NOT NULL,
  first_name VARCHAR(128),
  last_name VARCHAR(128),
  birth_date DATE,
  Nationality_id INT,
  FOREIGN KEY (Nationality_id) REFERENCES Nationality(Nationality_id));

CREATE TABLE Final_result (
  result TIME NOT NULL,
  place INT,
  is_dsq BOOLEAN,
  id_dns BOOLEAN,
  is_dnf BOOLEAN,
  Event_id INT,
  Athlete_id INT,
  FOREIGN KEY (Athlete_id) REFERENCES Athlete(Athlete_id),
  FOREIGN KEY (Event_id) REFERENCES Event(Event_id));

INSERT INTO Competition VALUES(7093747, "Rio de Janeiro Olympic Games", '2016-08-12', '2016-08-21', 2016, "Estadio Olimpico, Rio de Janeiro (BRA)");
INSERT INTO Competition VALUES(7093740, "London IAAF World Championships in Athletics", '2017-08-4', '2017-08-13', 2017, "Olympic Stadium, London (GBR)");
INSERT INTO Competition VALUES(7125365, "IAAF World Championships in Athletics", '2019-09-27', '2019-10-06', 2019, "Khalifa International Stadium, Doha (QAT)");

INSERT INTO Discipline VALUES(1, "Men's 100m", TRUE, 100);
INSERT INTO Discipline VALUES(2, "Men's 200m", TRUE, 200);
INSERT INTO Discipline VALUES(3, "Men's 400m", TRUE, 400);
INSERT INTO Discipline VALUES(4, "Men's 800m", TRUE, 800);
INSERT INTO Discipline VALUES(5, "Men's 1500m", TRUE, 1500);

INSERT INTO Event VALUES(1, '2016-08-14',  0.2, 7093747, 1);
INSERT INTO Event VALUES(2, '2016-08-18', -0.5, 7093747, 2);
INSERT INTO Event VALUES(3, '2016-08-14', 0, 7093747, 3);
INSERT INTO Event VALUES(4, '2016-08-15', 0, 7093747, 4);
INSERT INTO Event VALUES(5, '2016-08-20', 0, 7093747, 5);

INSERT INTO Athlete VALUES(14201847, "Usain", "Bolt", '1986-08-21', 1);
INSERT INTO Athlete VALUES(14238562, "Justin", "Gatlin", '1982-02-10', 2);
INSERT INTO Athlete VALUES(14535607, "Andre", "De Grasse", '1994-11-10', 3);
INSERT INTO Athlete VALUES(14201842, "Yohan", "Blake", '1989-12-26', 1);

INSERT INTO Nationality VALUES(1, "Jamaica", "JAM");
INSERT INTO Nationality VALUES(2, "United States", "USA");
INSERT INTO Nationality VALUES(3, "Canada", "CAN");
INSERT INTO Nationality VALUES(4, "South Africa", "RSA");
INSERT INTO Nationality VALUES(5, "Cote d'Ivoire", "CIV");

INSERT INTO Final_result VALUES('0:00:10', 1, FALSE, FALSE, FALSE, 1, 14201847);
INSERT INTO Final_result VALUES('0:00:10', 2, FALSE, FALSE, FALSE, 1, 14238562);
INSERT INTO Final_result VALUES('0:00:10', 3, FALSE, FALSE, FALSE, 1, 14535607);
INSERT INTO Final_result VALUES('0:00:10', 4, FALSE, FALSE, FALSE, 1, 14201842);

-- Actividades
-- Ejercicio 1
SELECT final_date, wind FROM Event;

-- Ejercicio 2
SELECT final_date FROM Event WHERE wind > 0.5;

-- Ejercicio 3 (Todo es 100metros y men)
SELECT * FROM Discipline WHERE name LIKE '%Maraton%';

-- Ejercicio 4
SELECT * FROM Final_result WHERE place IS NULL;

-- Ejercicio 5
SELECT * FROM Final_result WHERE id_dns IS TRUE;

-- Ejercicio 6
SELECT name FROM Discipline WHERE is_men IS TRUE AND distance < 500;

-- Ejercicio 7
SELECT country_name, country_abbr FROM Nationality ORDER BY country_name ASC;

-- Ejercicio 8
SELECT first_name, last_name FROM Athlete ORDER BY first_name DESC, last_name DESC;

-- Ejercicio 9
SELECT result FROM Final_result WHERE result >= INTERVAL '3 hours' ORDER BY result DESC;

-- Ejercicio 10
SELECT a.last_name, a.first_name, fin.place FROM Athlete a JOIN Final_result fin ON a.Athlete_id = fin.Athlete_id WHERE fin.place <= 3;

-- Ejercicio 11
SELECT c.name AS competition_name, c.year, d.name AS discipline_name FROM Competition c JOIN Event e ON c.Competition_id = e.Competition_id JOIN Discipline d ON e.Discipline_id = d.Discipline_id WHERE d.name LIKE '%Maratón%';

-- Ejercicio 12
SELECT d.name AS discipline_name, e.final_date, e.location, fr.result FROM Discipline d LEFT JOIN Event e ON d.Discipline_id = e.Discipline_id LEFT JOIN Final_result fr ON e.Event_id = fr.Event_id AND fr.Athlete_id = 14189197 WHERE d.is_men IS TRUE;

-- Ejercicio 13
SELECT c.name AS competition_name, COUNT(*) AS events_held FROM Competition c JOIN Event e ON c.Competition_id = e.Competition_id GROUP BY c.name;