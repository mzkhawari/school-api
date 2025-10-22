using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dbModels.domain.schools
{
    public class StudentClassInfo
    {

        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int ClassInfoId { get; set; }
        public ClassInfo? ClassInfo { get; set; }

    }
}
