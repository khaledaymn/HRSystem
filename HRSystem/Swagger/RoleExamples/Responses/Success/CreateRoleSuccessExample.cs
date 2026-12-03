using HRSystem.DTO.RoleDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.RoleExamples.Responses.Success
{
    public class CreateRoleSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Role created successfully.",
            Data = new RoleDTO { Id = "guid-550e8400", Name = "TechnicalLead" }
        };
    }
}
