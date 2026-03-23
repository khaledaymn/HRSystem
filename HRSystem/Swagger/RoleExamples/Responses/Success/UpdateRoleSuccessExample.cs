using HRSystem.DTO.RoleDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Success
{
    public class UpdateRoleSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Role updated successfully.",
            Data = new RoleDTO { Id = "e2b1-role-id", Name = "Super_Admin" }
        };
    }
}
