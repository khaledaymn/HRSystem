using HRSystem.DTO.ShiftDTOs;
using System.Diagnostics.CodeAnalysis;

namespace HRSystem.DTO.AttendanceDTOs
{
    public class AttendanceLeaveReportDTO 
    {
        public string? EmployeeName { get; set; }
        public string? Email { get; set; }
        public DateTime? Date { get; set; }
        public string? TimeOfAttend { get; set; }
        public string? TimeOfLeave { get; set; }
        public string? BranchName { get; set; }
        public double? NumberOfOverTime { get; set; }
        public double? NumberOfLateHour { get; set; }
    }
    public class AttendanceLeaveReportDTOComparer: IEqualityComparer<AttendanceLeaveReportDTO>
    {
        public bool Equals(AttendanceLeaveReportDTO? x, AttendanceLeaveReportDTO? y)
        {
            if (x == null || y == null) return false;
            return x.TimeOfAttend == y.TimeOfAttend &&
                   x.TimeOfLeave == y.TimeOfLeave;
        }

        public int GetHashCode([DisallowNull] AttendanceLeaveReportDTO obj)
        {

            unchecked // Use unchecked to handle arithmetic overflow
            {
                int hash = 17; // Prime number as initial value
                hash = (hash * 23) + (obj.TimeOfAttend?.GetHashCode() ?? 0); // Multiply by another prime
                hash = (hash * 23) + (obj.TimeOfLeave?.GetHashCode() ?? 0);
                return hash;
            }
        }
    }
}
