/*
	 Opdracht:		Shoarma applicatie in Entity Framework
	 Auteur:		Leon Klerkx
	 Aanmaakdatum:	29-7-2022 11:35
	 Bestandsnaam:	CreatescriptShoarma.sql
*/

USE master;

-- Database aanmaken
DROP DATABASE IF EXISTS ShoarmaDatabase;

CREATE DATABASE ShoarmaDatabase;
GO

-- Database gebruiken
USE ShoarmaDatabase;

-- Tabellen aanmaken
-- Laag 1
CREATE TABLE Klant
(
	Klantnummer			INT IDENTITY(1,1),
	Naam				VARCHAR(50) NOT NULL,
	Postcode			VARCHAR(7) NOT NULL,
	Woonplaats			VARCHAR(50) NOT NULL,
	Emailadres			VARCHAR(100) NOT NULL
);

CREATE TABLE Restaurant
(
	RestaurantId		INT IDENTITY(1,1),
	Naam				VARCHAR(35) NOT NULL,
	Adres				VARCHAR(50) NOT NULL,
	Openingstijd		VARCHAR(150) NOT NULL,
	Emailadres			VARCHAR(100) NOT NULL
);

CREATE TABLE Product
(
	Productnummer		INT IDENTITY(1,1),
	Naam				VARCHAR(50) NOT NULL,
	Prijs				DECIMAL(4,2) NOT NULL,
	Omschrijving		VARCHAR(50) NOT NULL,
	Voorraad			SMALLINT NOT NULL
);

-- Laag 2
CREATE TABLE Bestelling
(
	Bestellingsnummer	INT IDENTITY(1,1),
	Klantnummer			INT NOT NULL,
	Betaalstatus		CHAR(7) NOT NULL,
	IsBezorgd			BIT NOT NULL,
	BezorgPostcode		VARCHAR(7) NULL,
	BezorgHuisnummer	VARCHAR(5) NULL,
	BezorgWoonplaats	VARCHAR(50) NULL,
	IsAfgerond			BIT NOT NULL
);

CREATE TABLE RestaurantProduct
(
	RestaurantId		INT NOT NULL,
	Productnummer		INT NOT NULL
);

-- Laag 3
CREATE TABLE BestellingProduct
(
	Bestellingsnummer	INT NOT NULL,
	Productnummer		INT NOT NULL,
	Aantal				TINYINT NOT NULL
);

-- Primary keys toevoegen
-- Laag 1
ALTER TABLE Klant
ADD CONSTRAINT PK_Klant
PRIMARY KEY (Klantnummer);

ALTER TABLE Restaurant
ADD CONSTRAINT PK_Restaurant
PRIMARY KEY (RestaurantId);

ALTER TABLE Product
ADD CONSTRAINT PK_Product
PRIMARY KEY (Productnummer);

-- Laag 2
ALTER TABLE Bestelling
ADD CONSTRAINT PK_Bestelling
PRIMARY KEY (Bestellingsnummer);

ALTER TABLE RestaurantProduct
ADD CONSTRAINT PK_RestaurantProduct
PRIMARY KEY (RestaurantId, Productnummer);

-- Laag 3
ALTER TABLE BestellingProduct
ADD CONSTRAINT PK_BestellingProduct
PRIMARY KEY (Bestellingsnummer, Productnummer);

-- Relaties leggen
-- Laag 2
ALTER TABLE Bestelling
ADD CONSTRAINT FK_Bestelling_Klant
FOREIGN KEY (Klantnummer)
REFERENCES Klant (Klantnummer);

ALTER TABLE RestaurantProduct
ADD CONSTRAINT FK_RestaurantProduct_Restaurant
FOREIGN KEY (RestaurantId)
REFERENCES Restaurant (RestaurantId);

ALTER TABLE RestaurantProduct
ADD CONSTRAINT FK_RestaurantProduct_Product
FOREIGN KEY (Productnummer)
REFERENCES Product (Productnummer);

-- Laag 3
ALTER TABLE BestellingProduct
ADD CONSTRAINT FK_BestellingProduct_Bestelling
FOREIGN KEY (Bestellingsnummer)
REFERENCES Bestelling (Bestellingsnummer);

ALTER TABLE BestellingProduct
ADD CONSTRAINT FK_BestellingProduct_Product
FOREIGN KEY (Productnummer)
REFERENCES Product (Productnummer);

-- Alternatieve keys leggen
-- Laag 1
ALTER TABLE Klant
ADD CONSTRAINT AK_Emailadres
UNIQUE (Emailadres);

ALTER TABLE Restaurant
ADD CONSTRAINT AK_Restaurantnaam
UNIQUE (Naam);

ALTER TABLE Restaurant
ADD CONSTRAINT AK_Adres
UNIQUE (Adres);

ALTER TABLE Restaurant
ADD CONSTRAINT AK_Email
UNIQUE (Emailadres);

ALTER TABLE Product
ADD CONSTRAINT AK_Productnaam
UNIQUE (Naam);

ALTER TABLE Product
ADD CONSTRAINT AK_Omschrijving
UNIQUE (Omschrijving);

-- Check
ALTER TABLE Bestelling
ADD CONSTRAINT CHK_Betaalstatus
CHECK (Betaalstatus IN ('PIN', 'Contant'));

