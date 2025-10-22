using System.ComponentModel.DataAnnotations.Schema;
using SchoolApi.dbModels.domain.msp;

namespace SchoolApi.dbModels.domain.Website
{
    public class AccessKeyBranch 
    {
        public int Id { get; set; }

        public int BranchId { get; set; }
        public virtual Branch? Branch { get; set; }


        [ForeignKey("UserRole")]
        public int? UserRoleId { get; set; }
        [ForeignKey("UserRoleId")]
        public virtual UserRole? UserRole { get; set; }

        [ForeignKey("User")]
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

    }
}
