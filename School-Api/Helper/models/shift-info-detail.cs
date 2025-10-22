namespace SchoolApi.Helper.Models
{
    public class ShiftInfoModel
    {
        public int Id { get; set; }
        public string? OpenShiftDate { get; set; }
        public string? CloseShiftDate { get; set; }
        public string? OpenShift { get; set; }
        public string? CloseShift { get; set; }
        public string? Description { get; set; }
        public string? FullName { get; set; }
    }
}