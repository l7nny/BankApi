using Microsoft.AspNetCore.Mvc; // gives access to controlleer features like returning HTTP responses
using  Microsoft.EntityFrameworkCore; // gives access to Entity Framework Core features for database 
using Microsoft.IdentityModel.Tokens; // gives access to JWT token classes
using System.IdentityModel.Tokens.Jwt; // gives access to JWT token generator
using System.Security.Claims; // gives access to claims-based identity features
using System.Text; //  converts strings to byte
using  BankApi.Models; // imports the models from the BankApi project, including the User model
using BankApi.DTOs;
using Microsoft.VisualBasic; // imports the DTOs from the BankApi project, including the RegisterDto and LoginDto classes

namespace BankApi.Controllers
{
    [ApiController] // indicates that this class is an API controller
    [Route("api/[controller]")] // sets the route for this controller to "api/auth"
    public class AuthController : ControllerBase //defines the AuthController class that inherits from ControllerBase, which provides basic functionality for handling HTTP requests and responses
    {
        private readonly AppDbContext _context; // declares a private field for the database context
        private readonly IConfiguration _configuration; // declares a variable to access app.settings.json like JWT,Issuer,Audience,

        public AuthController(AppDbContext context, IConfiguration configuration) // constructor that takes the database context and configuration as parameters
        {
            _context = context; // assigns the database context to the private variable
            _configuration = configuration; // assigns the injectd configuration to the privatev variable

        }

        //register a new user
        [HttpPost("register")] // defines a POST endpoint at "api/auth/register"
        public async Task<IActionResult> Register([FromBody] RegisterDto dto) // defines the Register method that takes a RegisterDto object from the request body
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email)) // checks if a user with the same email already exists in the database
            
             return BadRequest("Email already exists."); // returns a 400 Bad Request response if the email is already taken
               
            var user = new User // creates a new User object with the provided email and password
            {
                FullName= dto.FullName,
                Email=dto.Email,
              Password = BCrypt.Net.BCrypt.HashPassword(dto.Password), // hashes the user's password using BCrypt for secure storage in the database 
                Balance =0, // initializes the user's balance to 0
                CreatedAt = DateTime.UtcNow, // sets creation time automatically
               
                
            };

            _context.Users.Add(user); // adds the new user to the database context
            await _context.SaveChangesAsync(); // saves the changes to the database

            return Ok("Registration successful."); // returns a 200 OK response indicating successful registration
            
        }

        //login an existing user
        [HttpPost("login")] // defines a POST endpoint at "api/auth/login"
        public async Task<IActionResult> Login([FromBody] LoginDto dto) // defines the Login method that takes a LoginDto object from the request body
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email); // serches for a user with the provided email in the database, 
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))// checks if the user exists and if the provided password matches the stored hashed password
                return Unauthorized("Credentials"); // returns a 401 Unauthorized response if the credentials are invalid

            var token = GenerateToken(user); // generates a JWT token for the authenticated user
            return Ok(new { Token = token }); // returns a 200 OK response with the generated

        }

        private string GenerateToken(User user) // defines a private method to generate a JWT token for the authenticated user
        {
           
            var claims = new[] // defines the claims to be included in the token, such as the user's email and ID
            {
                new Claim(ClaimTypes.Email, user.Email), //stores the user's email as a claim in the token
              new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()), //stores the user's ID as a claim in the token, which can be used to identify the user in subsequent requests};
            };
          var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])); // creates a symmetric security key using the secret key defined in the appsettings.json file, which is used to sign the token for security
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // creates signing credentials using the symmetric key and the HMAC SHA256 algorithm for signing the token


            var token = new JwtSecurityToken( // crete the actual token
                issuer: _configuration["Jwt:Issuer"], //sets who issued the token
                audience: _configuration["Jwt:Audience"], //sets who token is for
                claims: claims,  //embeds  user info
                expires: DateTime.UtcNow.AddMinutes(20), // sets the token to expire in 20 minutes for security reasons
                signingCredentials: creds //signingg token with our key
            );

            return new JwtSecurityTokenHandler().WriteToken(token); // generates and returns the JWT token as a string that can be sent to the client for authentication in subsequent requests
        }

    
    

    
    }
}
