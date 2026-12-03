using HRSystem.DTO.ShiftDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Requests
{
    public class DeleteShiftRequestExample : IExamplesProvider<DeleteShiftDTO>
    {
        public DeleteShiftDTO GetExamples()
        {
            return new DeleteShiftDTO
            {
                ShiftId = 12,
                EmployeeId = "emp-9912-guid"
            };
        }
    }
}
