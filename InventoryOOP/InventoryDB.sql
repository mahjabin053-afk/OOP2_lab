/* ==========================================================================
   InventoryDB.sql  -  database for the Inventory Manager (Lab 06 / Lab 10)
   Server : (localdb)\MSSQLLocalDB   (Microsoft SQL Server LocalDB)
   Run    : View > SQL Server Object Explorer > right-click the server >
            New Query > paste this file > Execute (Ctrl+Shift+E)
   Safe to run again: it rebuilds the tables and the sample data each time.

   Design (3rd Normal Form - every fact is stored once):
     Categories  one product category (name stored only here)
     Products    one product; stores only the CategoryId

   How the columns map to the C# classes in InventoryOOP:
     Products.Id           -> Product.Id            (always upper case, e.g. P101)
     Products.Name         -> Product.Name
     Products.Price        -> Product.Price         (must be > 0)
     Products.Quantity     -> Product.Quantity      (cannot be negative)
     Products.ProductType  -> 'General'  = GeneralProduct
                              'Perishable' = PerishableProduct
     Products.ExpiryDate   -> PerishableProduct.ExpiryDate (NULL for General)
     FinalPrice, Note, StockValue are NOT stored: the view vw_ProductStock
     calculates them with the same rules as the C# classes.
   ========================================================================== */

IF DB_ID(N'InventoryDB') IS NULL
    CREATE DATABASE InventoryDB;
GO

USE InventoryDB;
GO

/* ---------- 1. Remove old objects (children first) ---------- */
IF OBJECT_ID(N'dbo.vw_ProductStock', N'V') IS NOT NULL DROP VIEW dbo.vw_ProductStock;
GO
IF OBJECT_ID(N'dbo.Products', N'U')    IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID(N'dbo.Categories', N'U')  IS NOT NULL DROP TABLE dbo.Categories;
GO

/* ---------- 2. Tables ---------- */
CREATE TABLE dbo.Categories
(
    CategoryId    INT IDENTITY(1,1) NOT NULL,        -- numbered by SQL Server: never insert it
    CategoryName  NVARCHAR(50)      NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryId),
    CONSTRAINT UQ_Categories_Name UNIQUE (CategoryName)
);
GO

CREATE TABLE dbo.Products
(
    Id            NVARCHAR(20)   NOT NULL,           -- P101, P201 ... (C# makes it upper case)
    Name          NVARCHAR(100)  NOT NULL,
    CategoryId    INT            NOT NULL,
    Price         DECIMAL(10,2)  NOT NULL,           -- money: always DECIMAL
    Quantity      INT            NOT NULL CONSTRAINT DF_Products_Quantity DEFAULT (0),
    ProductType   NVARCHAR(10)   NOT NULL CONSTRAINT DF_Products_Type DEFAULT ('General'),
    ExpiryDate    DATE           NULL,               -- only Perishable products have one
    CreatedAt     DATETIME       NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (GETDATE()),

    CONSTRAINT PK_Products PRIMARY KEY (Id),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories (CategoryId),
    CONSTRAINT CK_Products_Price    CHECK (Price > 0),            -- same rule as Product.Price setter
    CONSTRAINT CK_Products_Quantity CHECK (Quantity >= 0),        -- same rule as Product.Quantity setter
    CONSTRAINT CK_Products_Type     CHECK (ProductType IN ('General', 'Perishable')),
    CONSTRAINT CK_Products_Expiry   CHECK (
           (ProductType = 'General'    AND ExpiryDate IS NULL)
        OR (ProductType = 'Perishable' AND ExpiryDate IS NOT NULL))   -- perishable MUST have a date
);
GO

CREATE INDEX IX_Products_Name       ON dbo.Products (Name);          -- faster searching by name
CREATE INDEX IX_Products_CategoryId ON dbo.Products (CategoryId);
GO

/* ---------- 3. View: the same calculations as the C# classes ----------
   FinalPrice : expired -> 0 | 3 days or less left -> 20% off | otherwise Price
   StockValue : FinalPrice * Quantity
   Note       : the text shown in the grid
-------------------------------------------------------------------------- */
CREATE VIEW dbo.vw_ProductStock
AS
SELECT  p.Id,
        p.Name,
        c.CategoryName,
        p.Price,
        p.Quantity,
        p.ProductType,
        p.ExpiryDate,
        f.FinalPrice,
        CAST(f.FinalPrice * p.Quantity AS DECIMAL(12,2)) AS StockValue,
        CASE
            WHEN p.ProductType = 'Perishable' AND p.ExpiryDate < CAST(GETDATE() AS DATE)
                THEN N'EXPIRED'
            WHEN p.ProductType = 'Perishable'
                 AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), p.ExpiryDate) <= 3
                THEN N'20% off - expires in '
                     + CAST(DATEDIFF(DAY, CAST(GETDATE() AS DATE), p.ExpiryDate) AS NVARCHAR(10))
                     + N' day(s)'
            WHEN p.ProductType = 'Perishable'
                THEN N'Expires ' + CONVERT(NVARCHAR(11), p.ExpiryDate, 106)
            ELSE N''
        END AS Note
FROM    dbo.Products   AS p
JOIN    dbo.Categories AS c ON c.CategoryId = p.CategoryId
CROSS APPLY
(
    SELECT CAST(
        CASE
            WHEN p.ProductType = 'Perishable' AND p.ExpiryDate < CAST(GETDATE() AS DATE) THEN 0
            WHEN p.ProductType = 'Perishable'
                 AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), p.ExpiryDate) <= 3
                THEN ROUND(p.Price * 0.8, 2)
            ELSE p.Price
        END AS DECIMAL(10,2)) AS FinalPrice
) AS f;
GO

