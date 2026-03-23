using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Responses.Error
{
    public class CheckVacationSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "Date 2026-03-20 is an official vacation.",
            Data = new
            {
                Date = "2026-03-20",
                IsVacation = true
            }
        };
    }
}
