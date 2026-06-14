# Task Management API

A complete ASP.NET Core 8 Web API project for managing tasks, built using C# and MySQL.

## Features
- JWT Authentication & Role-based Authorization (Admin, User)
- CRUD operations for Users, Projects, Tasks, and Comments
- Dashboard statistics endpoint
- Task assignment and status tracking
- Pagination, filtering, and searching
- FluentValidation and Global Exception Handling
- Swagger API documentation
- Clean Architecture principles with Repository and Service patterns

## Prerequisites
- .NET 8 SDK
- MySQL Server

## Setup Instructions

1. **Database Configuration**
   Open `appsettings.json` and update the `DefaultConnection` string to match your MySQL server credentials:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=TaskManagementDb;User=root;Password=yourpassword;"
   }
   ```

2. **Apply Migrations**
   You can either run the provided SQL script (`database_schema.sql`) directly against your MySQL server, or apply the Entity Framework Core migrations via CLI:
   ```bash
   dotnet ef database update
   ```

3. **Run the Application**
   ```bash
   dotnet run
   ```
   The API will start and the Swagger UI will be available at `http://localhost:<port>/swagger`.

## Usage
1. Use the `/api/Auth/register` endpoint to create a new user. (Note: The first user is created as 'User' by default. You can manually update the `Role` column in the `Users` table to 'Admin' to access Admin-only endpoints).
2. Use the `/api/Auth/login` endpoint to obtain a JWT token.
3. Click the **Authorize** button in Swagger and enter `Bearer {your_token}` to authenticate your requests.
