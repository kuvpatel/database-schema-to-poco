
namespace Schema_to_POCO.Application.Exceptions
{
    public class ConflictException : Exception
    {
        public ConflictException()
            : base("The request could not be completed because of a conflict.")
        {
        }

        public ConflictException(string message)
            : base(message)
        {
        }
    }
}
