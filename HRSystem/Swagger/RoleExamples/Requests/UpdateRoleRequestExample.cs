using HRSystem.DTO.RoleDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Requests
{
    public class UpdateRoleRequestExample : IExamplesProvider<RoleUpdateDTO>
    {
        public RoleUpdateDTO GetExamples()
        {
            return new RoleUpdateDTO
            {
                RoleId = "e2b1-role-id",
                RoleName = "Super_Admin"
            };
        }
    }
}
