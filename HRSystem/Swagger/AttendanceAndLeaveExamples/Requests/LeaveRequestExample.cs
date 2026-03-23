using HRSystem.DTO.AttendanceDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Requests
{
    public class LeaveRequestExample : IExamplesProvider<LeaveDTO>
    {
        public LeaveDTO GetExamples()
        {
            return new LeaveDTO
            {
                TimeOfLeave = DateTime.Parse("2025-03-24T17:15:00Z"),
                Latitude = 30.0444,
                Longitude = 31.2357,
                EmployeeId = "emp-7721-v4"
            };
        }
    }
}
