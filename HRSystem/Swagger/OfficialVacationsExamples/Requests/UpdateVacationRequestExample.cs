using HRSystem.DTO.OfficialVacationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Requests
{
    public class UpdateVacationRequestExample : IExamplesProvider<OfficialVacationDTO>
    {
        public OfficialVacationDTO GetExamples()
        {
            return new OfficialVacationDTO
            {
                Id = 1,
                VacationName = "Labor Day (Updated)",
                VacationDay = "2026-05-01"
            };
        }
    }
}
