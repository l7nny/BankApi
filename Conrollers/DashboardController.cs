using Microsoft.AspNetCore.Mvc;          //     Gives access to ASP.NET Core MVC features for building web APIs
using System.Security.Claims;             //     Gives access to claims-based identity features (reading JWT token data)
using BankApi.Models;                     //     Imports models from the BankApi project (User, Transaction, etc.)
using Microsoft.EntityFrameworkCore;      //     Gives access to Entity Framework Core features for database operations
using BankApi.DTOs;                       //     Imports DTOs from the BankApi project (TransactionDto, etc.)
using Microsoft.AspNetCore.Authorization;  //     Gives access to authorization features (like the [Authorize] attribute)                   

namespace BankApi.Controllers             //     Declares the namespace for this controller
{
    [ApiController]                        //     Marks this class as an API controller (enables automatic model validation, etc.)
    [Route("api/[controller]")]            //     Sets the base route to "api/dashboard" ([controller] is replaced by "Dashboard")
    [Authorize]                            //     Requires a valid JWT token for ALL endpoints in this controller
    public class DashboardController : ControllerBase  //     Inherits from ControllerBase which provides HTTP response helpers (Ok, NotFound, etc.)
    {
        private readonly AppDbContext _context;  //    Declares a private field to hold the database context

        public DashboardController(AppDbContext context)  //   Constructor — ASP.NET injects the database context here automatically (Dependency Injection)
        {
            _context = context;  //    Assigns the injected context to the private field so all methods can use it
        }

        // =====================================================================
        // GET api/dashboard/profile
        // Returns the authenticated user's profile data
     
        [HttpGet("profile")]  //    Maps this method to GET requests at "api/dashboard/profile"
        public async Task<IActionResult> GetProfile()  //    Async method returning an HTTP response
        {
            //    Reads the "NameIdentifier" claim from the JWT token — this is the user's ID stored during login
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //   32: If the claim is missing, the token is invalid or malformed
            if (userIdClaim == null)
                return Unauthorized("User ID claim missing.");  //   3 Returns HTTP 40

            var userId = int.Parse(userIdClaim);  //    Converts the claim string to an integer (FindFirstValue returns a string directly)
            var user = await _context.Users.FindAsync(userId);  //   3 Looks up the user in the database by their ID

            //   3 If no user was found with that ID, return 404
            if (user == null)
                return NotFound("User not found.");  //    Returns HTTP 404

            //   4 Returns HTTP 200 with the user's safe profile data (password is NOT included)
            return Ok(new { user.UserId, user.FullName, user.Email, user.Balance, user.CreatedAt });
        }

        // =====================================================================
        // POST api/dashboard/deposit
        // Adds money to the authenticated user's balance
        // =====================================================================
        [HttpPost("deposit")]  //    Maps this method to POST requests at "api/dashboard/deposit"
        public async Task<IActionResult> Deposit([FromBody] TransactionDto dto)  //   [FromBody] reads the JSON request body into a TransactionDto object
        {
           
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //    If the claim is missing, the token is invalid or malformed
            if (userIdClaim == null)
                return Unauthorized("User ID claim missing.");  //    Returns HTTP 40

            //   5 FIX — Use .Value to extract the string from the Claim object before parsing
            var userId = int.Parse(userIdClaim.Value);
            var user = await _context.Users.FindAsync(userId);  //    Looks up the user in the database

            //   6 If no user was found, return 404
            if (user == null)
                return NotFound("User not found.");  //   62: Returns HTTP 404

            //   6 FIX — Added validation (was missing from original Deposit, exists in Withdraw)
            if (dto.Amount <= 0)
                return BadRequest("Amount must be greater than zero.");  //    Returns HTTP 400

            user.Balance += dto.Amount;  //    Adds the deposit amount to the user's current balance

            var transaction = new Transaction  //    Creates a new Transaction record to save to the database
            {
                UserId = userId,              //   7 Links this transaction to the authenticated user
                Amount = dto.Amount,          //   72: Stores the deposited amount
                Type = "Deposit",             //   7 Labels the transaction type as "Deposit"
                CreatedAt = DateTime.UtcNow,  //   7 Records the current time in UTC (always use UTC for consistency)
                BalanceAfter = user.Balance   //    Records what the balance looks like AFTER this deposit
            };

            //    FIX — Changed "Transaction" (wrong, uppercase) to "transaction" (correct, lowercase variable name)
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();  //   7 Commits both the balance update and the new transaction record to the database

            //   Returns HTTP 200 with the updated user profile
            return Ok(new { user.UserId, user.FullName, user.Email, user.Balance, user.CreatedAt });
        }

