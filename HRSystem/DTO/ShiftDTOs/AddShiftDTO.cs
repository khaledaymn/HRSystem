using System.ComponentModel.DataAnnotations;

namespace HRSystem.DTO.ShiftDTOs
{
    public class AddShiftDTO
    {
        /// <summary> Shift start time in 24-hour format (H:mm). </summary>
        /// <example>09:00</example>
        [Required]
        public string StartTime { get; set; }

        /// <summary> Shift end time in 24-hour format (H:mm). Supports overnight (e.g., Start 22:00, End 06:00). </summary>
        /// <example>17:00</example>
        [Required]
        public string EndTime { get; set; }

        /// <summary> The unique Identity GUID of the employee to be assigned. </summary>
        /// <example>emp-7721-v4</example>
        [Required]
        public string EmployeeId { get; set; }
    }
}
