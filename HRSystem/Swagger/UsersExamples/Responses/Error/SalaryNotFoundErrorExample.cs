using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    // 404 Not Found
    public class SalaryNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Success = false, Message = "Employee not found." };
    }
}
