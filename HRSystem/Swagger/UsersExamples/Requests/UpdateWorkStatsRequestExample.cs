using HRSystem.DTO.EmployeeDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Requests
{
    public class UpdateWorkStatsRequestExample : IExamplesProvider<UpdateWorkStatisticsDTO>
    {
        public UpdateWorkStatisticsDTO GetExamples()
        {
            return new UpdateWorkStatisticsDTO
            {
                EmployeeId = "uuid-employee-123",
                Date = new DateTime(2026, 03, 19),
                Type = "Overtime",
                Hours = 3.0
            };
        }
    }
}
