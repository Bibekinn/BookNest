
-- BookNest E-Commerce Database
-- ASP.NET Web Forms / SQL Server

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(255) NULL,
    ProfileImageURL NVARCHAR(500) NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'Customer',
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Users_Role
        CHECK (Role IN ('Customer', 'Admin'))
);

CREATE UNIQUE INDEX UX_Users_Username
ON Users(Username)
WHERE Username IS NOT NULL;

CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500) NULL
);

CREATE TABLE Books (
    BookID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryID INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Price DECIMAL(10,2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    ImageURL NVARCHAR(500) NULL,
    CONSTRAINT FK_Books_Categories
        FOREIGN KEY (CategoryID)
        REFERENCES Categories(CategoryID),
    CONSTRAINT CK_Books_Price CHECK (Price >= 0),
    CONSTRAINT CK_Books_Stock CHECK (StockQuantity >= 0)
);

CREATE TABLE CartItems (
    CartItemID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    BookID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_CartItems_Users
        FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_CartItems_Books
        FOREIGN KEY (BookID) REFERENCES Books(BookID),
    CONSTRAINT UQ_CartItems_UserBook UNIQUE (UserID, BookID),
    CONSTRAINT CK_CartItems_Quantity CHECK (Quantity > 0)
);

CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(10,2) NOT NULL,
    DeliveryAddress NVARCHAR(255) NOT NULL,
    OrderStatus NVARCHAR(30) NOT NULL DEFAULT 'Pending',
    CONSTRAINT FK_Orders_Users
        FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT CK_Orders_Total CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Orders_Status CHECK (
        OrderStatus IN (
            'Pending', 'Out for Delivery',
            'Delivered', 'Cancelled'
        )
    )
);

CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    BookID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_OrderItems_Orders
        FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    CONSTRAINT FK_OrderItems_Books
        FOREIGN KEY (BookID) REFERENCES Books(BookID),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_Price CHECK (UnitPrice >= 0)
);

CREATE TABLE Payments (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL UNIQUE,
    PaymentMethod NVARCHAR(30) NOT NULL DEFAULT 'COD',
    PaymentStatus NVARCHAR(20) NOT NULL DEFAULT 'Unpaid',
    PaymentDate DATETIME NULL,
    CONSTRAINT FK_Payments_Orders
        FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    CONSTRAINT CK_Payments_Method CHECK (PaymentMethod = 'COD'),
    CONSTRAINT CK_Payments_Status CHECK (
        PaymentStatus IN ('Unpaid', 'Paid', 'Cancelled')
    )
);

CREATE TABLE Reviews (
    ReviewID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    BookID INT NOT NULL,
    Rating INT NOT NULL,
    Comment NVARCHAR(1000) NULL,
    ReviewDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Reviews_Users
        FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_Reviews_Books
        FOREIGN KEY (BookID) REFERENCES Books(BookID),
    CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5)
);