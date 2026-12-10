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
    ServiceId INT NOT NULL REFERENCES Services(ServiceId),
    CarNo VARCHAR(30) NOT NULL,
    BookingDate DATETIME DEFAULT GETDATE(),
    Status VARCHAR(20) DEFAULT 'Pending'
);

INSERT INTO Users(Name, Username, Password, Role) VALUES('Boss', 'superadmin', '1234', 'SuperAdmin');
INSERT INTO Services(ServiceName, Price) VALUES('Car Wash', 500), ('Oil Change', 1500), ('Engine Repair', 5000);