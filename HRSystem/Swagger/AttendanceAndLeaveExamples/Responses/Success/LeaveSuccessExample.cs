using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Success
{
    public class LeaveSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            EmployeeId = "emp-7721-v4",
            Message = "Leave recorded successfully."
        };
    }
}
