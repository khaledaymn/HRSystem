using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Error
{
    public class UpdateBranchNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Message = "Branch with ID 99 not found."
        };
    }
}
