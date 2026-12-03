using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class BranchEmployeesNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Message = "No employees found for BranchId: 5" };
    }
}
