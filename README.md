# ExpenseTracker

A full-stack expense tracking application built with ASP.NET Core Web API and a Bootstrap frontend.

## Tech Stack

- **Backend:** ASP.NET Core 8, Entity Framework Core 9, SQL Server
- **Frontend:** HTML, CSS, JavaScript, Bootstrap 5, Chart.js
- **Architecture:** Clean Architecture (API, Core, Infrastructure layers)

## Features

- Track transactions (income and expenses)
- Manage accounts, categories, merchants, and tags
- Monthly budgets with progress tracking
- Dashboard with spending charts and summaries
- Sample data seeding for quick setup

## Getting Started

1. Update the connection string in `appsettings.json` to point to your SQL Server instance
2. Run the database migrations or create the database from the existing schema
3. Start the API:

cd ExpenseTracker.API/ExpenseTracker.API
dotnet run

4. Seed sample data by sending a POST request to `/api/seed`
5. Open the app in your browser at `https://localhost:7xxx`

## API Endpoints

| Resource      | Endpoints                          |
|---------------|-------------------------------------|
| Accounts      | GET, POST, PUT, DELETE              |
| Transactions  | GET, POST, PUT, DELETE + filtering  |
| Categories    | GET, POST, PUT, DELETE              |
| Merchants     | GET, POST, PUT, DELETE              |
| Tags          | GET, POST, PUT, DELETE              |
| Budgets       | GET, POST, PUT, DELETE + vs actual  |
| Dashboard     | GET (combined summary)              |

Swagger UI is available at `/swagger` when running in development mode.
