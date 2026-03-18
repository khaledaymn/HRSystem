namespace HRSystem.Models
{
    public class Shift
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public virtual List<AttendanceAndLeave> AttendanceAndLeaves { get; set; }
    }
}
