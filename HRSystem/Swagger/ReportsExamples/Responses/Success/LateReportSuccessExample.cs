using HRSystem.DTO.AttendanceDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Success
{
    public class LateReportSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Data = new List<ReportDTO>
            {
                new ReportDTO { EmployeeId = "uuid-101", EmployeeName = "Maged Ali", TotalHours = 3.5 },
                new ReportDTO { EmployeeId = "uuid-102", EmployeeName = "Sami Yusuf", TotalHours = 1.2 }
            }
        };
    }
}
