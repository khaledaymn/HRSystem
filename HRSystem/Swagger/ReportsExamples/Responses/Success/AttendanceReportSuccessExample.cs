using HRSystem.DTO.AttendanceDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Success
{
    public class AttendanceReportSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Data = new List<AttendanceReportDTO>
        {
            new AttendanceReportDTO {
                EmployeeId = "emp-v4-99",
                Name = "Maged Ali",
                Email = "maged@company.com",
                NumberOfMonthlyWorkingHours = 180.5,
                NumberOfLateHours = 1.0,
                NumberOfAbsentDays = 0,
                NumberOfVacationDays = 2,
                NumberOfOverTime = 5.5
            }
        }
        };
    }
}
