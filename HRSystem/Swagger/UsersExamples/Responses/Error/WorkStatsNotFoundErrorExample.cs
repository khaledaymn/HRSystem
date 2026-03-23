using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    // 404 Not Found (Record does not exist)
    public class WorkStatsNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Success = false, Message = "Record not found." };
    }
}
