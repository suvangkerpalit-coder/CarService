USE CarServiceDB;
GO

-- Users: company নাম আর অনুমোদনের অবস্থা
ALTER TABLE Users ADD CompanyName VARCHAR(100) NULL;
ALTER TABLE Users ADD Status VARCHAR(20) NOT NULL DEFAULT 'Approved';

-- Service আর Booking এখন একটা company-র
ALTER TABLE Services ADD CompanyId INT NULL REFERENCES Users(UserId);
ALTER TABLE Bookings ADD CompanyId INT NULL REFERENCES Users(UserId);
GO

-- আগের 'admin' কে প্রথম company বানাও (না থাকলে বানাও)
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
    INSERT INTO Users(Name, Username, Password, Role) VALUES('Admin One', 'admin', '1234', 'Admin');

UPDATE Users SET CompanyName = 'AutoFix Garage' WHERE Username = 'admin';

DECLARE @c1 INT = (SELECT UserId FROM Users WHERE Username = 'admin');
UPDATE Services SET CompanyId = @c1 WHERE CompanyId IS NULL;
UPDATE Bookings SET CompanyId = @c1 WHERE CompanyId IS NULL;

-- আরও দুটো company, দাম তুলনা test করার জন্য
INSERT INTO Users(Name, Username, Password, Role, CompanyName, Status) VALUES
('Rahim Motors', 'rahimmotors', '1234', 'Admin', 'Rahim Motors', 'Approved'),
('City Car Care', 'citycare', '1234', 'Admin', 'City Car Care', 'Approved');

DECLARE @c2 INT = (SELECT UserId FROM Users WHERE Username = 'rahimmotors');
DECLARE @c3 INT = (SELECT UserId FROM Users WHERE Username = 'citycare');

INSERT INTO Services(ServiceName, Price, CompanyId) VALUES
('Car Wash', 450, @c2), ('Oil Change', 1700, @c2), ('Brake Repair', 2300, @c2),
('Car Wash', 600, @c3), ('Oil Change', 1400, @c3), ('AC Service', 2200, @c3);