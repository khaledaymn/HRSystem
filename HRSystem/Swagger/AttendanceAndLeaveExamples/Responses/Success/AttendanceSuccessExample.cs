using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Success
{
    public class AttendanceSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => "Attendance recorded successfully.";
    }
}
