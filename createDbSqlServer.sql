CREATE DATABASE AutocareDB;
USE AutocareDB;

CREATE TABLE Client(
    DNI VARCHAR(10) PRIMARY KEY,
    firstName VARCHAR(100) NOT NULL,
    lastName VARCHAR(100) NOT NULL,
    telephone VARCHAR(15) NOT NULL,
    email VARCHAR(100) NOT NULL,
    isCompany BOOLEAN NOT NULL
);

CREATE TABLE Service(
    serviceId INT AUTO_INCREMENT PRIMARY KEY,
    serviceName VARCHAR(100) NOT NULL,
    description VARCHAR(255),
    basePrice DECIMAL(10, 2) NOT NULL CHECK (basePrice >= 0),
    estimatedDurationMin INT NOT NULL,
    requiresParts BOOLEAN NOT NULL
);

CREATE TABLE Mechanic(
    mechanicId INT AUTO_INCREMENT PRIMARY KEY,
    firstName VARCHAR(100) NOT NULL,
    lastName VARCHAR(100) NOT NULL,
    specialty VARCHAR(100) NOT NULL,
    salary DECIMAL (10,2) NOT NULL CHECK (salary >=0),
    hiringDate DATETIME NOT NULL
);

CREATE TABLE Vehicle(
   licensePlate VARCHAR(8) PRIMARY KEY,
   vehicleType VARCHAR(20) NOT NULL,
   brandModel VARCHAR(50) NOT NULL,
   manufacturingDate DATETIME,
   kilometers INT NOT NULL,
   isElectric BOOLEAN NOT NULL,
   clientId VARCHAR(10) NOT NULL,
   FOREIGN KEY (clientId) REFERENCES Client(DNI) ON DELETE CASCADE
);

CREATE TABLE Appointment(
    appointmentId INT AUTO_INCREMENT PRIMARY KEY,
    issueDescription VARCHAR(100) NOT NULL,
    entryDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    isFinished BOOLEAN NOT NULL,
    hourSpent INT,
    price DECIMAL(10,2) NOT NULL CHECK (price >= 0),
    vehicleId VARCHAR(8) NOT NULL,
    mechanicId INT NOT NULL,
    serviceId INT NOT NULL,
    FOREIGN KEY (vehicleId) REFERENCES Vehicle(licensePlate) ON DELETE CASCADE,
    FOREIGN KEY (mechanicId) REFERENCES Mechanic(mechanicId) ON DELETE CASCADE,
    FOREIGN KEY (serviceId) REFERENCES Service(serviceId) ON DELETE CASCADE
);

INSERT INTO Client (DNI, firstName, lastName, telephone, email, isCompany)
VALUES 
('12345678A', 'Laura', 'Garcia', '600111222', 'laura.garcia@email.com', 0),
('B99887766', 'Transportes', 'Veloces S.L.', '976888999', 'contacto@veloces.com', 1),
('87654321Z', 'Pedro', 'Martinez', '655444333', 'pedro.m@email.com', 0);

INSERT INTO Mechanic (firstName, lastName, specialty, salary, hiringDate)
VALUES 
('Carlos', 'Sainz', 'Motor', 2500.00, '2020-01-15'),
('Ana', 'Carrasco', 'Electronica', 1950.50, '2021-03-10'),
('Fernando', 'Alonso', 'Chapa y Pintura', 2200.00, '2019-11-05');

INSERT INTO Service (serviceName, description, basePrice, estimatedDurationMin, requiresParts)
VALUES 
('Cambio de Aceite', 'Sustitucion de aceite y filtro', 45.50, 45, 1),
('Revision General', 'Inspeccion de seguridad', 30.00, 60, 0),
('Alineacion', 'Alineacion laser de ejes', 55.00, 90, 0),
('Frenos', 'Cambio de pastillas delanteras', 120.00, 120, 1);

INSERT INTO Vehicle (licensePlate, vehicleType, brandModel, manufacturingDate, kilometers, isElectric, clientId)
VALUES 
('1234-BBC', 'Car', 'Toyota Corolla', '2018-05-20', 85000, 0, '12345678A'),  
('9876-HZY', 'Moto', 'Yamaha MT-07', '2022-01-15', 5000, 0, '12345678A'),    
('5555-VAN', 'Van', 'Ford Transit', '2019-08-30', 150000, 0, 'B99887766'),   
('0000-ELC', 'Car', 'Tesla Model 3', '2023-01-01', 12000, 1, '87654321Z');

INSERT INTO Appointment (issueDescription, entryDate, isFinished, hourSpent, price, vehicleId, mechanicId, serviceId)
VALUES 
('Mantenimiento anual', '2024-10-01 09:00:00', 1, 1, 45.50, '1234-BBC', 1, 1),
('Revision pre-ITV', '2024-10-02 10:30:00', 1, 2, 60.00, '5555-VAN', 3, 2),
('Fallo en pantalla', NOW(), 0, 0, 0.00, '0000-ELC', 2, 2);

SELECT * FROM Client;
SELECT * FROM Mechanic;
SELECT * FROM Service;
SELECT * FROM Vehicle;
SELECT * FROM Appointment;