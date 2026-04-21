namespace BankApi.Models
{
    public class CurrencyExchange
    {
        public int CurrencyExchangeId { get; set;} //primary key for the currency exchange table
        public int UserId { get; set;} //links currency exchange to a user
        public string FromCurrency { get; set;} //currency being exchanged from
        public string ToCurrency { get; set;} //currency being exchanged to
        public decimal Amount { get; set;} //amount being exchanged

        public decimal ConvertedAmount { get; set; } // 
        public decimal ExchangeRate { get; set;} //exchange rate at the time of transaction
        public DateTime CreatedAt { get; set;} //when the currency exchange took place
        public User User { get; set;} //navigation property to access user details from currency exchange

    }
}