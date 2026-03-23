using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Error
{
    public class LeaveAdminInvalidEmployeeErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "Employee does not exist or is not assigned to this shift."
        };
    }
}
