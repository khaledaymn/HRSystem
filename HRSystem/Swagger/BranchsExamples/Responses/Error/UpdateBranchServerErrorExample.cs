using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Error
{
    public class UpdateBranchServerErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Message = "An error occurred while updating the branch.",
            Error = "Branch ID must be a positive integer." // أو رسالة الـ Exception
        };
    }
}
