using HRSystem.DTO.AttendanceDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Success
{
    public class AttendanceLeaveReportSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Data = new List<AttendanceLeaveReportDTO>
        {
            new AttendanceLeaveReportDTO {
                EmployeeName = "Ahmed Ali",
                Email = "ahmed.ali@company.com",
                Date = DateTime.Now.Date,
                TimeOfAttend = "08:15 AM",
                TimeOfLeave = "04:30 PM",
                BranchName = "Cairo Main",
                NumberOfOverTime = 2.0,
                NumberOfLateHour = 0.0
            }
        }
        };
    }
}
