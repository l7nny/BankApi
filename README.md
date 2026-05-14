# BankApi

A modern REST API for banking operations built with ASP.NET Core and SQL Server.

## Overview

BankApi is a comprehensive banking application that provides a secure, scalable backend for managing user accounts, transactions, and financial operations. The API implements modern security practices including JWT authentication and CORS support.

## Tech Stack

- **Framework**: ASP.NET Core (.NET 10)
- **Database**: SQL Server with Entity Framework Core ORM
- **Authentication**: JWT (JSON Web Tokens) with Bearer tokens
- **Documentation**: OpenAPI/Scalar API Reference
- **Language**: C#

## Features

- 🔐 **JWT Authentication**: Secure Bearer token-based authentication
- 💳 **Account Management**: User account creation and management
- 💰 **Transaction Processing**: Record and manage financial transactions
- 🌍 **CORS Support**: Cross-origin request handling for frontend integration
- 📚 **API Documentation**: Built-in OpenAPI and Scalar API reference
- 🔄 **External API Integration**: HttpClient support for third-party services (e.g., currency exchange rates)
- 🗄️ **Database Migrations**: Entity Framework Core migrations for schema versioning

## Project Structure

```
BankApi/
├── Controllers/          # API endpoint handlers
├── Models/              # Entity models (User, Transaction, etc.)
├── DTOs/               # Data Transfer Objects for API requests/responses
├── Migrations/         # Database migration files
├── Properties/         # Project properties and configuration
├── AppDbContext.cs     # Entity Framework database context
├── Program.cs          # Application startup configuration
├── appsettings.Development.json  # Development configuration
├── BankApi.csproj      # Project file
├── BankApi.sln         # Solution file
└── BankApi.http        # HTTP request testing file
```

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

   The API will be available at `https://localhost:5001`

## API Documentation

Once the application is running in development mode, you can access the API documentation:

- **OpenAPI Documentation**: `https://localhost:5001/openapi/v1.json`
- **Scalar API Reference**: `https://localhost:5001/scalar/v1`

## Authentication

The API uses JWT Bearer tokens for authentication. To authenticate:

1. Obtain a JWT token from the login endpoint
2. Include the token in subsequent requests using the `Authorization` header:
   ```
   Authorization: Bearer YOUR_JWT_TOKEN
   ```

## Testing

Use the included `BankApi.http` file to test API endpoints with REST client extensions (e.g., REST Client for VS Code, Postman).

## Security Features

- ✅ JWT token validation with expiration checks
- ✅ HTTPS enforcement
- ✅ Issuer and audience validation
- ✅ Cryptographic signature verification
- ✅ CORS policy for controlled cross-origin access

## License

This project is open source and available under the MIT License.

## Contributing

Contributions are welcome! Please feel free to submit a pull request.

## Author

[l7nny](https://github.com/l7nny)

---

For questions or issues, please open an [issue](https://github.com/l7nny/BankApi/issues) on GitHub.
