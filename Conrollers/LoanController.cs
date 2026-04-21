using Microsoft.AspNetCore.Mvc;                 //     Provides attributes and classes for building web APIs (like [ApiController], [Route], etc.)
using Microsoft.EntityFrameworkCore;              //     Gives access to Entity Framework Core features for database operations
using Microsoft.AspNetCore.Authorization;            //     Gives access to authorization features (like the [Authorize] attribute)
using BankApi.Models;                         //     Imports models from the BankApi project (User, Transaction, etc.)
using BankApi.DTOs;                           //     Imports DTOs from the BankApi project (Transaction
using System.Security.Claims;                 //     Provides classes for working with user claims (like getting the user ID from the JWT token)

namespace BankApi.Controllers                     //     Declares the namespace for this controller
{
    [ApiController]                             //     Indicates that this class is an API controller
    [Route("api/[controller]")]                 //     Sets the route for this controller (e.g., api/loan)
    [Authorize]                                 //     Requires authentication for all actions in this controller
    public class LoanController : ControllerBase  //     Defines the LoanController class that inherits from ControllerBase
    {
        private readonly AppDbContext _context;   //     Declares a private field for the database context

        public LoanController(AppDbContext context)  //     Constructor that takes the database context as a parameter
        {
            _context = context;                   //     Assigns the passed database context to the private field
        }

        private async Task<User?> GetCurrentUserAsync()  //     Helper method to get the currently authenticated user from the database
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);  //     Gets the user ID claim from the JWT token
            if (userIdClaim == null) return null;  //     If no user ID claim is found, return null

            int userId = int.Parse(userIdClaim.Value);  //     Parses the user ID from the claim
            return await _context.Users.FindAsync(userId);  //     Retrieves the user from the database using the user ID
        }

        [HttpPost("apply")]                      //     Defines an HTTP POST action for applying for a loan (e.g., api/loan/apply)
        public async Task<IActionResult> ApplyForLoan([FromBody] LoanDto loanDto) //     Action method that tapublic async Task<IActionResult> ApplyForLoan([FromBody] LoanDto loanDto)kes a LoanApplicationdto as input
        {
            var user = await GetCurrentUserAsync();  //     Gets the currently authenticated user
            if (user == null) return Unauthorized();  //     If no user is found, return an unauthorized response

            var loan = new Loan  //     Creates a new Loan object using the data from the DTO and the current user
            {
                UserId = user.UserId,
                Amount = loanDto.Amount,
                MonthlyPayment = Math.Round((loanDto.Amount * 1.15m) / loanDto.Months, 2), //  calculates the monthly payment by adding 15% interest to the loan amount and dividing by the number of months, rounding to 2 decimal places
                RemainingBalance = Math.Round(loanDto.Amount * 1.15m, 2), InterestRate = 15, //  fixed interest rate
                Status = "Approved", //  sets the initial status of the loan to "Approved"
                CreatedAt = DateTime.UtcNow
            };

            _context.Loans.Add(loan);  //     Adds the new loan to the database context
            await _context.SaveChangesAsync();  //     Saves the changes to the database

            return Ok(new { Message = "Loan application submitted successfully", LoanId = loan.LoanId });  //     Returns a success response with the new loan ID
        }


        // my loans

      [HttpGet("my loan (s)")] //  Get api/loan/my-loans
        public async Task<IActionResult> GetMyLoans()  //     Action method to get the current user's loans
        {
            var user = await GetCurrentUserAsync();  //     Gets the currently authenticated user
            if (user == null) return Unauthorized();  //     If no user is found, return an unauthorized response

            var loans = await _context.Loans.Where(l => l.UserId == user.UserId).ToListAsync();  //     Retrieves the loans for the current user from the database

            return Ok(loans);  //     Returns the list of loans in the response
        }

        //Loan repayment
        [HttpPost("repay/{loanId}")]  //  Post api/loan/repay/{loanId}
        public async Task<IActionResult> RepayLoan(int loanId, [FromBody] TransactionDto dto)  //     Action method to repay a loan, takes the loan ID from the route and a LoanRepaymentdto from the request body
        {
            var user = await GetCurrentUserAsync();  //     Gets the currently authenticated user
            if (user == null) return Unauthorized();  //     If no user is found, return an unauthorized response

            var loan = await _context.Loans.FindAsync(loanId);  //     Retrieves the loan from the database using the loan ID
            if (loan == null || loan.UserId != user.UserId) return NotFound();  //     If the loan is not found or does not belong to the current user, return a not found response

            if(loan.Status != "Approved") return BadRequest(new { Message = "Loan is not active" });  //     If the loan is not active, return a bad request response
            if(dto.Amount> user.Balance) return BadRequest("Insufficent funds");  //     If the repayment amount is greater than the user's balance, return a bad request response
            user.Balance -= dto.Amount;  //     Deducts the repayment amount from the user's balance
            loan.RemainingBalance -= dto.Amount;  //     Deducts the repayment amount from the loan's remaining balance

            if (loan.RemainingBalance <= 0)  //     If the remaining balance is less than or equal to zero, mark the loan as paid off
            {
                loan.Status = "Fully Paid";  //     Updates the loan status to "Fully Paid"
                loan.RemainingBalance = 0;  //     Sets the remaining balance to zero
            }


            var payment = new LoanPayment  //     Creates a new LoanPayment record for this repayment
            {
                LoanId = loan.LoanId,
                AmountPaid = dto.Amount,
                CreatedAt = DateTime.UtcNow
            };

            _context.LoanPayments.Add(payment);  //     Adds the new payment to the database context
            await _context.SaveChangesAsync();  //     Saves the changes to the database

            return Ok(new { Message = "Loan repayment successful", RemainingBalance = loan.RemainingBalance });  //     Returns a success response with the updated remaining balance
        }



      




}


}