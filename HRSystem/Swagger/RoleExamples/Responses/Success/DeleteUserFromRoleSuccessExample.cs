using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Success
{
    public class DeleteUserFromRoleSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "User with ID 'user-123' removed from role 'Editor' successfully."
        };
    }
}
