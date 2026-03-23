using HRSystem.DTO.RoleDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Success
{
    public class GetRoleByIdSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Role retrieved successfully.",
            Data = new RoleDTO { Id = "role-123-guid", Name = "Admin" }
        };
    }
}
