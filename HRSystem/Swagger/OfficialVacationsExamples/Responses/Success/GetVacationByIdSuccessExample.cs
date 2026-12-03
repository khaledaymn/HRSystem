using HRSystem.DTO.OfficialVacationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Responses.Success
{
    public class GetVacationByIdSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Official vacation retrieved successfully.",
            Data = new OfficialVacationDTO
            {
                Id = 10,
                VacationName = "Revolution Day",
                VacationDay = "2026/07/23"
            }
        };
    }
}
