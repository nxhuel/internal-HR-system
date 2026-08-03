using System.ComponentModel.DataAnnotations;

namespace CustomersApi.DTOs
{
    public class CustomerRequest
    {
        [Required]
        [StringLength(100)]
        public String FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public String LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }
    }
}
