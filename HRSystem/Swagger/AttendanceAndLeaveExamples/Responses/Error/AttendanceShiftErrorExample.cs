using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Error
{
    public class AttendanceShiftErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "Attendance must be recorded between 30 minutes before the shift starts and 1 hour before the shift ends."
        };
    }
}
