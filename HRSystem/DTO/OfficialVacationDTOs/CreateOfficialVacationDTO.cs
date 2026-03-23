using System.ComponentModel.DataAnnotations;
namespace HRSystem.DTO.OfficialVacationDTOs
{
    public class CreateOfficialVacationDTO
    {
        /// <summary> The descriptive name of the holiday. </summary>
        /// <example>Eid Al-Fitr</example>
        [Required(ErrorMessage = "Vacation name is required")]
        public string VacationName { get; set; } = default!;

        /// <summary> The date of the holiday. Supported format: YYYY-MM-DD. </summary>
        /// <example>2026-03-30</example>
        [Required(ErrorMessage = "Vacation day is required")]
        public string VacationDay { get; set; }
    }
}
