# 📦 Inventory Manager (InventoryOOP)

A Windows Forms desktop application for managing store inventory, built with **C# and .NET Framework 4.8**. It demonstrates core **Object-Oriented Programming** principles (abstraction, inheritance, polymorphism, encapsulation) together with a **SQL Server LocalDB** database.

---

## ✨ Features

- **Full CRUD**: add, view, update and delete products
- **Two product types**: General and Perishable (with an expiry date)
- **Automatic pricing rules** for perishable items (see below)
- **Live search** by product name or ID (LINQ)
- **Total stock value** calculated and displayed in real time
- **Input validation** with clear error messages
- **Auto-setup database**: the database, tables and sample data are created on first run
- **Offline fallback**: if LocalDB is unavailable, the app runs with sample data (changes are not saved)

---

## 🧠 Business Rules

| Product type | Final price | Note shown in grid |
|---|---|---|
| General | Normal price | *(empty)* |
| Perishable, more than 3 days left | Normal price | `Expires dd-MMM-yyyy` |
| Perishable, 3 days or less left | **20% discount** | `20% off - expires in N day(s)` |
| Perishable, expired | **0** (free / worthless) | `EXPIRED` |

**Stock value** = Final price × Quantity. Expired stock counts as 0.

**Validation:** Product ID and Name are required · Price must be greater than 0 · Quantity cannot be negative · IDs are unique and stored in upper case.

---

## 🏗️ OOP Design

```
            Product  (abstract)
            ├── Id, Name, Price, Quantity   (validated properties)
            ├── Type          (abstract)
            ├── FinalPrice    (virtual)
            ├── Note          (virtual)
            └── StockValue
               ▲
      ┌────────┴──────────┐
GeneralProduct      PerishableProduct
(normal price)      (ExpiryDate, discount, expiry note)
```

| Concept | Where it is used |
|---|---|
| **Abstraction** | `Product` is an abstract base class with an abstract `Type` |
| **Inheritance** | `GeneralProduct` and `PerishableProduct` extend `Product` |
| **Polymorphism** | `FinalPrice` and `Note` are overridden; the grid and `Inventory` treat all items as `Product` |
| **Encapsulation** | Property setters validate input; `Id` has a private setter |
| **Separation of concerns** | `Inventory` handles data and database logic; `InventoryForm` handles only the UI |

---

## 🗂️ Project Structure

```
InventoryOOP/
├── InventoryOOP.sln          # Visual Studio solution
├── InventoryOOP.csproj       # Project file
├── App.config                # Connection string (LocalDB)
├── Program.cs                # Application entry point
├── Product.cs                # Abstract base class
├── GeneralProduct.cs         # Standard product
├── PerishableProduct.cs      # Product with expiry date and discount logic
├── Inventory.cs              # Collection + database access (CRUD, first-run setup)
├── InventoryForm.cs          # Form logic (event handlers)
├── InventoryForm_Designer.cs # Form layout (auto-generated)
├── InventoryForm.resx        # Form resources
└── InventoryDB.sql           # Manual database script (optional)
```

---

## 🗄️ Database

- **Engine:** SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)
- **Database:** `InventoryDB`
- **Design:** Third Normal Form

| Table | Purpose |
|---|---|
| `Categories` | Category names, stored once (`CategoryId`, `CategoryName`) |
| `Products` | One row per product (`Id`, `Name`, `CategoryId`, `Price`, `Quantity`, `ProductType`, `ExpiryDate`, `CreatedAt`) |

Database-level `CHECK` constraints mirror the C# rules (price > 0, quantity ≥ 0, perishable products must have an expiry date).
The script also defines a view, `vw_ProductStock`, which calculates `FinalPrice`, `StockValue` and `Note` with the same rules as the C# classes, plus sample reporting queries.

> The app creates everything automatically on first run. `InventoryDB.sql` is only needed if you want to rebuild or inspect the database manually.
> **Warning:** the script drops and recreates the tables each time it runs.

---

## 🚀 Getting Started

### Prerequisites

- Windows 10 / 11
- [Visual Studio 2019 or later](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload
- .NET Framework 4.8
- SQL Server LocalDB (installed with the Visual Studio *Data storage and processing* workload)

### Run the project

1. Clone the repository:
   ```bash
   git clone https://github.com/<your-username>/InventoryOOP.git
   ```
2. Open `InventoryOOP.sln` in Visual Studio.
3. Press **F5** (or click **Start**).
4. On first launch the database and sample data are created automatically.

### Configuration

The connection string is in `App.config`:

```xml
<add name="InventoryDB"
     connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True;Connect Timeout=15" />
```

Change `Data Source` if you want to use a different SQL Server instance.

---

## 🖱️ How to Use

| Action | Steps |
|---|---|
| **Add** | Enter ID, name, price, quantity, choose the type (set the expiry date for perishable), click **Add** |
| **Update** | Click a row in the grid, edit the fields, click **Update** (the ID is locked) |
| **Delete** | Click a row, click **Delete**, confirm |
| **Search** | Type in the search box to filter by name or ID instantly |
| **Clear** | Click **Clear** to reset the form for a new entry |

---

## 🛠️ Tech Stack

- C# 
- .NET Framework 4.8 (Windows Forms)
- ADO.NET (`System.Data.SqlClient`)
- SQL Server LocalDB
- LINQ and `BindingList<T>` data binding

---

## 🔮 Possible Improvements

- Category selection in the UI (currently new products default to *Grocery*)
- Low-stock alerts
- Export to CSV / PDF
- Unit tests for the pricing rules

---

## 👤 Author

**Mahajabin Alam**
GitHub: [@mahjabin053-afk](https://github.com/mahjabin053-afk)
---

## 📄 License

This project is for educational purposes. Add a license (for example MIT) if you plan to share it publicly.
