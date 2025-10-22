using SchoolApi.dbModels.domain.Website;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.dbModels.domain.schools
{
    /// <summary>
    /// چدول متقاضی ها
    /// </summary>
    public class Applicant
    {
        public int Id { get; set; }
        public int ApplicantCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? FatherName { get; set; }
        public string? Nationality { get; set; }
        public string? NationalCode { get; set; }
        public string? CellPhone { get; set; }
        public string? CellPhoneEitaa { get; set; }
        public string? BrithDate { get; set; }
        public string? Address { get; set; }
        public string? PicAvatar { get; set; }
        public string? PicAvatarThumb { get; set; }


        /// <summary>
        /// این بخش مرتبط والدین دانش آموز می باشد
        /// </summary>
        public int? UserId { get; set; }
        public User? User { get; set; }


        [NotMapped]
        public string SearchFull { get { return $"{FullName}, {FatherName}, {CellPhone}, {Nationality}, {NationalCode}, {BrithDate}";  
            }
        }

    }
}
