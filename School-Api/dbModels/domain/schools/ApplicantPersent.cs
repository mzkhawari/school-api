using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.dbModels.domain.schools
{
    /// <summary>
    /// چدول متقاضی ها
    /// </summary>
    public class ApplicantPersent
    {
        public int Id { get; set; }
        public DateTime DateIn { get; set; }
        public DateTime? DateOut { get; set; }
        public bool ByMother { get; set; }
        public bool ByFather { get; set; }
        public bool ByOther { get; set; }


        public int ApplicantId { get; set; }
        public Applicant? Applicant { get; set; }

    }
}
