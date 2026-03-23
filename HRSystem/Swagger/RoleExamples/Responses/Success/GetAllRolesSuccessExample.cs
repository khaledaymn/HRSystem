using HRSystem.DTO.RoleDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Success
{
    public class GetAllRolesSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Roles retrieved successfully.",
            Data = new List<RoleDTO>
        {
            new RoleDTO { Id = "6b29-role-id", Name = "Admin" },
            new RoleDTO { Id = "8d31-role-id", Name = "HR_Manager" },
            new RoleDTO { Id = "1f92-role-id", Name = "Employee" }
        }
        };
    }
}
