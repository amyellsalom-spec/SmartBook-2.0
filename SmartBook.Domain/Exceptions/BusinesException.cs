namespace SmartBook.Domain.Exceptions
{
    public class BusinesException : Exception
    {
        public string Code { get; }

        public BusinesException(string message, string code = "BUSINESS_ERROR") : base(message)
        {
            Code = code;
        }
    }
}