using SchoolApi.dbModels.domain.Website;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.dbModels.domain.schools
{
    public class ClassInfo
    {
        public int Id { get; set; }
        public int Code { get; set; }
        public string? Title{ get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }




        public int PeriodId { get; set; }
        public Period? Period { get; set; }


        /// <summary>
        /// مبصر کلاس
        /// </summary>
        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}
