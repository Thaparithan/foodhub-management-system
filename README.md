# FoodHub Management System (C# WinForms + SQL Server)

A comprehensive **Restaurant & Delivery Database Management System** built with **C# (.NET Windows Forms)** and **Microsoft SQL Server**, featuring an object-oriented 12-module architecture covering customer orders, menu items, ingredients, delivery riders, fleet bikes, staff, and rider assignments.

> **Author:** Thangavel Thaparithan · **ZYNOR CREATION**

---

## Key Modules

- **Authentication & Dashboard:** Role-based login (`LOGINPAGE`) and central navigation hub (`HOMEPAGE`)
- **Customer & Order Management:** `CUSTOMER`, `ORDER`, `ORDER_ITEM`, `ITEM`, `INGREDIANT`, `ITEM_INGREDIENT`
- **Fleet & Delivery Operations:** `RIDER`, `BIKE`, `RIDER ASSINGNMENT`, `DEPENDENT`, `STAFF`, `THEME`
- **Object-Oriented Data Layer (`FoodHubApp/Class codes/`):** Dedicated entity/data-access classes inheriting from a centralized `Database_connection` helper (`FoodHubApp/Com codes/`)
- **SQL Server Scripts (`database/`):** Full relational schema (`foodhub_schema.sql`) and database access-control script (`security.sql`)

---

## Project Structure

```text
foodhub-management-system/
├── FoodHubApp/
│   ├── Class codes/            # 12 OOP data-access & business classes
│   ├── Com codes/              # Centralized SQL Server connection & shared helpers
│   ├── Properties/ & Resources/
│   ├── *.cs / *.Designer.cs    # WinForms screens & logic
│   └── foodhub.sln
└── database/
    ├── foodhub_schema.sql      # SQL Server database & table schema
    └── security.sql            # Example SQL Server role/privilege setup
```

---

## Setup & Running

1. **Create the SQL Server Database:**
   Open `database/foodhub_schema.sql` in SQL Server Management Studio (SSMS) and execute it to create the `food_hub` database and tables.
2. **Configure Connection String:**
   By default, `FoodHubApp/Com codes/Database connection.cs` connects to `.\SQLEXPRESS` (`food_hub`) using Windows Authentication, or you can override it with the `FOODHUB_DB_CONNECTION` environment variable.
3. **Build & Run:**
   Open `FoodHubApp/foodhub.sln` in Visual Studio and press **F5** to build and launch.
