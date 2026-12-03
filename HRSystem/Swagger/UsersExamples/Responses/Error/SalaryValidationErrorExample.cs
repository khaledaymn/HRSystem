using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    // 400 Bad Request
    public class SalaryValidationErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Success = false, Message = "Net salary cannot be negative." };
    }
}
