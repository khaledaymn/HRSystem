using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Success
{
    public class DeleteBranchSuccessExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Successfully deleted branch";
    }
}
