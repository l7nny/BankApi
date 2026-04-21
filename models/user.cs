//blueprint for the Users table in database. Every property  wrote becomes a column

namespace BankApi.Models
{
    public class User{

        public int UserId { get; set;} //primary key for the user table
        public string FullName { get; set;} //full name of the user
        public string Email { get; set;}//email of the user, should be unique
        public string Password {  get; set;}// hashed password for the user account
        public decimal Balance {get; set;} //current balance of the user account
        public DateTime CreatedAt { get; set;}   ///when the user account was created
        


    }



}