namespace OrderService.Application.Exceptions
{
    public class DatabaseOperationException : Exception
    {
        public DatabaseOperationException(string operation, Exception innerException)
            : base($"Database error during {operation}: {innerException.Message}", innerException)
        {
            Operation = operation;
        }

        public string Operation { get; }
    }
}
