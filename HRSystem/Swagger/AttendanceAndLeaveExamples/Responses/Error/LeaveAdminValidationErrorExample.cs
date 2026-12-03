using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Error
{
    public class LeaveAdminValidationErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "Invalid input data.",
            Errors = new List<string> { "The ShiftId field is required.", "Invalid Date Format" }
        };
    }
}
