using HRSystem.DTO.OfficialVacationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Responses.Success
{
    public class UpdateVacationSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Official vacation updated successfully.",
            Data = new OfficialVacationDTO
            {
                Id = 1,
                VacationName = "Eid Al-Adha (Updated)",
                VacationDay = "2026-06-16"
            }
        };
    }
}
