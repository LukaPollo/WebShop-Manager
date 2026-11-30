CREATE DATABASE WebShop;
USE WebShop;

CREATE TABLE Categories (
    CategoryId INT AUTO_INCREMENT PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Products (
    ProductId INT AUTO_INCREMENT PRIMARY KEY,
    ProductCode VARCHAR(20) NOT NULL UNIQUE,
    ProductName VARCHAR(150) NOT NULL,
    CategoryId INT NOT NULL,
    Unit VARCHAR(20) NOT NULL,
    ListPrice DECIMAL(12,2) NOT NULL,
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

CREATE TABLE Customers (
    CustomerId INT AUTO_INCREMENT PRIMARY KEY,
    Email VARCHAR(150) NOT NULL UNIQUE,
    CustomerName VARCHAR(150) NOT NULL,
    City VARCHAR(100) NOT NULL
);

CREATE TABLE Orders (
    OrderId INT AUTO_INCREMENT PRIMARY KEY,
    OrderNumber VARCHAR(20) NOT NULL UNIQUE,
    OrderDate DATE NOT NULL,
    CustomerId INT NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'New' CHECK (Status IN ('New', 'Processing', 'Shipped', 'Completed', 'Cancelled')),
    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);

CREATE TABLE OrderItems (
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(12,2) NOT NULL,
    PRIMARY KEY (OrderId, ProductId), /*Composite primary key  OrderId-ProductId*/
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
