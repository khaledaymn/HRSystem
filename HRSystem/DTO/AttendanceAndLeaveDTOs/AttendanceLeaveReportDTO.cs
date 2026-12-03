using HRSystem.DTO.ShiftDTOs;
using System.Diagnostics.CodeAnalysis;

namespace HRSystem.DTO.AttendanceDTOs
{
    public class AttendanceLeaveReportDTO 
    {
        /// <summary> Full name of the employee. </summary>
        /// <example>Ahmed Ali</example>
        public string? EmployeeName { get; set; }

        /// <summary> Employee's corporate email address. </summary>
        /// <example>ahmed.ali@company.com</example>
        public string? Email { get; set; }

        /// <summary> The calendar date of the record. </summary>
        /// <example>2026-03-19</example>
        public DateTime? Date { get; set; }

        /// <summary> Formatted check-in time (HH:mm tt). Returns "لم يتم التسجيل" if missing. </summary>
        /// <example>08:15 AM</example>
        public string? TimeOfAttend { get; set; }

        /// <summary> Formatted check-out time (HH:mm tt). Returns "لم يتم التسجيل" if missing. </summary>
        /// <example>04:30 PM</example>
        public string? TimeOfLeave { get; set; }

        /// <summary> The name of the branch where the employee is assigned. </summary>
        /// <example>Cairo Main Branch</example>
        public string? BranchName { get; set; }

        /// <summary> Total overtime hours calculated for this specific day. </summary>
        /// <example>1.5</example>
        public double? NumberOfOverTime { get; set; }

        /// <summary> Total lateness hours calculated for this specific day. </summary>
        /// <example>0.0</example>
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
