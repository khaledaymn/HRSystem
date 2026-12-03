using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AttendanceAndLeaveExamples.Responses.Success
{
    public class LeaveByAdminSuccessExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Leave recorded successfully";
    }
}
