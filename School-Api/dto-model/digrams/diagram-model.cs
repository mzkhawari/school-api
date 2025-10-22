namespace SchoolApi.dtoModel
{
    public class DiagramModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
        public int All { get; set; }
    }
}