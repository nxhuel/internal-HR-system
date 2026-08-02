namespace CustomersApi.Entities
{
    public class Customer
    {
        public long Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }

        public string? Phone { get; set; }

        public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
