using HRSystem.DTO.AttendanceDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Success
{
    public class OvertimeReportSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Data = new List<ReportDTO>
        {
            new ReportDTO { EmployeeId = "uuid-1", EmployeeName = "John Doe", TotalHours = 12.5 },
            new ReportDTO { EmployeeId = "uuid-2", EmployeeName = "Jane Smith", TotalHours = 8.0 }
        }
        };
    }
}
