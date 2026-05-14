# BankApi

A modern REST API for banking operations built with ASP.NET Core and SQL Server with EF Core ORM.

## Overview

BankApi is a comprehensive banking application that provides a secure, scalable backend for managing user accounts, transactions, and financial operations. The API implements modern security practices including JWT authentication and CORS support.

##  Stack

 **Framework**: ASP.NET Core (.NET 10)
 
 **Database**: SQL Server with Entity Framework Core ORM
 
 **Authentication**: JWT tokens
 
 **Documentation**: Scalar API Reference
 
 **Language**: C#

## Features

  **JWT Authentication**: Secure Bearer token-based authentication
  **Account Management**: User account creation and management
  **Transaction Processing**: Record and manage financial transactions
  **CORS Support**: Cross-origin request handling for frontend integration
  **API Documentation**: Built-in OpenAPI and Scalar API reference
  **External API Integration**: HttpClient support for third-party services (currency exchange rates)
  **Database Migrations**: Entity Framework Core migrations for schema versioning

## Project Structure


BankApi/
          Controllers          # API endpoint handlers
          Models              # Entity models (User, Transaction, etc.)
          DTOs               # for API requests/responses
          Migrations         # Database migration files
          Properties         # Project properties and configuration
          AppDbContext.cs     # Entity Framework database context
          Program.cs          # Application startup configuration
          appsettings.Development.json  # Development configuration
          BankApi.csproj      # Project file
          BankApi.sln         # Solution file
          BankApi.http        # HTTP request testing file


## Configuration

### Prerequisites

- .NET 10 SDK
- SQL Server (local or remote)
- Visual Studio or VS Code

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/l7nny/BankApi.git
   cd BankApi
   ```

2. **Configure the database connection**
   
   Update `appsettings.Development.json` with your SQL Server connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=BankDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;"
     },
     "Jwt": {
       "Key": "YOUR_SECRET_KEY_HERE",
       "Issuer": "YourIssuer",
       "Audience": "YourAudience"
     }
   }
   ```

3. **Apply database migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

   The API will be available at    https://localhost:5001

## API Documentation

Once the application is running in development mode, you can access the API documentation:

- **OpenAPI Documentation**: `https://localhost:5001/openapi/v1.json`
- **Scalar API Reference**: `https://localhost:5001/scalar/v1`


## Author
[l7nny](https://github.com/l7nny)


