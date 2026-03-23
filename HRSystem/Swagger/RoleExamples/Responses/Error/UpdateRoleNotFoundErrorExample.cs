using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Error
{
    public class UpdateRoleNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "No role found with ID e2b1-role-id or error updating role."
        };
    }
}
