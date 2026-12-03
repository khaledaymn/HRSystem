using HRSystem.DTO.AttendanceDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Requests
{
    public class AbsenceRequestExample : IExamplesProvider<AttendanceAndLeaveReportDTO>
    {
        public AttendanceAndLeaveReportDTO GetExamples() => new AttendanceAndLeaveReportDTO
        {
            EmployeeId = "emp-v4-abc",
            ReportType = ReportType.Monthly,
            Month = 3,
            PageNumber = 1,
            PageSize = 10
        };
    }
}
