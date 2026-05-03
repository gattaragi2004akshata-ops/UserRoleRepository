using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserRoleProject.Model;

namespace UserRoleProject.Model
{
    [Table("tbl_roles")]
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        public string? RoleName { get; set; }

        public ICollection<User>? Users { get; set; }
    }
}