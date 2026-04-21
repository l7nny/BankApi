namespace BankApi.DTOs
{
    public class CurrencyExchangeDto
    {
        public string FromCurrency { get; set; }  //     The currency code to convert from (e.g., "USD")
        public string ToCurrency { get; set; }    //     The currency code to convert to (e.g., "EUR")
        public decimal Amount { get; set; }       //     The amount of money to convert
    }

}