DROP TABLE IF EXISTS OrderItems; DROP TABLE IF EXISTS Orders; DROP TABLE IF EXISTS Products;
DROP TABLE IF EXISTS Customers; DROP TABLE IF EXISTS Employees; DROP TABLE IF EXISTS Departments;

CREATE TABLE Departments (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL);
CREATE TABLE Employees (
  Id INTEGER PRIMARY KEY, Name TEXT NOT NULL, Salary INTEGER NOT NULL, HireDate TEXT NOT NULL,
  DepartmentId INTEGER REFERENCES Departments(Id), ManagerId INTEGER REFERENCES Employees(Id));
CREATE TABLE Customers (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL, Email TEXT NOT NULL, Country TEXT NOT NULL);
CREATE TABLE Products (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL, Category TEXT NOT NULL, Price INTEGER NOT NULL);
CREATE TABLE Orders (Id INTEGER PRIMARY KEY, CustomerId INTEGER NOT NULL REFERENCES Customers(Id), OrderDate TEXT NOT NULL, Status TEXT NOT NULL);
CREATE TABLE OrderItems (OrderId INTEGER NOT NULL REFERENCES Orders(Id), ProductId INTEGER NOT NULL REFERENCES Products(Id),
  Quantity INTEGER NOT NULL, UnitPrice INTEGER NOT NULL, PRIMARY KEY (OrderId, ProductId));

INSERT INTO Departments VALUES (1,'Engineering'),(2,'Sales'),(3,'HR'),(4,'Legal');
INSERT INTO Employees VALUES
 (1,'Alice',200000,'2018-03-01',1,NULL),
 (2,'Bob',150000,'2019-06-15',1,1),
 (3,'Carol',150000,'2020-01-10',1,1),
 (4,'Dan',120000,'2021-09-01',1,2),
 (5,'Eve',90000,'2022-02-20',2,1),
 (6,'Frank',95000,'2023-07-07',2,5),
 (7,'Grace',70000,'2021-11-30',3,1),
 (8,'Heidi',210000,'2024-04-01',1,4),
 (9,'Ivan',60000,'2025-05-05',NULL,5);

INSERT INTO Customers VALUES
 (1,'Acme','info@acme.com','US'),(2,'Globex','hello@globex.com','DE'),(3,'Initech','it@initech.com','US'),
 (4,'Umbrella','contact@umbrella.com','GB'),(5,'Hooli','info@acme.com','US');
INSERT INTO Products VALUES
 (1,'Laptop','Hardware',1200),(2,'Monitor','Hardware',300),(3,'Keyboard','Hardware',50),
 (4,'IDE License','Software',200),(5,'Antivirus','Software',40),(6,'Desk','Furniture',400);
INSERT INTO Orders VALUES
 (1,1,'2026-01-15','Paid'),(2,1,'2026-02-10','Paid'),(3,2,'2026-02-12','Paid'),(4,3,'2026-03-05','Cancelled'),
 (5,1,'2026-03-20','Pending'),(6,2,'2026-04-02','Paid'),(7,5,'2026-04-18','Paid');
INSERT INTO OrderItems VALUES
 (1,1,2,1200),(1,3,2,50),(2,2,4,300),(3,4,10,200),(3,5,10,40),(4,1,1,1200),
 (5,4,1,200),(6,1,1,1100),(6,2,1,300),(7,3,5,45);
