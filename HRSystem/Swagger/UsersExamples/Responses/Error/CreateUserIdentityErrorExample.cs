using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class CreateUserIdentityErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "Failed to create user: Passwords must have at least one non alphanumeric character."
        };
    }
}
