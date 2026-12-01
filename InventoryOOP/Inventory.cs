using System;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;


namespace InventoryOOP
{
    // Stores products in the InventoryDB database (SQL Server LocalDB).
    // The database and its tables are created automatically on the first run.
    public class Inventory
    {
        private static readonly string ConnStr =
            ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;

        // BindingList tells the DataGridView whenever an item is added or removed
        public BindingList<Product> Items { get; } = new BindingList<Product>();

        // false = database not available, the app works with sample data only
        public bool UseDatabase { get; private set; }


        // ---------- Loading ----------

        public void Load()
        {
            EnsureDatabase();

            Items.Clear();
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT Id, Name, Price, Quantity, ProductType, ExpiryDate FROM dbo.Products ORDER BY Id", con))
            {
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string id = r.GetString(0);
                        string name = r.GetString(1);
                        decimal price = r.GetDecimal(2);
                        int qty = r.GetInt32(3);

                        if (r.GetString(4) == "Perishable")
                            Items.Add(new PerishableProduct(id, name, price, qty, r.GetDateTime(5)));
                        else
                            Items.Add(new GeneralProduct(id, name, price, qty));
                    }
                }
            }
            UseDatabase = true;
        }

        // Used when the database cannot be reached: the app still runs, but nothing is saved
        public void LoadSampleData()
        {
            UseDatabase = false;
            Items.Clear();
            Items.Add(new GeneralProduct("P101", "Rice 5kg", 450, 30));
            Items.Add(new GeneralProduct("P102", "Soybean Oil 2L", 380, 18));
            Items.Add(new PerishableProduct("P201", "Fresh Milk 1L", 95, 40, DateTime.Today.AddDays(2)));
            Items.Add(new PerishableProduct("P202", "Bread", 60, 25, DateTime.Today.AddDays(6)));
        }


        // ---------- Create, Read, Update, Delete ----------

        public Product Find(string id)
        {
            return Items.FirstOrDefault(p => p.Id == id.Trim().ToUpper());
        }


        public void Add(Product p)
        {
            if (Find(p.Id) != null)
                throw new InvalidOperationException("A product with ID " + p.Id + " already exists.");

            if (UseDatabase)
                Run("INSERT INTO dbo.Products (Id, Name, CategoryId, Price, Quantity, ProductType, ExpiryDate) " +
                    "VALUES (@id, @name, 1, @price, @qty, @type, @exp)", p);   // CategoryId 1 = Grocery
            Items.Add(p);
        }


        // Replace the old object with the new one (the type may have changed)
        public void Update(Product p)
        {
            Product old = Find(p.Id);
            if (old == null)
                throw new InvalidOperationException("Product " + p.Id + " was not found.");

            if (UseDatabase)
                Run("UPDATE dbo.Products SET Name=@name, Price=@price, Quantity=@qty, " +
                    "ProductType=@type, ExpiryDate=@exp WHERE Id=@id", p);
            Items[Items.IndexOf(old)] = p;
        }


        public void Remove(string id)
        {
            Product p = Find(id);
            if (p == null)
                throw new InvalidOperationException("Product " + id + " was not found.");

            if (UseDatabase)
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand("DELETE FROM dbo.Products WHERE Id=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", p.Id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            Items.Remove(p);
        }


        public decimal TotalValue
        {
            get { return Items.Sum(p => p.StockValue); }
        }


        // Runs an INSERT/UPDATE using the product's values as parameters
        private void Run(string sql, Product p)
        {
            var perishable = p as PerishableProduct;
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.Parameters.AddWithValue("@name", p.Name);
                cmd.Parameters.AddWithValue("@price", p.Price);
                cmd.Parameters.AddWithValue("@qty", p.Quantity);
                cmd.Parameters.AddWithValue("@type", p.Type);
                cmd.Parameters.AddWithValue("@exp",
                    perishable != null ? (object)perishable.ExpiryDate : DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


        // ---------- First-run setup: create the database, tables and sample data ----------

        private static void Exec(string connStr, string sql)
        {
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void EnsureDatabase()
        {
            var master = new SqlConnectionStringBuilder(ConnStr) { InitialCatalog = "master" };
            Exec(master.ConnectionString,
                 "IF DB_ID(N'InventoryDB') IS NULL CREATE DATABASE InventoryDB;");

            Exec(ConnStr, @"
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
    CREATE TABLE dbo.Categories
    (
        CategoryId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
        CategoryName NVARCHAR(50)      NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
    );

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
    CREATE TABLE dbo.Products
    (
        Id          NVARCHAR(20)  NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Name        NVARCHAR(100) NOT NULL,
        CategoryId  INT           NOT NULL CONSTRAINT FK_Products_Categories REFERENCES dbo.Categories (CategoryId),
        Price       DECIMAL(10,2) NOT NULL CONSTRAINT CK_Products_Price CHECK (Price > 0),
        Quantity    INT           NOT NULL CONSTRAINT DF_Products_Quantity DEFAULT (0)
                                            CONSTRAINT CK_Products_Quantity CHECK (Quantity >= 0),
        ProductType NVARCHAR(10)  NOT NULL CONSTRAINT DF_Products_Type DEFAULT ('General')
                                            CONSTRAINT CK_Products_Type CHECK (ProductType IN ('General', 'Perishable')),
        ExpiryDate  DATE          NULL,
        CreatedAt   DATETIME      NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (GETDATE()),
        CONSTRAINT CK_Products_Expiry CHECK (
               (ProductType = 'General'    AND ExpiryDate IS NULL)
            OR (ProductType = 'Perishable' AND ExpiryDate IS NOT NULL))
    );");

            Exec(ConnStr, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
    INSERT INTO dbo.Categories (CategoryName)
    VALUES (N'Grocery'), (N'Dairy & Bakery'), (N'Beverages'),
           (N'Snacks'), (N'Household'), (N'Personal Care');

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
    INSERT INTO dbo.Products (Id, Name, CategoryId, Price, Quantity, ProductType, ExpiryDate)
    SELECT v.Id, v.Name, c.CategoryId, v.Price, v.Quantity, v.ProductType,
           CASE WHEN v.Days IS NULL THEN NULL
                ELSE DATEADD(DAY, v.Days, CAST(GETDATE() AS DATE)) END
    FROM (VALUES
        (N'P101', N'Rice 5kg',                 N'Grocery',        450.00,  30, 'General',    NULL),
        (N'P102', N'Soybean Oil 2L',           N'Grocery',        380.00,  18, 'General',    NULL),
        (N'P103', N'Sugar 1kg',                N'Grocery',        120.00,  60, 'General',    NULL),
        (N'P104', N'Red Lentils 1kg',          N'Grocery',        140.00,  45, 'General',    NULL),
        (N'P105', N'Salt 1kg',                 N'Grocery',         40.00,  80, 'General',    NULL),
        (N'P106', N'Tea Leaves 400g',          N'Beverages',      320.00,  22, 'General',    NULL),
        (N'P107', N'Mineral Water 1.5L',       N'Beverages',       30.00, 120, 'General',    NULL),
        (N'P108', N'Instant Noodles 5-pack',   N'Snacks',          85.00,  50, 'General',    NULL),
        (N'P109', N'Dishwashing Liquid 500ml', N'Household',      180.00,  14, 'General',    NULL),
        (N'P110', N'Laundry Detergent 1kg',    N'Household',      260.00,   9, 'General',    NULL),
        (N'P111', N'Bath Soap',                N'Personal Care',   55.00,  70, 'General',    NULL),
        (N'P112', N'Toothpaste 150g',          N'Personal Care',  125.00,  35, 'General',    NULL),
        (N'P201', N'Fresh Milk 1L',            N'Dairy & Bakery',  95.00,  40, 'Perishable',    2),
        (N'P202', N'Bread',                    N'Dairy & Bakery',  60.00,  25, 'Perishable',    6),
        (N'P203', N'Yogurt 500g',              N'Dairy & Bakery', 120.00,  16, 'Perishable',    1),
        (N'P204', N'Eggs (dozen)',             N'Dairy & Bakery', 150.00,  30, 'Perishable',   10),
        (N'P205', N'Butter 200g',              N'Dairy & Bakery', 210.00,  12, 'Perishable',   45),
        (N'P206', N'Cake Slice Pack',          N'Snacks',          75.00,   8, 'Perishable',   -1),
        (N'P207', N'Orange Juice 1L',          N'Beverages',      160.00,  20, 'Perishable',    3),
        (N'P208', N'Cheese Slices',            N'Dairy & Bakery', 280.00,  10, 'Perishable',   30)
    ) AS v (Id, Name, CategoryName, Price, Quantity, ProductType, Days)
    JOIN dbo.Categories AS c ON c.CategoryName = v.CategoryName;");
        }
    }
}
