
namespace Schema_to_POCO.Application.Exceptions
{
    public class ValidationException : Exception
    {
        public IDictionary<string, string[]> Errors { get; }

        public ValidationException()
            : base("One or more validation failures occurred.")
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationException(string message)
            : base(message)
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationException(IDictionary<string, string[]> errors)
            : base("One or more validation failures occurred.")
        {
            Errors = errors;
        }
    }
}


/*
 * throw new ValidationException(new Dictionary<string, string[]>
{
    { "CustomerId", new[] { "Customer does not exist." } },
    { "Items", new[] { "An order must contain at least one item." } }
});
*/