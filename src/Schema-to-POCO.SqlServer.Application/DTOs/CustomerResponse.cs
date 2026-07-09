
namespace Schema_to_POCO.Application.DTOs
{
    public class CustomerResponse
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}
