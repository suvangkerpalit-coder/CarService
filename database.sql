CREATE DATABASE CarServiceDB;
GO
USE CarServiceDB;

CREATE TABLE Users(
    UserId INT IDENTITY PRIMARY KEY,
    Name VARCHAR(50) NOT NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(50) NOT NULL,
    Role VARCHAR(20) NOT NULL
);

CREATE TABLE Services(
    ServiceId INT IDENTITY PRIMARY KEY,
    ServiceName VARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);

CREATE TABLE Bookings(
    BookingId INT IDENTITY PRIMARY KEY,
    CustomerId INT NOT NULL REFERENCES Users(UserId),
    ServiceId INT NULL REFERENCES Services(ServiceId),
    CarNo VARCHAR(30) NOT NULL,
    BookingDate DATETIME DEFAULT GETDATE(),
    Status VARCHAR(20) DEFAULT 'Pending',
    IsEmergency BIT NOT NULL DEFAULT 0,
    ExtraCharge DECIMAL(10,2) NOT NULL DEFAULT 0
);

CREATE TABLE BookingItems(
    ItemId INT IDENTITY PRIMARY KEY,
    BookingId INT NOT NULL REFERENCES Bookings(BookingId),
    ServiceId INT NOT NULL REFERENCES Services(ServiceId),
    Price DECIMAL(10,2) NOT NULL
);

INSERT INTO Users(Name, Username, Password, Role) VALUES('Boss', 'superadmin', '1234', 'SuperAdmin');

INSERT INTO Services(ServiceName, Price) VALUES
('Car Wash', 500),
('Oil Change', 1500),
('Engine Repair', 5000),
('Tyre Change', 800),
('Battery Replacement', 3500),
('Brake Repair', 2500),
('AC Service', 2000),
('Full Car Servicing', 6000),
('Engine Tuning', 4000),
('Denting & Painting', 7000),
('Wheel Alignment', 1200);