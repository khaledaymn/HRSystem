using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Error
{
    public class BranchErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Message = "An error occurred while retrieving branches.",
            Error = "Database connection timed out."
        };
    }
}
