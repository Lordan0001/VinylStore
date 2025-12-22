namespace ProductService.Application.Exceptions
{
    public class DatabaseOperationException : Exception
    {
        public string Operation { get; }

        public DatabaseOperationException(string operation, Exception innerException)
            : base($"Database error during {operation}: {innerException.Message}", innerException)
        {
            Operation = operation;
        }
    }
}
