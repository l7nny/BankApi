using System.Runtime.CompilerServices;

namespace BankApi.Models
{
    public class Loan
    {
        public int LoanId { get; set;} //primary key for the loan table
        public int UserId { get; set;} //links loan to a user   
        public decimal Amount { get; set;} //how much money is being loaned
        public decimal InterestRate { get; set;} //interest rate for the loan
        public decimal MonthlyPayment { get; set;} //amount to be paid monthly
        public decimal RemainingBalance { get; set;} //remaining balance of the loan
        public String Status { get; set;} // approved, pending, rejected
        public DateTime CreatedAt { get; set;} //when the loan application was created
        public User User { get; set;} //navigation property to access user details from loan




    }

}