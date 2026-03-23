using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Error
{
    public class LeaveNoAttendanceErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "You must record attendance for the shift starting at 08:00 before requesting a leave."
        };
    }
}
