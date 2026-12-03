using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Success
{
    public class UpdateWorkStatsSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Record updated successfully."
        };
    }
}
