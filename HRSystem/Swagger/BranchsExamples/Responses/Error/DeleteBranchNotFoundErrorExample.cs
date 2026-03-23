using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Error
{
    // 404 Not Found
    public class DeleteBranchNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Message = "Branch with ID 10 not found." };
    }

    // 500 Server Error (e.g., ID is negative)
    public class DeleteBranchServerErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Message = "An error occurred while deleting the branch.",
            Error = "Branch ID must be a positive integer."
        };
    }
}
