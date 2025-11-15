using System.ComponentModel.DataAnnotations;

namespace BusinessObjects.Models
{
    public class AccountMember
    {
        [Key]
        public int AccountId { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Password { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? FullName { get; set; }
    }
}
