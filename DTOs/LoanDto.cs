namespace BankApi.DTOs
{
    public class LoanDto
    {
        public decimal Amount { get; set; }  //     The amount of the loan being applied for
        public int Months { get; set; }      //     The number of months over which the loan will be repaid
    }
}