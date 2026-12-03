using HRSystem.DTO.EmployeeDTOs;
using HRSystem.DTO.ReportDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Success
{
    public class AbsenceReportSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Data = new List<AbsenceReportDTO>
            {
                new AbsenceReportDTO {
                    EmployeeName = "Maged Ali",
                    Email = "maged@company.com",
                    Data = new List<EmployeeDetailsDTO> {
                        new EmployeeDetailsDTO { Date = "2026-03-01", Hours = 8.0 },
                        new EmployeeDetailsDTO { Date = "2026-03-15", Hours = 4.0 }
                    }
                }
            }
        };
    }
}
