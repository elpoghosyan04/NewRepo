using System.ComponentModel.DataAnnotations;

namespace UserManagement.Models
{
    public enum Gender
    {
        Unknown,
        Male,
        Female,
        Other

    }

    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(200)]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$", ErrorMessage = "Email must end with @gmail.com")]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Phone { get; set; }

        public Gender Gender { get; set; } = Gender.Unknown;

        [MaxLength(500)]
        public string? Address { get; set; }
    }
}
