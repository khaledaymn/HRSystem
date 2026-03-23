using System.ComponentModel.DataAnnotations;
namespace HRSystem.DTO.GeneralSettingsDTOs
{
    public class AddGeneralSettingDTO
    {
        /// <summary> Total annual vacation balance granted to employees. </summary>
        /// <example>21</example>
        public int NumberOfVacationsInYear { get; set; }

        /// <summary> Multiplier rate for calculating Overtime and Late deductions. </summary>
        /// <example>1.5</example>
        public double RateOfExtraAndLateHour { get; set; }

        /// <summary> The standard number of required working hours per day. </summary>
        /// <example>8</example>
        public int NumberOfDayWorkingHours { get; set; }
    }
}
