using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dbModels.domain.schools
{
    public class ClassTime
    {
        public int Id { get; set; }
        public string? Title{ get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }


        public int ClassInfoId { get; set; }
        public ClassInfo? ClassInfo { get; set; }


        /// <summary>
        /// استاد کلاس
        /// </summary>
        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}
