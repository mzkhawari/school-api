using SchoolApi.dbModel.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.dbModels.domain.Website
{
    public class User : BaseEntityField
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? PicUrlAvatar { get; set; }
        public int RefreshTokenLifeTime { get; set; }
        [Display(Name = "نام کاربری", Description = "جهت ورود به برنامه تحت وب"), MaxLength(20)]
        public required string UserName { get; set; }
        public string? Password { get; set; }
        [MaxLength(200)]
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }
        public bool IsResetPassword { get; set; } = false;
        
        //public int? AccCodeId { get; set; }

        [NotMapped]
        public string FullName { get { return $"{FirstName} {LastName}"; } }

        public int? UserRoleId { get; set; }
        public UserRole? UserRole { get; set; }

        // public int? BranchId { get; set; }
        // public Branch? Branch { get; set; }




    }
}
