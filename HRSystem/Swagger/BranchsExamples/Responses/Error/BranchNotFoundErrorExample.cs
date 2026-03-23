using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Error
{
    public class BranchNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Message = "Branch with ID 10 not found."
        };
    }
}
