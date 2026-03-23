using HRSystem.DTO.ShiftDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Success
{
    public class GetShiftByIdSuccessExample : IExamplesProvider<ShiftDTO>
    {
        public ShiftDTO GetExamples()
        {
            return new ShiftDTO
            {
                Id = 15,
                StartTime = "22:00",
                EndTime = "06:00",
                EmployeeId = "emp-7721-v4"
            };
        }
    }
}
