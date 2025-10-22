
namespace SchoolApi.dbModels.domain.schools
{
    public class PeriodDayDto
    {
        public int Id { get; set; }
        public string? Title{ get; set; }
        public DateTime DateOfClass { get; set; }

        
        
        public string? HourFrom { get; set; }
        public string? HourTo { get; set; }

        public int PeriodId { get; set; }
        public Period? Period { get; set; }

    }
}
