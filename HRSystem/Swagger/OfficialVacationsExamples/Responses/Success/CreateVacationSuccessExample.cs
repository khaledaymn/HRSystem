using HRSystem.DTO.OfficialVacationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Responses.Success
{
    public class CreateVacationSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Official vacation added successfully.",
            Data = new OfficialVacationDTO
            {
                Id = 10,
                VacationName = "Revolution Day",
                VacationDay = "2026/07/23"
            }
        };
    }
}
