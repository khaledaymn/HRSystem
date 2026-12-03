using HRSystem.DTO.GeneralSettingsDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.GeneralSettingsExamples.Responses.Success
{
    public class GetSettingsSuccessExample : IExamplesProvider<AddGeneralSettingDTO>
    {
        public AddGeneralSettingDTO GetExamples() => new AddGeneralSettingDTO
        {
            NumberOfVacationsInYear = 21,
            RateOfExtraAndLateHour = 1.5,
            NumberOfDayWorkingHours = 8
        };
    }
}
