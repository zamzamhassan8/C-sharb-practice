CREATE DATABASE SchoolDB;
GO
USE SchoolDB;
GO

CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    Course NVARCHAR(100) NOT NULL
);

-- 4. Tijaabo: ku dar 2 saf (ikhtiyaari)
INSERT INTO Students (Name, Age, Course)
VALUES 
    (N'Luul Axmed', 20, N'C# Programming'),
    (N'Cabdi Warsame', 22, N'SQL Server');
GO

-- 5. Hubi xogta
SELECT * FROM Students;