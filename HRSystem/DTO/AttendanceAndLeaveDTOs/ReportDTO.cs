namespace HRSystem.DTO.AttendanceDTOs
{
    public class ReportDTO
    {
        /// <summary> The unique Identity GUID of the employee. </summary>
        /// <example>user-7721-abc</example>
        public string EmployeeId { get; set; }

        /// <summary> Full legal name of the employee. </summary>
        /// <example>Ahmed Mohamed</example>
        public string EmployeeName { get; set; }

        /// <summary> The accumulated hours (Overtime or Late) for the specified reporting period. </summary>
        /// <example>15.5</example>
        public double TotalHours { get; set; }
    }
}
