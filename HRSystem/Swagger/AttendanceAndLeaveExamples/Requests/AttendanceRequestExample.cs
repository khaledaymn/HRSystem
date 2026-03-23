using HRSystem.DTO.AttendanceDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Requests
{
    namespace HRSystem.SwaggerExamples.Attendance
    {
        public class AttendanceRequestExample : IExamplesProvider<AttendanceDTO>
        {
            public AttendanceDTO GetExamples()
            {
                return new AttendanceDTO
                {
                    TimeOfAttend = DateTime.Parse("2025-03-24T08:45:00Z"),
                    Latitude = 30.0444,
                    Longitude = 31.2357,
                    EmployeeId = "emp-7721-v4"
                };
            }
        }
    }
}
