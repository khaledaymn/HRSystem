using HRSystem.DTO.OfficialVacationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Requests
{
    public class CreateVacationRequestExample : IExamplesProvider<CreateOfficialVacationDTO>
    {
        public CreateOfficialVacationDTO GetExamples() => new CreateOfficialVacationDTO
        {
            VacationName = "Revolution Day",
            VacationDay = "2026-07-23"
        };
    }
}
