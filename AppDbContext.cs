// appcontext acts as a bridge between the database and the application
using Microsoft.EntityFrameworkCore;  //importing the Entity Framework Core library for database operations
// EF It's the library that Reads your models Creates database tables from them instead of raw SQL

using BankApi.Models; //importing the models to be used in the context

namespace BankApi
{
    public class AppDbContext : DbContext//AppDBContext inherits from DbContext, which is a class provided by Entity Framework Core to manage database connections and operations
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) //constructor that takes DbContextOptions and passes it to the base class constructor
        {
            //empty constructor body, as the options are handled by the base class
        }

        public DbSet<User> Users { get; set;} //tells EF that we want a Users table in the database based on the User model
        public DbSet<Transaction> Transactions { get; set;} //tells EF that we want a Transactions table in the database based on the Transaction model
        public DbSet<Loan> Loans { get; set;} //tells EF that we want a Loans table in the database based on the Loan model
        public DbSet<LoanPayment> LoanPayments { get; set;} //tells EF that we want a LoanPyments table in the database based on the LoanPyment model
        public DbSet<CurrencyExchange> CurrencyExchanges{ get; set;} //tells EF that we want a CurrencyExchanges table in the database based on the CurrencyExchange model


}

}