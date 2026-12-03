using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Error
{
    public class AttendanceLocationErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "Employee is not within the branch's designated area."
        };
    }
}
