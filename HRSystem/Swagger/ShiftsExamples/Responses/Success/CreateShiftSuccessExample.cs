using HRSystem.DTO.ShiftDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Success
{
    public class CreateShiftSuccessExample : IExamplesProvider<AddShiftDTO>
    {
        public AddShiftDTO GetExamples()
        {
            return new AddShiftDTO
            {
                StartTime = "22:00",
                EndTime = "06:00",
                EmployeeId = "emp-9921-guid"
            };
        }
    }
}
