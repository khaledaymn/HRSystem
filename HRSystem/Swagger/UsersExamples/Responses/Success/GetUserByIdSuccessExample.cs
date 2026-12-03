using HRSystem.DTO.AuthenticationDTOs;
using HRSystem.DTO.BranchDTOs;
using HRSystem.DTO.ShiftDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Success
{
    public class GetUserByIdSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "User found",
            Data = new AuthenticationDTO
            {
                Id = "emp-7721-v4",
                Name = "Ahmed Ali",
                Email = "ahmed.ali@hrsystem.com",
                Salary = 12000.0,
                Roles = new[] { "User" },
                Branch = new BranchDTO { Name = "Main Branch", Radius = 500.0 },
                Shift = new List<ShiftDTO> { new ShiftDTO { StartTime = "09:00", EndTime = "17:00" } }
            }
        };
    }
}
