
namespace SchoolApi.dbModels.domain.schools
{
    public class PeriodDay
    {
        public int Id { get; set; }
        public string? Title{ get; set; }

        public DateTime DateOfClass { get; set; }

        public TimeSpan HourFrom { get; set; }
        public TimeSpan HourTo { get; set; }

        public int PeriodId { get; set; }
        public Period? Period { get; set; }

    }
}
