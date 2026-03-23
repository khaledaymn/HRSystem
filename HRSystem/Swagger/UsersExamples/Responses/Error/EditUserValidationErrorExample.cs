using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    // 400 Bad Request (Validation)
    public class EditUserValidationErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Success = false, Message = "Invalid user data provided.", Errors = new[] { "The Email field is not a valid e-mail address." } };
    }
}
