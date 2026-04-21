using BankApi; // imports AppDbContext from the BankApi namespace
using Microsoft.EntityFrameworkCore; // imports EF Core for database operations
using BankApi.Models; // imports models like User, Transaction etc
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args); // creates the application builder - starting point of the app

builder.Services.AddControllers(); // registers all controllers so ASP.NET can route requests to them

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddHttpClient(); // registers HttpClient for making HTTP requests to external APIs (like currency exchange rates)

builder.Services.AddOpenApi(); // registers the built-in .NET 10 API documentation tool

builder.Services.AddAuthentication("Bearer") // tells the app to use Bearer token authentication
    .AddJwtBearer(options => // configures JWT token validation rules
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true, // verifies the token was issued by our app
            ValidateAudience = true, // verifies the token is meant for our users
            ValidateLifetime = true, // checks the token has not expired
            ValidateIssuerSigningKey = true, // verifies the token signature using our secret key
            ValidIssuer = builder.Configuration["Jwt:Issuer"], // reads issuer from appsettings.json
            ValidAudience = builder.Configuration["Jwt:Audience"], // reads audience from appsettings.json
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)) // reads secret key and converts to bytes
        };
    });

builder.Services.AddDbContext<AppDbContext>(options => // registers AppDbContext so it can be injected into controllers
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // connects to SQL Server using connection string from appsettings.json

var app = builder.Build(); // finalizes all service registrations and builds the app

if (app.Environment.IsDevelopment())// checks if the app is running in development mode
{
    app.MapOpenApi();  // maps the OpenAPI documentation to a route so it can be accessed in the browser
    app.MapScalarApiReference(); // maps the Scalar API reference documentation to a route for easy access to API docs
}
app.UseCors("AllowAll"); // applies the CORS policy defined earlier to allow cross-origin requests from any domain
app.UseHttpsRedirection(); // redirects HTTP requests to HTTPS for secure communication
app.UseAuthentication();//  adds authentication middleware to the request pipeline, which checks for valid JWT tokens on incoming requests and sets the user context accordingly
app.UseAuthorization();// adds authentication and authorization middleware to the request pipeline
app.MapControllers(); // maps controller routes so incoming requests can be handled by the appropriate controller actions
app.Run();// starts the application and listens for incoming HTTP requests