        // =====================================================================
        // POST api/dashboard/withdraw
        // Deducts money from the authenticated user's balance
        // =====================================================================
        [HttpPost("withdraw")]  //   8 Maps this method to POST requests at "api/dashboard/withdraw"
        public async Task<IActionResult> Withdraw([FromBody] TransactionDto dto)  //    [FromBody] reads the JSON request body into a TransactionDto object
        {
            //   9 FIX — Use FindFirst() which returns a Claim object (not a plain string)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //   9 If the claim is missing, the token is invalid or malformed
            if (userIdClaim == null)
                return Unauthorized("User ID claim missing.");  //    Returns HTTP 40

            //    FIX — Use .Value to extract the string from the Claim object before parsing
            var userId = int.Parse(userIdClaim.Value);
            var user = await _context.Users.FindAsync(userId);  //   9 Looks up the user in the database

            //    If no user was found, return 404
            if (user == null)
                return NotFound("User not found.");  //   0 Returns HTTP 404

            //   0 Validates that the withdrawal amount is a positive number
            if (dto.Amount <= 0)
                return BadRequest("Amount must be greater than zero.");  //   0 Returns HTTP 400

            //    Checks that the user actually has enough balance to cover the withdrawal
            if (user.Balance < dto.Amount)
                return BadRequest("Insufficient funds.");  //    Returns HTTP 400

            user.Balance -= dto.Amount;  //    Deducts the withdrawal amount from the user's current balance

            var transaction = new Transaction  //    Creates a new Transaction record to save to the database
            {
                UserId = userId,              //    Links this transaction to the authenticated user
                Amount = dto.Amount,          //    Stores the withdrawn amount
                Type = "Withdrawal",          //    Labels the transaction type as "Withdrawal"
                CreatedAt = DateTime.UtcNow,  //    Records the current time in UTC
                BalanceAfter = user.Balance   //    Records what the balance looks like AFTER this withdrawal
            };

            //    FIX — Changed "Transaction" (wrong, uppercase) to "transaction" (correct, lowercase variable name)
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();  //    Commits both the balance update and the new transaction record to the database

            //   22: FIX — Added missing return statement (original had no return after saving)
            return Ok(new { user.UserId, user.FullName, user.Email, user.Balance, user.CreatedAt });
        }

        // =====================================================================
        // GET api/dashboard/transactions
        // Returns the authenticated user's full transaction history
        // =====================================================================
        [HttpGet("transactions")]  //    Maps this method to GET requests at "api/dashboard/transactions"
        public async Task<IActionResult> GetTransactions()  //   3 FIX — Removed the semicolon that was incorrectly ending the method signature
        {
            //   3 FIX — Replaced non-existent GetCurrentUser() helper with the same claim pattern used above
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            //    If the claim is missing, the token is invalid or malformed
            if (userIdClaim == null)
                return Unauthorized("User ID claim missing.");  //    Returns HTTP 400

            
            var userId = int.Parse(userIdClaim.Value);
            var user = await _context.Users.FindAsync(userId);  //    Looks up the user in the database

            //   42: If no user was found, return 404
            if (user == null)
                return NotFound("User not found.");  //   4 Returns HTTP 404

            var transactions = await _context.Transactions  //    Starts a database query on the Transactions table
                .Where(t => t.UserId == userId)             //    Filters to only this user's transactions
                .OrderByDescending(t => t.CreatedAt)        //    Sorts newest transactions first
                .ToListAsync();                             //   4 Executes the query and returns results as a List

            return Ok(transactions);  //   Returns HTTP 200 with the list of transactions
        }
    }
}