using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.dbModels.domain.Website
{
    public class AccessKeyRoleUser 
    {
        public int Id { get; set; }
        #region Forien key

        public bool IsShow { get; set; }
        public bool IsEdit { get; set; }
        public bool IsDelete { get; set; }
        public bool IsAdd { get; set; }

        public int AccessKeyId { get; set; }
        public virtual AccessKey? AccessKey { get; set; }


        [ForeignKey("UserRole")]
        public int? UserRoleId { get; set; }
        [ForeignKey("UserRoleId")]
        public virtual UserRole? UserRole { get; set; }

        [ForeignKey("User")]
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        #endregion
    }
}
