using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Error
{
    public class UserNotInRoleErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "User with ID 'user-123' is not in role 'Admin'.",
            Errors = (string[])null
        };
    }
}
