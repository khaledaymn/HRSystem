using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Success
{
    public class AssignRoleSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "User with ID 'emp-uuid-550' added to roles 'Admin, HR_Manager' successfully."
        };
    }
}
