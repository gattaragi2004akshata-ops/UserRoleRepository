using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UserRoleProject.Model
{
    [Index(nameof(Email), IsUnique = true)]
    [Table("tbl_users")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        [NotMapped]
        public string FullName => FirstName + " " + LastName;

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [RegularExpression(@"^\d{10}$")]
        public string? PhoneNo { get; set; }

        // 🔐 Password
        public string? PasswordHash { get; set; }

        [NotMapped]
        [Compare("PasswordHash")]
        public string? ConfirmPassword { get; set; }

        // 🔗 Role
        public int RoleId { get; set; }
        public Role? Role { get; set; }

        // 🔐 Login Features
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? LastLogin { get; set; }

        public int FailedAttempts { get; set; } = 0;

        public bool IsLocked { get; set; } = false;
    }
}