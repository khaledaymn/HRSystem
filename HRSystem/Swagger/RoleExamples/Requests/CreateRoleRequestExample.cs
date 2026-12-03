using HRSystem.DTO.RoleDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Requests
{
    public class CreateRoleRequestExample : IExamplesProvider<RoleCreateDTO>
    {
        public RoleCreateDTO GetExamples()
        {
            return new RoleCreateDTO { RoleName = "TechnicalLead" };
        }
    }
}
