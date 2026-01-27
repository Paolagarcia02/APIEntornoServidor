DROP DATABASE IF EXISTS AutocareDB; 
CREATE DATABASE AutocareDB;         
USE AutocareDB;

CREATE TABLE Client(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    DNI VARCHAR(10) NOT NULL,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Telephone VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    IsCompany BOOLEAN NOT NULL
);

CREATE TABLE Service(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ServiceName VARCHAR(100) NOT NULL,
    Description VARCHAR(255),
    BasePrice DECIMAL(10, 2) NOT NULL CHECK (BasePrice >= 0),
    EstimatedDurationMin INT NOT NULL,
    RequiresParts BOOLEAN NOT NULL
);

CREATE TABLE Mechanic(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Specialty VARCHAR(100) NOT NULL,
    Salary DECIMAL (10,2) NOT NULL CHECK (Salary >=0),
    HiringDate DATETIME NOT NULL
);

CREATE TABLE Vehicle(
   LicensePlate VARCHAR(8) PRIMARY KEY,
   VehicleType VARCHAR(20) NOT NULL,
   BrandModel VARCHAR(50) NOT NULL,
   ManufacturingDate DATETIME,
   Kilometers INT NOT NULL,
   IsElectric BOOLEAN NOT NULL,
   ClientId INT NOT NULL,
   FOREIGN KEY (ClientId) REFERENCES Client(Id) ON DELETE CASCADE
);

CREATE TABLE Appointment(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    IssueDescription VARCHAR(100) NOT NULL,
    EntryDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    IsFinished BOOLEAN NOT NULL,
    HourSpent INT,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    VehicleId VARCHAR(8) NOT NULL,
    MechanicId INT NOT NULL,
    ServiceId INT NOT NULL,
    FOREIGN KEY (VehicleId) REFERENCES Vehicle(licensePlate) ON DELETE CASCADE,
    FOREIGN KEY (MechanicId) REFERENCES Mechanic(Id) ON DELETE CASCADE,
    FOREIGN KEY (ServiceId) REFERENCES Service(Id) ON DELETE CASCADE
);

INSERT INTO Client (DNI, FirstName, LastName, Telephone, Email, IsCompany)
VALUES 
('12345678A', 'Laura', 'Garcia', '600111222', 'laura.garcia@email.com', 0),
('B99887766', 'Transportes', 'Veloces S.L.', '976888999', 'contacto@veloces.com', 1),
('87654321Z', 'Pedro', 'Martinez', '655444333', 'pedro.m@email.com', 0);

INSERT INTO Mechanic (FirstName, LastName, Specialty, Salary, HiringDate)
VALUES 
('Carlos', 'Sainz', 'Motor', 2500.00, '2020-01-15'),
('Ana', 'Carrasco', 'Electronica', 1950.50, '2021-03-10'),
('Fernando', 'Alonso', 'Chapa y Pintura', 2200.00, '2019-11-05');

INSERT INTO Service (ServiceName, Description, BasePrice, EstimatedDurationMin, RequiresParts)
VALUES 
('Cambio de Aceite', 'Sustitucion de aceite y filtro', 45.50, 45, 1),
('Revision General', 'Inspeccion de seguridad', 30.00, 60, 0),
('Alineacion', 'Alineacion laser de ejes', 55.00, 90, 0),
('Frenos', 'Cambio de pastillas delanteras', 120.00, 120, 1);

INSERT INTO Vehicle (LicensePlate, VehicleType, BrandModel, ManufacturingDate, Kilometers, IsElectric, ClientId)
VALUES 
('1234-BBC', 'Car', 'Toyota Corolla', '2018-05-20', 85000, 0, 1),  
('9876-HZY', 'Moto', 'Yamaha MT-07', '2022-01-15', 5000, 0, 2),    
('5555-VAN', 'Van', 'Ford Transit', '2019-08-30', 150000, 0, 3),   
('0000-ELC', 'Car', 'Tesla Model 3', '2023-01-01', 12000, 1, 1);

INSERT INTO Appointment (IssueDescription, EntryDate, IsFinished, HourSpent, Price, VehicleId, MechanicId, ServiceId)
VALUES 
('Mantenimiento anual', '2024-10-01 09:00:00', 1, 1, 45.50, '1234-BBC', 1, 1),
('Revision pre-ITV', '2024-10-02 10:30:00', 1, 2, 60.00, '5555-VAN', 3, 2),
('Fallo en pantalla', NOW(), 0, 0, 0.00, '0000-ELC', 2, 2);

SELECT * FROM Client;
SELECT * FROM Mechanic;
SELECT * FROM Service;
SELECT * FROM Vehicle;
SELECT * FROM Appointment;