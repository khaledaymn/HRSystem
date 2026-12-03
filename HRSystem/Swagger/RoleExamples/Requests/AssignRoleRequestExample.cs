using HRSystem.DTO.RoleDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Requests
{
    public class AssignRoleRequestExample : IExamplesProvider<UpdateUserRolesDTO>
    {
        public UpdateUserRolesDTO GetExamples()
        {
            return new UpdateUserRolesDTO
            {
                UserId = "emp-uuid-550",
                RoleName = new List<string> { "Admin", "HR_Manager" }
            };
        }
    }
}
