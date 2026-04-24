# 🌐 Cascading Dropdown — ASP.NET Core MVC

A clean ASP.NET Core MVC web application demonstrating **cascading (dependent) dropdowns** using **jQuery AJAX** and **Entity Framework Core** with SQL Server. The dropdowns are populated hierarchically: **Division → District → Upazila**.

---

## 📸 Preview

> Select a Division → Districts load automatically → Select a District → Upazilas load automatically.

---

## 🚀 Features

- ✅ Three-level cascading dropdown: Division → District → Upazila
- ✅ jQuery AJAX calls — no full page reload
- ✅ Entity Framework Core (Database First) with SQL Server
- ✅ Clean MVC architecture with a dedicated `DataController` for JSON API endpoints
- ✅ Bootstrap 5 styled UI

---

## 🛠️ Tech Stack

| Layer      | Technology                        |
|------------|-----------------------------------|
| Framework  | ASP.NET Core MVC (.NET 6/7/8)     |
| ORM        | Entity Framework Core             |
| Database   | Microsoft SQL Server              |
| Frontend   | Razor Views, Bootstrap 5, jQuery  |
| AJAX       | jQuery `$.ajax()`                 |

---

## 📁 Project Structure

```
work_01_CascadingDropdown/
│
├── Controllers/
│   ├── HomeController.cs          # Default home/error routes
│   └── DataController.cs          # JSON API: getDistrict, getUpazila
│
├── Models/
│   ├── AjxDbContext.cs            # EF Core DbContext
│   ├── DivList.cs                 # Division model
│   ├── District.cs                # District model (FK: DivListId)
│   └── Upazila.cs                 # Upazila model (FK: DistrictId)
│
├── Views/
│   ├── Data/
│   │   └── Index.cshtml           # Main page with cascading dropdowns
│   └── Shared/
│       ├── _Layout.cshtml         # App layout
│       └── _ValidationScriptsPartial.cshtml
│
└── wwwroot/
    └── css/
        └── _Layout.cshtml.css     # Custom styles
```

---

## 🗄️ Database Schema

```sql
-- Division table
CREATE TABLE divList (
    Id   INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100)
);

-- District table
CREATE TABLE district (
    Id        INT PRIMARY KEY IDENTITY,
    DivListID INT FOREIGN KEY REFERENCES divList(Id),
    name      NVARCHAR(100)
);

-- Upazila table
CREATE TABLE Upazila (
    Id         INT PRIMARY KEY IDENTITY,
    districtId INT FOREIGN KEY REFERENCES district(Id),
    name       NVARCHAR(100)
);
```

---

## ⚙️ Setup & Run

### Prerequisites

- [.NET SDK 6/7/8](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) (LocalDB or full instance)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code

### Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/SKahasun/Cascading-Dropdown-ASP.NET-Core-MVC
   cd Cascading-Dropdown-ASP.NET-Core-MVC
   ```

2. **Set up the database**
   - Create a SQL Server database named `AjxDB`
   - Run the SQL schema above to create the three tables
   - Populate the tables with Division, District, and Upazila data

3. **Update the connection string**

   In `AjxDbContext.cs`, update the connection string to match your SQL Server instance:
   ```csharp
   optionsBuilder.UseSqlServer(
       "Server=YOUR_SERVER_NAME;Database=AjxDB;Trusted_Connection=True;" +
       "MultipleActiveResultSets=True;TrustServerCertificate=True"
   );
   ```
   > 💡 Alternatively, move the connection string to `appsettings.json` for better practice.

4. **Restore packages and run**
   ```bash
   dotnet restore
   dotnet run
   ```

5. **Navigate to** `https://localhost:{port}/Data/Index`

---

## 🔌 API Endpoints

| Method | URL                          | Description                          |
|--------|------------------------------|--------------------------------------|
| GET    | `/Data/Index`                | Main page with Division dropdown     |
| GET    | `/Data/getDistrict/{id}`     | Returns districts for a division ID  |
| GET    | `/Data/getUpazila/{id}`      | Returns upazilas for a district ID   |

**Example response from `/Data/getDistrict/1`:**
```json
[
  { "id": 1, "divListId": 1, "name": "Dhaka" },
  { "id": 2, "divListId": 1, "name": "Gazipur" }
]
```

---

## 💡 How It Works

1. On page load, the **Division** dropdown is populated server-side via `ViewBag.dv`.
2. When the user selects a Division, a jQuery AJAX `GET` request hits `/Data/getDistrict/{id}`.
3. The returned JSON populates the **District** dropdown, and the first district's Upazilas auto-load.
4. When the user selects a District, another AJAX call hits `/Data/getUpazila/{id}` to populate **Upazila**.

---

## 📌 Notes

- The connection string is currently hardcoded in `AjxDbContext.cs`. For production, move it to `appsettings.json` and inject via `IConfiguration`.
- Consider adding a `[JsonIgnore]` attribute on navigation properties (e.g., `DivList`, `District`) in models to avoid circular reference issues in JSON serialization.

---
