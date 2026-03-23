namespace HRSystem.DTO.AttendanceDTOs
{
    public class AttendanceReportDTO
    {
        /// <summary> Unique Identity GUID of the employee. </summary>
        public string EmployeeId { get; set; }

        /// <summary> Full legal name. </summary>
        public string Name { get; set; }

        /// <summary> Corporate email. </summary>
        public string Email { get; set; }

        /// <summary> Total actual working hours calculated from Attendance/Leave pairs. </summary>
        /// <example>176.5</example>
        public double NumberOfMonthlyWorkingHours { get; set; }

        /// <summary> Total late hours injected from the Lateness Auditor. </summary>
        /// <example>2.25</example>
        public double NumberOfLateHours { get; set; }

        /// <summary> Total count of distinct absent days. </summary>
        /// <example>1</example>
        public double NumberOfAbsentDays { get; set; }

        /// <summary> Total count of distinct approved vacation days. </summary>
        /// <example>2</example>
        public double NumberOfVacationDays { get; set; }

        /// <summary> Total extra hours (Overtime). </summary>
        /// <example>10.0</example>
        public double NumberOfOverTime { get; set; }
    }
}
