using HRSystem.DTO.ShiftDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Success
{
    public class GetShiftsSuccessExample : IExamplesProvider<List<ShiftDTO>>
    {
        public List<ShiftDTO> GetExamples()
        {
            return new List<ShiftDTO>
        {
            new ShiftDTO
            {
                Id = 101,
                StartTime = "08:00",
                EndTime = "16:00",
                EmployeeId = "emp-7721-v4"
            },
            new ShiftDTO
            {
                Id = 102,
                StartTime = "22:00",
                EndTime = "06:00",
                EmployeeId = "emp-7721-v4"
            }
        };
        }
    }
}
