using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Error
{
    public class DeleteRoleNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "No role found with ID role-uuid-999 or error deleting role."
        };
    }
}
