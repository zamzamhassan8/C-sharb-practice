create database Accountbanki;
use Accountbanki;
CREATE TABLE Accountsbanki(
 AccountID INT PRIMARY KEY IDENTITY(1,1),
    Accountname NVARCHAR(100) NOT NULL,
    Deposit DECIMAL(18,2) NOT NULL CHECK (Deposit > 0),
    DateOfCreateAccount DATE DEFAULT GETDATE()
);

INSERT INTO Accountsbanki (Accountname, Deposit)
VALUES
    (N'Salamabanki', 500.00),
    (N'Somtel', 1250.50),
    (N'Dahabshil', 300.00),
    (N'IBSbank', 2000.75);


	SELECT * FROM Accountsbanki;