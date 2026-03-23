using HRSystem.DTO.AuthenticationDTOs;
using HRSystem.DTO.BranchDTOs;
using HRSystem.DTO.ShiftDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Success
{
    public class GetBranchEmployeesSuccessExample : IExamplesProvider<List<AuthenticationDTO>>
    {
        public List<AuthenticationDTO> GetExamples()
        {
            return new List<AuthenticationDTO>
        {
            new AuthenticationDTO
            {
                Id = "emp-101",
                Name = "Ahmed Mohamed",
                Email = "ahmed@hrsystem.com",
                Branch = new BranchDTO { Id = 5, Name = "Alexandria Branch" },
                Shift = new List<ShiftDTO> { new ShiftDTO { StartTime = "08:00", EndTime = "16:00" } }
            }
        };
        }
    }
}
