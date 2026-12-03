using HRSystem.DTO.AttendanceAndLeaveDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Requests
{
    public class LeaveByAdminRequestExample : IExamplesProvider<LeaveByAdminDTO>
    {
        public LeaveByAdminDTO GetExamples()
        {
            return new LeaveByAdminDTO
            {
                EmployeeId = "emp-7721-v4",
                ShiftId = 1,
                LeaveDate = DateTime.Today
            };
        }
    }
}
