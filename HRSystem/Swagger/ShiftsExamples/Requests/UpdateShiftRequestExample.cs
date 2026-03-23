using HRSystem.DTO.ShiftDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Requests
{
    public class UpdateShiftRequestExample : IExamplesProvider<ShiftDTO>
    {
        public ShiftDTO GetExamples()
        {
            return new ShiftDTO
            {
                Id = 10,
                StartTime = "18:00",
                EndTime = "02:00",  
                EmployeeId = "emp-7721-v4"
            };
        }
    }
}
