# BookNest

BookNest is an academic online bookstore built with C#, ASP.NET Web Forms and SQL Server. Readers can search by title or author, add books to a cart and track cash-on-delivery orders. Administrators manage the catalogue, stock, orders and payment status.

## What you can do

| Readers | Administrators |
| --- | --- |
| Browse categories and read book reviews | Add, edit, archive and restore books |
| Register, sign in and update a profile | Manage categories and customer accounts |
| Change cart quantities and choose a delivery address | Update order and payment status |
| Track orders, rate books and send feedback | Review customer feedback |

## How checkout works

[Checkout.aspx.cs](BookNest/Checkout.aspx.cs) groups the order, line items, stock changes, payment record and cart removal into a SQL transaction. The payment starts as unpaid because the customer pays on delivery.

## Explore the source

| Path | Purpose |
| --- | --- |
| [BookNest.slnx](BookNest.slnx) | Visual Studio solution |
| [BookNest](BookNest/) | Web Forms pages and C# code-behind |
| [Data](BookNest/Data/) | Catalogue and account queries using ADO.NET |
| [Admin](BookNest/Admin/) | Administration pages |
| [Security](BookNest/Security/) | Forms authentication, role checks and file handling |
| [Content](BookNest/Content/) | Stylesheets and placeholder assets |
| [SQLQuery1.sql](SQLQuery1.sql) and [SQLQuery2.sql](SQLQuery2.sql) | Original database and feedback table definitions |

## Local setup on Windows

1. Install Visual Studio with ASP.NET and web development tools, the .NET Framework 4.8 targeting pack, IIS Express and SQL Server Express LocalDB.
2. Open `BookNest.slnx` in a compatible Visual Studio version, or open `BookNest/BookNest.csproj` directly. Restore NuGet packages.
3. Set up a local database. The original `BookNestConnection` in `BookNest/Web.config` expects `BookNest/App_Data/BookNest.mdf`. The database, transaction log and uploaded photos are intentionally excluded. Keep existing local data private.
4. For a fresh installation, create a new empty LocalDB database at that path and run the two SQL scripts in numerical order against it. The original scripts predate five fields used in the C# code. For this fresh database only, run the following statements after the scripts.

```sql
ALTER TABLE dbo.Books ADD IsActive BIT NOT NULL DEFAULT (1);
ALTER TABLE dbo.Orders ADD
    RecipientName NVARCHAR(100) NULL,
    RecipientPhone NVARCHAR(25) NULL,
    DeliveryLatitude DECIMAL(9,6) NULL,
    DeliveryLongitude DECIMAL(9,6) NULL;
```

5. Build the solution and start IIS Express. A new database has no accounts or inventory. Use sample records for local testing.

The full application requires a Windows ASP.NET host and SQL Server. The public source contains no preconfigured customer or administrator accounts.

## Author

[Bibek Pyakurel](https://github.com/Bibekinn)
