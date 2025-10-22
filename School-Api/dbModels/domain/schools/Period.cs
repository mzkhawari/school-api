using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dbModels.domain.schools
{
    public class Period
    {
        public int Id { get; set; }
        public string? Title{ get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }


        public bool IsSunday { get; set; }
        public bool IsSatarday { get; set; }
        public bool IsMonday { get; set; }
        public bool IsTueday { get; set; }
        public bool IsWedsday { get; set; }
        public bool IsThursday { get; set; }
        public bool IsFirday { get; set; }

    }
}
