using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    // 400 Bad Request (Validation)
    public class WorkStatsValidationErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Success = false, Message = "Invalid Type. Must be 'Absent', 'Vacation', 'Overtime', or 'LateHours'." };
    }
}
