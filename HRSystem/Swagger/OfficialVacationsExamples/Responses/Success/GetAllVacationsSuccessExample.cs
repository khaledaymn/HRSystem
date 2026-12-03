using HRSystem.DTO.OfficialVacationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Responses.Success
{
    public class GetAllVacationsSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Official vacations retrieved successfully.",
            Data = new List<OfficialVacationDTO>
        {
            new OfficialVacationDTO { Id = 1, VacationName = "New Year", VacationDay = "2026/01/01" },
            new OfficialVacationDTO { Id = 2, VacationName = "Eid Al-Fitr", VacationDay = "2026/03/30" }
        }
        };
    }
}
