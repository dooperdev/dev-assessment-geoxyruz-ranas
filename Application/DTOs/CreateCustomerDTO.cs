using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class CreateCustomerDTO
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(\+?63|0)9\d{9}$",
            ErrorMessage = "Phone number must be a valid PH mobile number (+63/09).")]
        public string PhoneNumber { get; set; } = string.Empty;

        public string? Signature { get; set; }
    }
}
