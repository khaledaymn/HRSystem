using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Error
{
    public class DeleteRoleServerErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "An error occurred while deleting the role.",
            Error = "Role ID cannot be null or empty."
        };
    }
}
