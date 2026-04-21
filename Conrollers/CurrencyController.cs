using Microsoft.AspNetCore.Mvc;                 //     Provides attributes and classes for building web APIs (like [ApiController], [Route], etc.)
using BankApi.Models;                     //     Imports models from the BankApi project (User, Transaction, etc.)
using System.Security.Claims;                 //     Provides classes for working with user claims (like getting the user ID from the JWT token)
using Microsoft.EntityFrameworkCore;              //     Gives access to Entity Framework Core features for database operations
using BankApi.DTOs;                       //     Imports DTOs from the BankApi project (TransactionDto, etc.)
using Microsoft.AspNetCore.Authorization;  //     Gives access to authorization features (like the [
using System.Text.Json;   //library for convrting Json string from external API to C# objects

/*create POST api/currency/convert
  user sends From currency ,ToCurrenvcy,    Amount
  backend fetches the exchange rate from an external API 
  saves record  nd returns converted amount to user
    */

namespace BankApi.Controllers
{
    [ApiController] //     Indicates that this class is an API controller
    [Route("api/[controller]")] //     Sets the route for this controller (e.g., api/currency)
    [Authorize] //     Requires JWT authentication 

    public  class CurrencyController : ControllerBase
    {
        private readonly AppDbContext _context; //db access
        private readonly HttpClient _httpClient; //for calling external API
        public CurrencyController(AppDbContext context, IHttpClientFactory httpClientFactory) //constructor with dependency injection of IHttpClientFactory
        {
            _context = context; //assign db context
            _httpClient = httpClientFactory.CreateClient(); //create HttpClient instance from factory

        }

        private async Task<User?> GetCurrentUser() //helper method to get current user from JWT token
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier); //get user ID claim from token
            if (userIdClaim == null) return null; //if no claim, return null

           var userId = int.Parse(userIdClaim.Value); //parse user ID from claim
            return await _context.Users.FindAsync(userId); //fetch user from database


        }

        [HttpPost("convert")] //POST api/currency/convert
        public async Task<IActionResult> ConvertCurrency([FromBody] CurrencyExchangeDto dto) //action method to convert currency, takes a CurrencyExchangeDto as input
        {
            var user = await GetCurrentUser(); //get current user
            if (user == null) return Unauthorized(); //if no user, return unauthorized
            //external API call to get exchange rate
             var url =$"https://api.exchangerate-api.com/v4/latest/{dto.FromCurrency}"; //external API URL with from currency $ means string interpolation to insert the from currency into the URL

            var response = await _httpClient.GetAsync(url); //make GET request to external API
            var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); //parse the JSON response from the API into a JsonDocument for easy access to properties
            var rates = json.RootElement.GetProperty("rates"); //digs JSON to find "rates" property which contains exchange rates
            var rate = rates.GetProperty(dto.ToCurrency).GetDecimal(); //gets the specific exchange rate for the "to" currency and converts it to decimal
            var convertedAmount = Math.Round(dto.Amount * rate, 2); //calculates the converted amount by multiplying the input amount by the exchange rate and rounding to 2 decimal places
            var exchange = new CurrencyExchange  // creates record to dave to db
            {
                UserId = user.UserId,
                FromCurrency = dto.FromCurrency,
                ToCurrency = dto.ToCurrency,
                Amount = dto.Amount,
                ConvertedAmount = convertedAmount,
                ExchangeRate = rate,
                CreatedAt = DateTime.UtcNow,


            };


            _context.CurrencyExchanges.Add(exchange); //adds the new exchange record to the database context
            await _context.SaveChangesAsync(); //saves changes to the database
            return Ok(new { from = dto.FromCurrency, to = dto.ToCurrency, amount = dto.Amount, convertedAmount, rate }); //returns the conversion result to the user in the response
           
        }

       // ExchangeHistory

       [HttpGet("history")] //GET api/currency/history
        public async Task<IActionResult> GetExchangeHistory() //action method to get the current user's currency exchange history
        {
            var user = await GetCurrentUser(); //get current user
            if (user == null) return Unauthorized(); //if no user, return unauthorized

            var history = await _context.CurrencyExchanges
            .Where(e => e.UserId == user.UserId)  // only this users exchanges
            .OrderByDescending(e => e.CreatedAt) // newest first
            .ToListAsync(); //execute query and get list of exchanges
            return Ok(history); //returns the exchange history in the response
        }







    }
}






    
