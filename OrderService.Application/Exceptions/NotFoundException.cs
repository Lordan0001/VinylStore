namespace OrderService.Application.Exceptions
{
    public class NotFoundException : DomainException
    {
        public string Resource { get; }
        public object? Key { get; }

        public NotFoundException(string resource, object? key = null, string? message = null)
            : base(message ?? $"{resource} was not found.")
        {
            Resource = resource;
            Key = key;
        }
    }
}