-- Gegevens invoeren
	-- Laag 1
	INSERT INTO Klant
	VALUES
	('Leon Klerkx', '5251 GB', 'Vlijmen', 'leonklerkx@gmail.com'),
	('Henk Cornelissen', '2350 ER', 'Tilburg', 'henk.cornelissen@kw1c.nl'),
	('Pietje puk', '5702 TH', 'Veghel', 'pietje.puk@kw1c.nl'),
	('Jan Janssen', '2105 KL', 'Waalwijk', 'jan.janssen@kw1c.nl'),
	('Ron spierings', '8291 QK', 'Den Bosch', 'ro.spierings@kw1c.nl'),
	('Kim van Es', '4750 UF', 'Eindhoven', 'kin.van.es@kw1c.nl'),
	('Klaas de Vries', '2405 HF', 'Vlijmen', 'klaasdevries@gmail.com'),
	('Sophie van Dijk', '2405 HF', 'Vlijmen', 'sohpievdijk@gmail.com'),
	('Emma Visser', '1063 YU', 'Haarsteeg', 'emmavisser@hotmail.com'),
	('Mila Bakker', '9260 KO', 'Vlijmen', 'milabakker@hotmail.com');

	INSERT INTO Restaurant
	VALUES
	('Leons friettent', 'noreply@leonsfriettent.nl', 'Mahlerlaan 8 Vlijmen', 'ma t/m vrij 8:30 - 17:00'),
	('covi pizza''s', 'noreply@pizzacovi.nl', 'Mahlerlaan 8 Vlijmen', 'Op afspraak'),
	('Het goudhaantje', 'noreply@hetgoudhaantje.nl', 'Akker 12 Vlijmen', 'ma t/m zo 10:00 - 21:00'),
	('Plaza', 'noreply@plazavlijmen.nl', 'Akker 19 Vlijmen', 'woe t/m zo 12:00 - 22:00'),
	('De kluis', 'noreply@dekluisvlijmen.nl', 'Plein 10 Vlijmen', 'ma t/m zo 12:00 - 20:00'),
	('Het zusje Vlijmen', 'noreply@hetzusjevlijmen.nl', 'Wolput 4 Vlijmen', 'woe t/m zo 16:00 - 22:00'),
	('Jatapasu', 'noreply@jatapasu.nl', 'Grote kerk 17 Vlijmen', 'di t/m zo 16:00 - 23:00'),
	('Het verbonth', 'noreply@hetverbonth.nl', 'Haarsteegsestraat 13 Haarsteeg', 'do t/m zo 15:00 - 20:00'),
	('Rips en Dips', 'noreply@ripsendips.nl', 'Mommersteeg 100 Haarsteeg', 'woe t/m zo 15:00 - 22:00'),
	('Het akkertje', 'noreply@hetakkertje.nl', 'Akkerstraat 15 Vlijmen', 'Momenteel gesloten');

	INSERT INTO Product
	VALUES
	('Friet klein zonder', 2.25, 'Friet klein zonder saus', 10),
	('Friet klein met', 2.50, 'Friet klein met saus', 10),
	('Friet normaal zonder', 2.75, 'Friet normaal zonder saus', 7),
	('Friet normaal met', 3, 'Friet normaal met saus', 12),
	('Focaccia pizza', 2.75, 'Knoflook, zout en olie', 25),
	('Groentepizza', 4, 'Paprika, ui, kaas, ham, pesto, tomatensaus', 15),
	('Ananaspizza', 3.50, 'Ananas, kaas, ham, tomatensaus', 10),
	('Pizza salami', 3, 'Salami, kaas, tomatensaus', 8),
	('Sushi', 3.50, 'Uitgebreide sushi', 5),
	('Sparerib normaal N', 15.50, 'Naturel', 3),
	('Sparerib normaal Z', 15.50, 'Zoet', 5),
	('Sparerib groot BBQ', 19.50, 'BBQ', 4),
	('Sparerib groot SC', 19.50, 'Sweet chilli', 5);

	-- Laag 2
	INSERT INTO Bestelling
	VALUES
	(1, 'PIN', 1, '5251 GB', 8, 'Vlijmen', 1),
	(2, 'Contant', 0, NULL, NULL, NULL, 1),
	(3, 'Contant', 0, NULL, NULL, NULL, 0),
	(4, 'PIN', 1, '2105 KL', 64, 'Waalwijk', 0),
	(5, 'PIN', 1, '8291 QK', 4, 'Den Bosch', 0),
	(6, 'PIN', 1, '4750 UF', 7, 'Eindhoven', 0),
	(7, 'Contant', 0, NULL, NULL, NULL, 1),
	(9, 'Contant', 0, NULL, NULL, NULL, 1);

	INSERT INTO RestaurantProduct
	VALUES
	(1, 1),
	(1, 2),
	(1, 3),
	(1, 4),
	(2, 5),
	(2, 6),
	(2, 7),
	(2, 8),
	(3, 1),
	(3, 2),
	(3, 3),
	(3, 4),
	(6, 9),
	(7, 9),
	(8, 1),
	(8, 2),
	(8, 3),
	(8, 4),
	(9, 10),
	(9, 11),
	(9, 12),
	(9, 13);

	-- Laag 3
	INSERT INTO BestellingProduct
	VALUES
	(1, 6, 2),
	(1, 7, 1),
	(2, 4, 1),
	(3, 10, 1),
	(3, 12, 1),
	(4, 5, 1),
	(4, 6, 1),
	(5, 9, 2),
	(6, 5, 1),
	(6, 8, 1),
	(7, 6, 1),
	(7, 5, 1),
	(8, 11, 1),
	(8, 13, 1);