using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class CreateUserValidationErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "Invalid user data provided.",
            Errors = new[] {
            "Password must be at least 8 characters.",
            "Invalid email format."
        }
        };
    }
}
