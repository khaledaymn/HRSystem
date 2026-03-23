using HRSystem.DTO.AttendanceDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Requests
{
    public class ReportParamRequestExample : IExamplesProvider<ParamDTO>
    {
        public ParamDTO GetExamples()
        {
            return new ParamDTO
            {
                PageNumber = 1,
                PageSize = 25,
                Year = 2025,
                Month = 3 
            };
        }
    }
}
