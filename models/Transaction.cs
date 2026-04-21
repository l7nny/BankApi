namespace BankApi.Models
{
    public class Transaction
    {
             public int TransactionId { get; set; } //primary key for the transaction table

               public int UserId {get; set;}  //links transction to a user
               public string Type { get ; set;}  //deposit or withdr
               public decimal Amount { get; set;} //how much money is being transacted
               public  decimal BalanceAfter { get; set;} //balance after the transaction is completed
                public DateTime TranscationDate { get; set;} //when the transaction took place
                public  DateTime CreatedAt { get; set;} //when the transaction record was created
                public User User { get; set;} //navigation property to access user details from transaction




    }





}