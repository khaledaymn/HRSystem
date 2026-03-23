using HRSystem.DTO.AttendanceDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Requests
{
    public class AttendanceLeaveRequestExample : IExamplesProvider<AttendanceAndLeaveReportDTO>
    {
        public AttendanceAndLeaveReportDTO GetExamples()
        {
            return new AttendanceAndLeaveReportDTO
            {
                EmployeeId = "emp-7721",
                PageNumber = 1,
                PageSize = 10,
                ReportType = ReportType.Monthly,
                Month = 3,
                FromDate = new DateTime(2026, 03, 01),
                ToDate = new DateTime(2026, 03, 31)
            };
        }
    }
}
