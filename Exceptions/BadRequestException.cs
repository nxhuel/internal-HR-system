namespace CustomersApi.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message)
        {

        } // para reglas de negocio
    }
}