/* ---------- 4. Sample data ---------- */
INSERT INTO dbo.Categories (CategoryName)
VALUES (N'Grocery'), (N'Dairy & Bakery'), (N'Beverages'),
       (N'Snacks'), (N'Household'), (N'Personal Care');
GO

/* Days = NULL for a General product.
   For a Perishable product, Days is how many days from TODAY it expires, so the
   data always looks fresh whenever you run the script (-1 = already expired). */
INSERT INTO dbo.Products (Id, Name, CategoryId, Price, Quantity, ProductType, ExpiryDate)
SELECT  v.Id,
        v.Name,
        c.CategoryId,
        v.Price,
        v.Quantity,
        v.ProductType,
        CASE WHEN v.Days IS NULL THEN NULL
             ELSE DATEADD(DAY, v.Days, CAST(GETDATE() AS DATE)) END
FROM (VALUES
    -- Id,    Name,                      Category,         Price, Qty, Type,         Days
    (N'P101', N'Rice 5kg',               N'Grocery',        450.00,  30, 'General',     NULL),
    (N'P102', N'Soybean Oil 2L',         N'Grocery',        380.00,  18, 'General',     NULL),
    (N'P103', N'Sugar 1kg',              N'Grocery',        120.00,  60, 'General',     NULL),
    (N'P104', N'Red Lentils 1kg',        N'Grocery',        140.00,  45, 'General',     NULL),
    (N'P105', N'Salt 1kg',               N'Grocery',         40.00,  80, 'General',     NULL),
    (N'P106', N'Tea Leaves 400g',        N'Beverages',      320.00,  22, 'General',     NULL),
    (N'P107', N'Mineral Water 1.5L',     N'Beverages',       30.00, 120, 'General',     NULL),
    (N'P108', N'Instant Noodles 5-pack', N'Snacks',          85.00,  50, 'General',     NULL),
    (N'P109', N'Dishwashing Liquid 500ml', N'Household',    180.00,  14, 'General',     NULL),
    (N'P110', N'Laundry Detergent 1kg',  N'Household',      260.00,   9, 'General',     NULL),
    (N'P111', N'Bath Soap',              N'Personal Care',   55.00,  70, 'General',     NULL),
    (N'P112', N'Toothpaste 150g',        N'Personal Care',  125.00,  35, 'General',     NULL),
    (N'P201', N'Fresh Milk 1L',          N'Dairy & Bakery',  95.00,  40, 'Perishable',     2),
    (N'P202', N'Bread',                  N'Dairy & Bakery',  60.00,  25, 'Perishable',     6),
    (N'P203', N'Yogurt 500g',            N'Dairy & Bakery', 120.00,  16, 'Perishable',     1),
    (N'P204', N'Eggs (dozen)',           N'Dairy & Bakery', 150.00,  30, 'Perishable',    10),
    (N'P205', N'Butter 200g',            N'Dairy & Bakery', 210.00,  12, 'Perishable',    45),
    (N'P206', N'Cake Slice Pack',        N'Snacks',          75.00,   8, 'Perishable',    -1),
    (N'P207', N'Orange Juice 1L',        N'Beverages',      160.00,  20, 'Perishable',     3),
    (N'P208', N'Cheese Slices',          N'Dairy & Bakery', 280.00,  10, 'Perishable',    30)
) AS v (Id, Name, CategoryName, Price, Quantity, ProductType, Days)
JOIN dbo.Categories AS c ON c.CategoryName = v.CategoryName;
GO

/* ---------- 5. Check the result (select and run these one at a time) ---------- */

-- All products with the calculated columns (what the grid shows)
SELECT * FROM dbo.vw_ProductStock ORDER BY Id;

-- Total stock value (the label under the grid; expired stock counts as 0)
SELECT SUM(StockValue) AS TotalStockValue FROM dbo.vw_ProductStock;

-- Search by name or ID (the search box)
SELECT * FROM dbo.vw_ProductStock WHERE Name LIKE '%milk%' OR Id LIKE '%milk%';

-- Low stock: fewer than 15 items left
SELECT Id, Name, Quantity FROM dbo.Products WHERE Quantity < 15 ORDER BY Quantity;

-- Perishable items that expire within 7 days (or already expired)
SELECT Id, Name, ExpiryDate, Note
FROM dbo.vw_ProductStock
WHERE ProductType = 'Perishable' AND ExpiryDate <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE))
ORDER BY ExpiryDate;

-- Summary per category
SELECT CategoryName, COUNT(*) AS Products, SUM(Quantity) AS TotalQuantity, SUM(StockValue) AS StockValue
FROM dbo.vw_ProductStock
GROUP BY CategoryName
ORDER BY StockValue DESC;

/* ---------- 6. The same operations as the form's buttons ----------
-- Add
INSERT INTO dbo.Products (Id, Name, CategoryId, Price, Quantity, ProductType, ExpiryDate)
VALUES (N'P301', N'Sugar 5kg', 1, 560.00, 12, 'General', NULL);

-- Update
UPDATE dbo.Products SET Price = 470.00, Quantity = 25 WHERE Id = N'P101';

-- Delete
DELETE FROM dbo.Products WHERE Id = N'P301';
*/
