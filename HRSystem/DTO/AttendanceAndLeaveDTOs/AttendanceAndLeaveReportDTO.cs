namespace HRSystem.DTO.AttendanceDTOs
{
    public class AttendanceAndLeaveReportDTO
    {
        /// <summary> Optional: Filter by specific Employee GUID. </summary>
        /// <example>user-123-abc</example>
        public string EmployeeId { get; set; }

        /// <summary> Page number for results. Default is 1. </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary> Number of records per page. Default is 10. </summary>
        public int PageSize { get; set; } = 10;

        /// <summary> Type of report: 0 for Daily, 1 for Monthly. </summary>
        public ReportType? ReportType { get; set; }

        /// <summary> Required for Daily reports. </summary>
        public DateTime? DayDate { get; set; }

        /// <summary> Custom range start date. </summary>
        public DateTime? FromDate { get; set; }

        /// <summary> Custom range end date. </summary>
        public DateTime? ToDate { get; set; }

        /// <summary> Month number (1-12) for monthly filtering. </summary>
        public int? Month { get; set; }
    }
    public enum ReportType
    {
        Daily,
        Monthly
    }
}
