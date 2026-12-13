# Employee Registration & Management System

A web-based Employee Registration and Management System developed using **ASP.NET Core MVC, C#, Entity Framework Core, Razor Views, and SQL Server**.

The application allows users to register employees, view employee records, update employee information, delete records, and monitor employee statistics through a dashboard.

## Features

- **Employee Registration:** Add new employees with personal and professional details.
- **Employee List:** Display all registered employees in a structured table.
- **Edit Employee:** Update existing employee information.
- **Delete Employee:** Remove employee records.
- **Search & Filter:** Search employees using their name, email, department, or phone number.
- **Dashboard:** Display total employees, departments, and salary expenses.
- **Database Integration:** Store employee information using SQL Server and Entity Framework Core.
- **Form Validation:** Validate employee details before submission.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core MVC | Web application framework |
| Razor Views | Frontend rendering |
| Entity Framework Core | Database operations |
| SQL Server | Database management |
| HTML & CSS | Web page structure and styling |
| Bootstrap | Responsive UI |
| Visual Studio | Development environment |

## Project Structure

```text
EmpRegistrationForm/
│
├── Controllers/
│   └── EmployeeController.cs
│
├── Models/
│   └── Employee.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Views/
│   ├── Employee/
│   │   ├── Create.cshtml
│   │   ├── Index.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   │
│   └── Shared/
│
├── Migrations/
│
├── wwwroot/
├── Program.cs
└── appsettings.json
```

## Installation & Setup

1. Clone this repository:

```bash
git clone https://github.com/salvetarun/Employee-Registration-System.git
```

2. Open the project in Visual Studio.

3. Configure your SQL Server connection string in `appsettings.json`.

4. Open Package Manager Console and run:

```powershell
Update-Database
```

5. Build and run the application.

## Learning Outcomes

- Understanding ASP.NET Core MVC architecture.
- Implementing CRUD operations.
- Working with Entity Framework Core.
- Connecting ASP.NET Core applications with SQL Server.
- Creating Razor Views and handling form submissions.
- Implementing search functionality and dashboard statistics.

## Author

**Tarun Salve**

MCA Student | .NET Developer

GitHub: https://github.com/salvetarun

---

⭐ If you find this project useful, feel free to explore the repository!
