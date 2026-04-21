using System;

namespace BankApi.Models
{
    public class LoanPayment
    {
        public int LoanPaymentId { get; set;} //primary key for the loan payment table
        public int LoanId { get; set;} //links payment to a loan 
        public decimal AmountPaid { get; set; } //how much money is being paid 
        public DateTime CreatedAt { get; set;} //when the payment was made
        public Loan Loan { get; set;} // navigation proprty back to loan




    }

}