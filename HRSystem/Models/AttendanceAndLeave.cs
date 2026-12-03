using HRSystem.Extend;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRSystem.Models
{
    public class AttendanceAndLeave
    {
        public int Id { get; set; }
        public DateTime Time { get; set; }
        public double Latitude { get; set; } = default!;
        public double Longitude { get; set; } = default!;
        public string Type { get; set; }
        public string EmployeeId { get; set; }
        public int? ShiftId { get; set; }
        [ForeignKey(nameof(ShiftId))]
        public virtual Shift Shift { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public virtual ApplicationUser Employee { get; set; } = default!;
    }
}
